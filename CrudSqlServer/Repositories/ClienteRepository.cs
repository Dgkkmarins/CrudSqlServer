using CrudSqlServer.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudSqlServer.Repositories
{
    /// <summary>
    /// Repositório para operações em banco de dados.
    /// </summary>
    public class ClienteRepository
    {
        //Atributo
        private readonly string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDAula06;Integrated Security=True;";

        //Método para inserir um cliente no banco de dados
        public void Inserir(Cliente cliente)
        {
            //Escrevendo o Script SQL
            var query = @"
                INSERT INTO CLIENTES(NOME, EMAIL, CPF, DATACADASTRO)
                VALUES(@Nome, @Email, @Cpf, @DataCadastro)  
            ";

            //Conectando no banco de dados
            using (var connection = new SqlConnection(connectionString))
            {
                //Executando o script passando os parametros da classe
                connection.Execute(query, cliente);
            }
        }

        //Método para atualizar um cliente no banco de dados
        public void Atualizar(Cliente cliente)
        {
            //Escrevendo o Script SQL
            var query = @"
                UPDATE CLIENTES 
                SET NOME = @Nome, EMAIL = @Email, CPF = @Cpf
                WHERE ID = @Id
            ";

            //Conectando no banco de dados
            using (var connection = new SqlConnection(connectionString))
            {
                //Executando o script passando os parametros da classe
                connection.Execute(query, cliente);
            }
        }

        //Método para deletar um cliente no banco de dados
        public void Excluir(int id)
        {
            //Escrevendo o Script SQL
            var query = @"
                DELETE FROM CLIENTES 
                WHERE ID = @Id
            ";

            //Conectando no banco de dados
            using (var connection = new SqlConnection(connectionString))
            {
                //Executando o script passando o id como parametro
                connection.Execute(query, new { @Id = id });
            }
        }

        //Método para listar todos os clientes do banco de dados
        public List<Cliente> Consultar()
        {
            //Escrevendo o Script SQL
            var query = @"
                SELECT ID, NOME, EMAIL, CPF, DATACADASTRO
                FROM CLIENTES   
                ORDER BY DATACADASTRO ASC
            ";

            //Conectando no banco de dados
            using (var connection = new SqlConnection(connectionString))
            {
                return connection.Query<Cliente>(query).ToList();
            }
        }
    }
}



