using Microsoft.JSInterop;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace ViwePortfolioApp.Components.Pages;

public partial class Contact
{
    private const string EmailAddress =
        "viwecawe12@gmail.com";

    private const string GitHubUrl =
        "https://github.com/VicCawe";

    private string EmailLink => $"mailto:{EmailAddress}";

    private async Task CopyEmailAsync()
    {
        try
        {
            await JS.InvokeVoidAsync(
                "navigator.clipboard.writeText",
                EmailAddress);

            Snackbar.Add(
                "Email address copied successfully.",
                Severity.Success);
        }
        catch (JSDisconnectedException)
        {
            Logger.LogDebug(
                "Clipboard request interrupted by client disconnection.");
        }
        catch (JSException ex)
        {
            Logger.LogDebug(
                ex,
                "Clipboard access failed.");

            Snackbar.Add(
                "Unable to copy automatically. Please copy the email address manually.",
                Severity.Warning);
        }
    }
}