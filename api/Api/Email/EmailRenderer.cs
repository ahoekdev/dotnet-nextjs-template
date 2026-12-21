using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.HtmlRendering;

namespace Api.Email;

/// <summary>
/// Renders the Razor email templates in <c>Email/Templates</c> to HTML.
/// </summary>
/// <param name="services">Passed on to the templates.</param>
/// <param name="loggerFactory">Logs rendering errors.</param>
public sealed class EmailRenderer(IServiceProvider services, ILoggerFactory loggerFactory)
{
    /// <summary>
    /// Renders a template with the given parameters.
    /// </summary>
    /// <typeparam name="TTemplate">The template to render.</typeparam>
    /// <param name="parameters">The template's parameters, by name.</param>
    /// <returns>The rendered HTML.</returns>
    public async Task<string> RenderAsync<TTemplate>(Dictionary<string, object?> parameters)
        where TTemplate : IComponent
    {
        using HtmlRenderer renderer = new(services, loggerFactory);
        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            // Stays on the renderer's dispatcher, where ToHtmlString has to run
            HtmlRootComponent output = await renderer
                .RenderComponentAsync<TTemplate>(ParameterView.FromDictionary(parameters))
                .ConfigureAwait(true);
            return output.ToHtmlString();
        }).ConfigureAwait(false);
    }
}
