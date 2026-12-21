using System.Net;
using System.Net.Http.Headers;
using System.Text;

using Api.Data;
using Api.Email;

using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests;

/// <summary>
/// Tests signing up, confirming, signing in and resetting a password through Identity's endpoints under /api/auth.
/// </summary>
/// <param name="factory">Runs the API and its database.</param>
public sealed class AuthTests(ApiFactory factory) : ApiTest(factory)
{
    private const string Email = "ada@example.com";
    private const string Password = "correct horse battery";

    /// <summary>
    /// Signing up sends a confirmation link to the web app's page, carrying the user id and code.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task RegisterSendsConfirmationLinkToWebApp()
    {
        await RegisterAsync(Email, Password);

        OutgoingEmail email = Assert.Single(Factory.Emails.Sent);
        Assert.Equal(Email, email.To);
        Uri link = FindLink(email);
        Assert.Equal("http://localhost:3000/confirm-email", link.GetLeftPart(UriPartial.Path));
        Dictionary<string, Microsoft.Extensions.Primitives.StringValues> query = QueryHelpers.ParseQuery(link.Query);
        Assert.True(Guid.TryParse(query["userId"], out _));
        Assert.False(string.IsNullOrEmpty(query["code"]));
    }

    /// <summary>
    /// Signing in is refused until the email address is confirmed, and works afterwards.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task SignInIsRefusedUntilEmailIsConfirmed()
    {
        await RegisterAsync(Email, Password);

        using HttpResponseMessage beforeConfirming = await PostLoginAsync(Email, Password);
        Assert.Equal(HttpStatusCode.Unauthorized, beforeConfirming.StatusCode);

        await ConfirmAsync(Email);

        using HttpResponseMessage afterConfirming = await PostLoginAsync(Email, Password);
        Assert.Equal(HttpStatusCode.OK, afterConfirming.StatusCode);
    }

    /// <summary>
    /// A password one character shorter than 12 is rejected.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task RegisterRejectsPasswordShorterThan12Characters()
    {
        using HttpResponseMessage response = await PostRegisterAsync(Email, new string('a', 11));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(Factory.Emails.Sent);
    }

