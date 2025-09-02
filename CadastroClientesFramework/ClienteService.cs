using System.Collections.Generic;
using System.Linq;

public class ClienteService
{
    public List<Cliente> Clientes { get; set; } = new List<Cliente>();

    public void AdicionarCliente(Cliente cliente)
    {
        Clientes.Add(cliente);
    }

    public List<Cliente> PesquisarPorNome(string nome)
    {
        return Clientes
            .Where(c => c.Nome.ToLower().Contains(nome.ToLower()))
            .ToList();
    }

    public List<Cliente> ListarTodos()
    {
        return Clientes;
    }
}
