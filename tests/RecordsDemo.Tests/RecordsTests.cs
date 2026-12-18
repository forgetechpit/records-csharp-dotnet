using RecordsDemo;
using Xunit;

namespace RecordsDemo.Tests;

public class RecordsTests
{
    [Fact]
    public void Emails_com_o_mesmo_valor_sao_iguais()
    {
        var a = Email.Create("Ana@Exemplo.com");
        var b = Email.Create("ana@exemplo.com ");

        Assert.Equal(a, b);               // igualdade por valor
        Assert.False(ReferenceEquals(a, b)); // objetos diferentes
    }

    [Fact]
    public void Email_invalido_e_rejeitado()
    {
        Assert.Throws<ArgumentException>(() => Email.Create("sem-arroba"));
    }

    [Fact]
    public void With_cria_uma_copia_sem_alterar_o_original()
    {
        var novo = new Pedido(Guid.NewGuid(), StatusPedido.Novo, new Money(100m, "BRL"));

        var pago = novo with { Status = StatusPedido.Pago };

        Assert.Equal(StatusPedido.Novo, novo.Status);
        Assert.Equal(StatusPedido.Pago, pago.Status);
        Assert.Equal(novo.Id, pago.Id);

        var (id, status, total) = pago;   // desconstrução posicional
        Assert.Equal(pago.Id, id);
        Assert.Equal(StatusPedido.Pago, status);
        Assert.Equal(100m, total.Amount);
    }

    [Theory]
    [InlineData(StatusPedido.Pago, 1500, "Pago, alto valor")]
    [InlineData(StatusPedido.Pago, 100, "Pago")]
    [InlineData(StatusPedido.Novo, 100, "Aguardando pagamento")]
    [InlineData(StatusPedido.Cancelado, 100, "Cancelado")]
    public void Pattern_matching_descreve_o_pedido(StatusPedido status, decimal valor, string esperado)
    {
        var pedido = new Pedido(Guid.NewGuid(), status, new Money(valor, "BRL"));

        Assert.Equal(esperado, DescricaoPedido.Descrever(pedido));
    }

    [Fact]
    public void Service_converte_dto_em_resposta_normalizando_o_email()
    {
        var resposta = new ClienteService().Criar(new CriarClienteRequest("Ana", "ANA@Exemplo.com"));

        Assert.Equal("ana@exemplo.com", resposta.Email);
    }

    [Fact]
    public void Json_ida_e_volta_com_records_posicionais()
    {
        var request = Serializacao.LerRequest("""{"nome":"Ana","email":"ana@exemplo.com"}""");

        Assert.Equal(new CriarClienteRequest("Ana", "ana@exemplo.com"), request);

        var json = Serializacao.ParaJson(new ClienteResponse(Guid.Empty, "Ana", "ana@exemplo.com"));
        Assert.Contains("\"nome\":\"Ana\"", json);
    }
}
