using System.Xml;

namespace Services
{
    class Response
{
    private const string botID = "f5d922d97e345aa1";
    private readonly HttpClient httpClient;

    public Response()
    {
        httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://www.pandorabots.com/")
        };
    }

    public async Task<string> GetAsync(string prompt)
    {
        var endpoint = $"pandora/talk-xml?botid={botID}&input={Uri.EscapeDataString(prompt)}";
        var response = await httpClient.GetAsync(endpoint);
        response.EnsureSuccessStatusCode();

        var xmlContent = await response.Content.ReadAsStringAsync();

        // Cargar el XML y extraer el nodo <that>
        var xmlDoc = new XmlDocument();
        xmlDoc.LoadXml(xmlContent);

        var thatNode = xmlDoc.SelectSingleNode("//that");
        return thatNode?.InnerText.Trim() ?? "No response from ALICE.";
    }
}
}