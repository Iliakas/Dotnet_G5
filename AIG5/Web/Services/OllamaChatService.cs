using System.Net.Http.Json;
using System.Text.Json;

namespace Web.Services;

public sealed class OllamaChatService(HttpClient httpClient)
{
    public async Task<string> ReplyAsync(string message, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/chat",
            new
            {
                model = "llama3.2:3b",
                stream = false,
                messages = new[] { new { role = "user", content = message } }
            },
            cancellationToken);

        response.EnsureSuccessStatusCode();

        using var body = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);

        return body.RootElement
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "";
    }
}