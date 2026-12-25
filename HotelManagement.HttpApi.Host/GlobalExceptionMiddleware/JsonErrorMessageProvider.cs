using System.Text.Json;
using Microsoft.Extensions.Hosting;

public interface IErrorMessageProvider
{
    string GetMessage(string? code, string? fallbackMessage = null);
}

public class JsonErrorMessageProvider : IErrorMessageProvider
{
    private readonly Dictionary<string, string> _messages;
    private readonly ILogger<JsonErrorMessageProvider> logger;

    public JsonErrorMessageProvider(IHostEnvironment env)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Localization", "tr.json");
        if (!File.Exists(path))
        {
            path = Path.Combine(AppContext.BaseDirectory, "Language", "tr.json");
        }
        _messages = File.Exists(path)
            ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path))
              ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

    public string GetMessage(string? code, string? fallbackMessage = null)
    {
        if (!string.IsNullOrWhiteSpace(code) && _messages.TryGetValue(code, out var message))
        {
            return message;
        }

        return !string.IsNullOrWhiteSpace(fallbackMessage)
            ? fallbackMessage
            : "Beklenmeyen bir hata oluştu.";
    }
}