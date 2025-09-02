using System.Collections.Generic;
using System.IO;

public static class DataStorage
{
    private static readonly string _arquivo = "clientes.txt";

    public static void Salvar(List<Cliente> clientes)
    {
        using (StreamWriter writer = new StreamWriter(_arquivo, false))
        {
            foreach (var cliente in clientes)
            {
                writer.WriteLine(cliente.ToString());
            }
        }
    }

    public static List<Cliente> Carregar()
    {
        var clientes = new List<Cliente>();

        if (!File.Exists(_arquivo))
            return clientes;

        var linhas = File.ReadAllLines(_arquivo);
        foreach (var linha in linhas)
        {
            if (!string.IsNullOrWhiteSpace(linha))
            {
                clientes.Add(Cliente.FromString(linha));
            }
        }

        return clientes;
    }
}
