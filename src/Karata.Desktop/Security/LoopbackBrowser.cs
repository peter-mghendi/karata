using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Duende.IdentityModel.OidcClient.Browser;

namespace Karata.Desktop.Security;

/// <summary>
/// Opens the system browser, and waits for the identity provider to redirect back to a free port on 127.0.0.1
/// (RFC 8252). Create one per sign-in or sign-out.
/// </summary>
public sealed class LoopbackBrowser : IBrowser
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(5);

    public int Port { get; } = FreePort();

    public string Address(string path) => $"http://127.0.0.1:{Port}/{path}";

    public async Task<BrowserResult> InvokeAsync(BrowserOptions options, CancellationToken cancellationToken = default)
    {
        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://127.0.0.1:{Port}/");
        listener.Start();

        Open(options.StartUrl);

        try
        {
            var expected = new Uri(options.EndUrl).AbsolutePath;
            while (true)
            {
                var context = await listener.GetContextAsync().WaitAsync(Timeout, cancellationToken);
                if (context.Request.Url?.AbsolutePath != expected)
                {
                    // The browser may ask for other things, such as a favicon.
                    context.Response.StatusCode = 404;
                    context.Response.Close();
                    continue;
                }

                await RespondAsync(context.Response);
                return new BrowserResult { ResultType = BrowserResultType.Success, Response = context.Request.Url!.ToString() };
            }
        }
        catch (TimeoutException)
        {
            return new BrowserResult { ResultType = BrowserResultType.Timeout, Error = "Signing in timed out." };
        }
    }

    public static void Open(string url) => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

    private static async Task RespondAsync(HttpListenerResponse response)
    {
        var body = Encoding.UTF8.GetBytes(
            "<!doctype html><meta charset=\"utf-8\"><title>Karata</title>" +
            "<p style=\"font-family: sans-serif\">You can close this tab and go back to Karata.</p>");

        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = body.Length;
        await response.OutputStream.WriteAsync(body);
        response.Close();
    }

    private static int FreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}
