namespace RecordsDemo;

// DTOs posicionais: uma linha por contrato.
public sealed record CriarClienteRequest(string Nome, string Email);
public sealed record ClienteResponse(Guid Id, string Nome, string Email);

// record struct: valor pequeno, sem alocação no heap quando passado por valor.
public readonly record struct Money(decimal Amount, string Currency);
