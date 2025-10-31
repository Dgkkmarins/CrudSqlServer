using CrudSqlServer.Entities;
using CrudSqlServer.Repositories;
using CrudSqlServer.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudSqlServer.Controllers
{
    /// <summary>
    /// Classe para gerenciar as entradas e saídas de dados do usuário
    /// </summary>
    public class ClienteController
    {
        //Atributo
        private readonly ClienteRepository clienteRepository = new ClienteRepository();

        //Método para que o usuário possa cadastrar um cliente
        public void CadastrarCliente()
        {
            Console.WriteLine("\nCADASTRO DE CLIENTES:\n");

            var cliente = new Cliente();

            Console.Write("NOME DO CLIENTE...: ");
            cliente.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("EMAIL DO CLIENTE..: ");
            cliente.Email = Console.ReadLine() ?? string.Empty;

            Console.Write("CPF DO CLIENTE....: ");
            cliente.Cpf = Console.ReadLine() ?? string.Empty;

            //Validar os dados do cliente
            var validator = new ClienteValidator();
            var result = validator.Validate(cliente);

            //Verificar se os dados estão corretos
            if (result.IsValid)
            {
                clienteRepository.Inserir(cliente);
                Console.WriteLine("\nCLIENTE CADASTRADO COM SUCESSO!");
            }
            else
            {
                //Exibir as mensagens de erro
                foreach (var item in result.Errors)
                {
                    Console.WriteLine("\nERRO: " + item.ErrorMessage);
                }
            }
        }

        //Método para que o usuário possa atualizar um cliente
        public void AtualizarCliente()
        {
            Console.WriteLine("\nATUALIZAÇÃO DE CLIENTES:\n");

            var cliente = new Cliente();

            Console.Write("ID DO CLIENTE.....: ");
            cliente.Id = int.Parse(Console.ReadLine() ?? string.Empty);

            Console.Write("NOME DO CLIENTE...: ");
            cliente.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("EMAIL DO CLIENTE..: ");
            cliente.Email = Console.ReadLine() ?? string.Empty;

            Console.Write("CPF DO CLIENTE....: ");
            cliente.Cpf = Console.ReadLine() ?? string.Empty;

            //Validar os dados do cliente
            var validator = new ClienteValidator();
            var result = validator.Validate(cliente);

            //Verificar se os dados estão corretos
            if (result.IsValid)
            {
                clienteRepository.Atualizar(cliente);
                Console.WriteLine("\nCLIENTE ATUALIZADO COM SUCESSO!");
            }
            else
            {
                //Exibir as mensagens de erro
                foreach (var item in result.Errors)
                {
                    Console.WriteLine("\nERRO: " + item.ErrorMessage);
                }
            }
        }

        //Método para que o usuário possa excluir um cliente
        public void ExcluirCliente()
        {
            Console.WriteLine("\nEXCLUSÃO DE CLIENTES:\n");

            Console.Write("ID DO CLIENTE.....: ");
            var id = int.Parse(Console.ReadLine() ?? string.Empty);

            clienteRepository.Excluir(id);

            Console.WriteLine("\nCLIENTE EXCLUÍDO COM SUCESSO!");
        }

        //Método para que o usuário possa consultar os clientes
        public void ConsultarClientes()
        {
            Console.WriteLine("\nCONSULTA DE CLIENTES:\n");

            var clientes = clienteRepository.Consultar();

            foreach (var item in clientes)
            {
                Console.WriteLine($"ID...............: {item.Id}");
                Console.WriteLine($"NOME.............: {item.Nome}");
                Console.WriteLine($"EMAIL............: {item.Email}");
                Console.WriteLine($"CPF..............: {item.Cpf}");
                Console.WriteLine($"DATA DE CADASTRO.: {item.DataCadastro}");
                Console.WriteLine("..");
            }
        }
    }
}



