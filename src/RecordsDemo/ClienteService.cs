namespace RecordsDemo;

public sealed class ClienteService
{
    public ClienteResponse Criar(CriarClienteRequest request)
    {
        // A conversão DTO -> Value Object garante as invariantes na fronteira.
        var email = Email.Create(request.Email);

        return new ClienteResponse(Guid.NewGuid(), request.Nome, email.Address);
    }
}
