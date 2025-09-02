public class Cliente
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }

    public override string ToString()
    {
        return $"{Nome};{Email};{Telefone}";
    }

    public static Cliente FromString(string linha)
    {
        var partes = linha.Split(';');
        return new Cliente
        {
            Nome = partes[0],
            Email = partes[1],
            Telefone = partes[2]
        };
    }
}
