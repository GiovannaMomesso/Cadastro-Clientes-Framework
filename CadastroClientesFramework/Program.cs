using System;

class Program
{
    static ClienteService clienteService = new ClienteService();

    static void Main()
    {
        clienteService.Clientes = DataStorage.Carregar();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Cadastro de Clientes (.NET Framework) =====");
            Console.WriteLine("1. Cadastrar cliente");
            Console.WriteLine("2. Listar clientes");
            Console.WriteLine("3. Pesquisar por nome");
            Console.WriteLine("4. Sair");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    CadastrarCliente();
                    break;
                case "2":
                    ListarClientes();
                    break;
                case "3":
                    PesquisarCliente();
                    break;
                case "4":
                    DataStorage.Salvar(clienteService.Clientes);
                    return;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

    static void CadastrarCliente()
    {
        Console.WriteLine("\n=== Novo Cliente ===");
        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Email: ");
        string email = Console.ReadLine();

        Console.Write("Telefone: ");
        string telefone = Console.ReadLine();

        var cliente = new Cliente { Nome = nome, Email = email, Telefone = telefone };
        clienteService.AdicionarCliente(cliente);

        Console.WriteLine("Cliente cadastrado com sucesso!");
    }

    static void ListarClientes()
    {
        Console.WriteLine("\n=== Lista de Clientes ===");
        var clientes = clienteService.ListarTodos();

        if (clientes.Count == 0)
        {
            Console.WriteLine("Nenhum cliente cadastrado.");
            return;
        }

        foreach (var c in clientes)
        {
            Console.WriteLine($"Nome: {c.Nome}, Email: {c.Email}, Telefone: {c.Telefone}");
        }
    }

    static void PesquisarCliente()
    {
        Console.Write("\nDigite o nome para buscar: ");
        string nomeBusca = Console.ReadLine();

        var resultados = clienteService.PesquisarPorNome(nomeBusca);

        if (resultados.Count == 0)
        {
            Console.WriteLine("Nenhum cliente encontrado.");
            return;
        }

        Console.WriteLine("=== Resultados da busca ===");
        foreach (var c in resultados)
        {
            Console.WriteLine($"Nome: {c.Nome}, Email: {c.Email}, Telefone: {c.Telefone}");
        }
    }
}