    /// <summary>
    /// A 12-character password needs no uppercase letters, digits or symbols.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task RegisterAcceptsLowercaseOnlyPasswordOf12Characters()
    {
        using HttpResponseMessage response = await PostRegisterAsync(Email, new string('a', 12));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// The access token lasts 15 minutes and is accepted by protected endpoints.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task SignInIssuesAccessTokenValidFor15Minutes()
    {
        await RegisterAsync(Email, Password);
        await ConfirmAsync(Email);

        AccessTokenResponse tokens = await LoginAsync(Email, Password);

        Assert.Equal(15 * 60, tokens.ExpiresIn);
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("/api/auth/manage/info", UriKind.Relative));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        using HttpResponseMessage response = await Client.SendAsync(request, Cancellation);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// A protected endpoint without a token returns 401.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task ProtectedEndpointRejectsRequestWithoutToken()
    {
        using HttpResponseMessage response = await Client.GetAsync(
            new Uri("/api/auth/manage/info", UriKind.Relative),
            Cancellation);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    /// <summary>
    /// The reset email links to the web app's page, and resetting the password stops the old refresh token working.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task PasswordResetRevokesRefreshToken()
    {
        await RegisterAsync(Email, Password);
        await ConfirmAsync(Email);
        AccessTokenResponse tokens = await LoginAsync(Email, Password);
        using HttpResponseMessage refreshBeforeReset = await PostRefreshAsync(tokens.RefreshToken);
        Assert.Equal(HttpStatusCode.OK, refreshBeforeReset.StatusCode);

        using HttpResponseMessage forgot = await Client.PostAsJsonAsync(
            new Uri("/api/auth/forgotPassword", UriKind.Relative),
            new { email = Email },
            Cancellation);
        _ = forgot.EnsureSuccessStatusCode();
        Uri link = FindLink(Factory.Emails.Sent.Last(static email => email.Subject == "Reset your password"));
        Assert.Equal("http://localhost:3000/reset-password", link.GetLeftPart(UriPartial.Path));
        Dictionary<string, Microsoft.Extensions.Primitives.StringValues> query = QueryHelpers.ParseQuery(link.Query);
        Assert.Equal(Email, query["email"]);

        using HttpResponseMessage reset = await Client.PostAsJsonAsync(
            new Uri("/api/auth/resetPassword", UriKind.Relative),
            new { email = Email, resetCode = query["code"].ToString(), newPassword = "a different passphrase" },
            Cancellation);
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);

        using HttpResponseMessage refreshAfterReset = await PostRefreshAsync(tokens.RefreshToken);
        Assert.Equal(HttpStatusCode.Unauthorized, refreshAfterReset.StatusCode);
    }

    /// <summary>
    /// An email address can only be registered once; the second attempt sends no email.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task RegisterRejectsEmailThatIsAlreadyTaken()
    {
        await RegisterAsync(Email, Password);

        using HttpResponseMessage response = await PostRegisterAsync(Email, "another passphrase");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        _ = Assert.Single(Factory.Emails.Sent);
    }

    /// <summary>
    /// Signing in with the wrong password returns 401, even for a confirmed account.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task SignInRejectsWrongPassword()
    {
        await RegisterAsync(Email, Password);
        await ConfirmAsync(Email);

        using HttpResponseMessage response = await PostLoginAsync(Email, "wrong password here");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    /// <summary>
    /// A confirmation with the wrong code is refused and leaves the address unconfirmed.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task ConfirmEmailRejectsWrongCode()
    {
        await RegisterAsync(Email, Password);
        Uri link = FindLink(Assert.Single(Factory.Emails.Sent));
        string userId = QueryHelpers.ParseQuery(link.Query)["userId"].ToString();
        string wrongCode = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes("not the real code"));

        using HttpResponseMessage confirm = await Client.GetAsync(
            new Uri(QueryHelpers.AddQueryString(
                "/api/auth/confirmEmail",
                new Dictionary<string, string?> { ["userId"] = userId, ["code"] = wrongCode }), UriKind.Relative),
            Cancellation);

        Assert.Equal(HttpStatusCode.Unauthorized, confirm.StatusCode);
        using HttpResponseMessage login = await PostLoginAsync(Email, Password);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    /// <summary>
    /// Asking to reset the password of an unknown address succeeds without sending anything, so the endpoint
    /// doesn't reveal which addresses have an account.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task ForgotPasswordForUnknownEmailSendsNothing()
    {
        using HttpResponseMessage response = await Client.PostAsJsonAsync(
            new Uri("/api/auth/forgotPassword", UriKind.Relative),
            new { email = "nobody@example.com" },
            Cancellation);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(Factory.Emails.Sent);
    }

    /// <summary>
    /// The HTML body links to the same address as the text body: encoded once for HTML, never twice.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task ConfirmationEmailHtmlLinkMatchesTextLink()
    {
        await RegisterAsync(Email, Password);

        OutgoingEmail email = Assert.Single(Factory.Emails.Sent);
        string textLink = FindLink(email).OriginalString;
        Assert.Contains('&', textLink);
        Assert.DoesNotContain("&amp;", textLink, StringComparison.Ordinal);
        Assert.Equal(textLink, WebUtility.HtmlDecode(FindHref(email.HtmlBody)));
    }

    /// <summary>
    /// Strict JSON applies to the auth endpoints too: property names in the wrong case aren't accepted.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task RegisterRejectsPropertyNamesInWrongCase()
    {
        using StringContent body = new(
            /*lang=json*/ $$"""{"Email":"{{Email}}","Password":"{{Password}}"}""",
            Encoding.UTF8,
            "application/json");

        using HttpResponseMessage response = await Client.PostAsync(
            new Uri("/api/auth/register", UriKind.Relative),
            body,
            Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(Factory.Emails.Sent);
    }

    /// <summary>
    /// A new user's identifier is random (version 4), so it doesn't reveal when the account was created.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task NewUserGetsRandomVersion4Id()
    {
        await RegisterAsync(Email, Password);

        using IServiceScope scope = Factory.Services.CreateScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        User user = await dbContext.Users.SingleAsync(Cancellation);
        Assert.Equal(4, user.Id.Version);
    }

    /// <summary>
    /// The keys that encrypt tokens are stored in the database, so they survive redeploys.
    /// </summary>
    /// <returns>A task that completes when the test is done.</returns>
    [Fact]
    public async Task SigningInStoresDataProtectionKeysInDatabase()
    {
        await RegisterAsync(Email, Password);
        await ConfirmAsync(Email);
        _ = await LoginAsync(Email, Password);

        using IServiceScope scope = Factory.Services.CreateScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.True(await dbContext.DataProtectionKeys.AnyAsync(Cancellation));
    }

    private static Uri FindLink(OutgoingEmail email)
    {
        string line = email.TextBody.Split('\n').Single(static line => line.StartsWith("http", StringComparison.Ordinal));
        return new Uri(line);
    }

    private static string FindHref(string html)
    {
        const string attribute = "href=\"";
        int start = html.IndexOf(attribute, StringComparison.Ordinal) + attribute.Length;
        int end = html.IndexOf('"', start, StringComparison.Ordinal);
        return html[start..end];
    }

    private Task<HttpResponseMessage> PostRefreshAsync(string refreshToken)
    {
        return Client.PostAsJsonAsync(
            new Uri("/api/auth/refresh", UriKind.Relative),
            new { refreshToken },
            Cancellation);
    }

    private Task<HttpResponseMessage> PostRegisterAsync(string email, string password)
    {
        return Client.PostAsJsonAsync(
            new Uri("/api/auth/register", UriKind.Relative),
            new { email, password },
            Cancellation);
    }

    private Task<HttpResponseMessage> PostLoginAsync(string email, string password)
    {
        return Client.PostAsJsonAsync(
            new Uri("/api/auth/login", UriKind.Relative),
            new { email, password },
            Cancellation);
    }

    private async Task RegisterAsync(string email, string password)
    {
        using HttpResponseMessage response = await PostRegisterAsync(email, password).ConfigureAwait(false);
        _ = response.EnsureSuccessStatusCode();
    }

    // Does what the web app's confirm-email page will do: pass the link's query string to the API
    private async Task ConfirmAsync(string email)
    {
        Uri link = FindLink(Factory.Emails.Sent.Last(sent => sent.To == email && sent.Subject == "Confirm your email address"));
        using HttpResponseMessage response = await Client.GetAsync(
            new Uri($"/api/auth/confirmEmail{link.Query}", UriKind.Relative),
            Cancellation).ConfigureAwait(false);
        _ = response.EnsureSuccessStatusCode();
    }

    private async Task<AccessTokenResponse> LoginAsync(string email, string password)
    {
        using HttpResponseMessage response = await PostLoginAsync(email, password).ConfigureAwait(false);
        _ = response.EnsureSuccessStatusCode();
        AccessTokenResponse? tokens = await response.Content
            .ReadFromJsonAsync<AccessTokenResponse>(Cancellation)
            .ConfigureAwait(false);
        return tokens ?? throw new InvalidOperationException("The login response had no tokens.");
    }
}
