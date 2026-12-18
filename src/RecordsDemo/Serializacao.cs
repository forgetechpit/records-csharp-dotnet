using System.Text.Json;

namespace RecordsDemo;

public static class Serializacao
{
    public static string ParaJson(ClienteResponse resposta) =>
        JsonSerializer.Serialize(resposta, JsonSerializerOptions.Web);

    public static CriarClienteRequest? LerRequest(string json) =>
        JsonSerializer.Deserialize<CriarClienteRequest>(json, JsonSerializerOptions.Web);
}
