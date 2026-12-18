namespace RecordsDemo;

public enum StatusPedido { Novo, Pago, Cancelado }

public sealed record Pedido(Guid Id, StatusPedido Status, Money Total);

public static class DescricaoPedido
{
    // Pattern matching com property pattern aninhado.
    public static string Descrever(Pedido pedido) => pedido switch
    {
        { Status: StatusPedido.Pago, Total.Amount: > 1000 } => "Pago, alto valor",
        { Status: StatusPedido.Pago }                       => "Pago",
        { Status: StatusPedido.Novo }                       => "Aguardando pagamento",
        _                                                   => "Cancelado"
    };
}
