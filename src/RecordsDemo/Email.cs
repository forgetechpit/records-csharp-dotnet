namespace RecordsDemo;

// Value Object: imutável, com invariantes validadas na criação.
public sealed record Email
{
    public string Address { get; }

    private Email(string address) => Address = address;

    public static Email Create(string address)
    {
        if (string.IsNullOrWhiteSpace(address) || !address.Contains('@'))
            throw new ArgumentException("E-mail inválido.", nameof(address));

        return new Email(address.Trim().ToLowerInvariant());
    }

    public override string ToString() => Address;
}
