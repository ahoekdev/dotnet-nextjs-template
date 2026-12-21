using System.Text.Json;
using System.Text.Json.Serialization;

using Api.Auth;
using Api.Data;
using Api.Email;
using Api.OpenApi;
using Api.Services;

using Microsoft.EntityFrameworkCore;

using Scalar.AspNetCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Controllers and minimal APIs (such as /api/auth) each have their own JSON options
builder.Services.AddControllers().AddJsonOptions(static options => ConfigureJson(options.JsonSerializerOptions));
builder.Services.ConfigureHttpJsonOptions(static options => ConfigureJson(options.SerializerOptions));
builder.Services.AddOpenApi(static options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
builder.Services.AddProblemDetails();
string? connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options => options
    .UseNpgsql(connectionString)
    .UseSnakeCaseNamingConvention());
builder.Services.AddScoped<IItemService, ItemService>();

builder.Services.AddAuth();
builder.Services.AddKeyStorage(builder.Configuration, builder.Environment);
builder.Services.AddEmail(builder.Environment);

WebApplication app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    _ = app.MapOpenApi();
    _ = app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("/api/auth").WithTags("Auth").MapIdentityApi<User>();
app.MapControllers();

app.Run();

static void ConfigureJson(JsonSerializerOptions options)
{
    // Strict JSON: reject loosely formatted or ambiguous request bodies
    options.NumberHandling = JsonNumberHandling.Strict;
    options.PropertyNameCaseInsensitive = false;
    options.AllowDuplicateProperties = false;
    options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    // Enums as strings instead of numbers
    options.Converters.Add(new JsonStringEnumConverter());
}
