using System.Text;
using System.Text.Json;

namespace Services
{
    class Voice
{
    private readonly string apiKey;
    private readonly string voiceId;
    private readonly HttpClient httpClient;

    public Voice()
    {
         // Cargar las variables de entorno desde el archivo .env
        apiKey = Environment.GetEnvironmentVariable("ELEVENLABS_API_KEY") ?? throw new InvalidOperationException("ELEVENLABS_API_KEY is not set.");
        voiceId = Environment.GetEnvironmentVariable("VOICE_ID") ?? throw new InvalidOperationException("VOICE_ID is not set.");

        // Inicializar HttpClient con la URL base de ElevenLabs
        httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://api.elevenlabs.io/")
        };
        httpClient.DefaultRequestHeaders.Add("xi-api-key", apiKey);
    }

   public async Task ReadAsync(string text)
    {
        var payload = new
        {
            text = text,
            model_id = "eleven_monolingual_v1",
            voice_settings = new
            {
                stability = 0.5,
                similarity_boost = 0.75
            }
        };

        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync($"/v1/text-to-speech/{voiceId}", content);
        response.EnsureSuccessStatusCode();

        var audioBytes = await response.Content.ReadAsByteArrayAsync();
        string tempFile = Path.Combine(Path.GetTempPath(), "output.mp3");
        await File.WriteAllBytesAsync(tempFile, audioBytes);

        // Reproducir usando el reproductor mpv
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = "mpv",
            Arguments = $"\"{tempFile}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        using var process = System.Diagnostics.Process.Start(psi);
        if (process != null)
        {
            await process.WaitForExitAsync();
        }
        else
        {
            throw new InvalidOperationException("No se pudo iniciar el proceso mpv.");
        }
    }

}
}