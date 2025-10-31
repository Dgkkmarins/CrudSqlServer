using CrudSqlServer.Controllers;

var clienteController = new ClienteController();

Console.WriteLine("\nSISTEMA DE CONTROLE DE CLIENTES:\n");

Console.WriteLine("(1) CADASTRAR CLIENTES");
Console.WriteLine("(2) ATUALIZAR CLIENTES");
Console.WriteLine("(3) EXCLUIR CLIENTES");
Console.WriteLine("(4) CONSULTAR CLIENTES");

Console.Write("\nESCOLHA UMA OPÇÃO: ");
var opcao = Console.ReadLine() ?? string.Empty;

switch (opcao)
{
    case "1": clienteController.CadastrarCliente(); break;
    case "2": clienteController.AtualizarCliente(); break;
    case "3": clienteController.ExcluirCliente(); break;
    case "4": clienteController.ConsultarClientes(); break;
    default:
        Console.WriteLine("\nOPÇÃO INVÁLIDA!"); break;
}

Console.ReadKey();


