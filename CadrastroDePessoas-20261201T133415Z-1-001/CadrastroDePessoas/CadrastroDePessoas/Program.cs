using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadrastroDePessoas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente cliente = new Cliente("", 20);

            cliente.SetNome("Ana Souza");
            cliente.Idade = 28;
            Console.WriteLine(cliente.Idade);

            Funcionario funcionario = new Funcionario("Carlos Lima", 35, 4500.00m);

            funcionario.SetNome("Carlos Lima");
            funcionario.Idade = 35;
            Console.WriteLine(funcionario.Idade);

            Gerente gerente = new Gerente("Marina Alvez",42, 7000.00m, "Tecnologia");

            gerente.SetNome("Marina Alves");
            gerente.Idade = 35;
            Console.WriteLine(gerente.Idade);

            cliente.CodigoCliente = "CLI-001";
            Console.WriteLine(cliente.CodigoCliente);

            Cliente clienteSemCodigo = new Cliente("Bruno Lima", 31);
            Cliente clienteComCodigo = new Cliente("Ana Souza",28,"CLI-001");

            Pessoa pessoaCliente = cliente;
            Pessoa pessoaFuncionario = funcionario;
            Pessoa pessoaGerente = gerente;

            pessoaCliente.Apresentar();
            pessoaFuncionario.Apresentar();
            pessoaGerente.Apresentar();

            Console.WriteLine("=== CLIENTE ===");
            cliente.ExibirDadosCliente();
            cliente.Apresentar();
            cliente.Apresentar(true);

            Console.WriteLine();
            Console.WriteLine("=== FUNCIONÁRIO ===");
            funcionario.ExibirDadosFuncionario();

            Console.WriteLine();
            Console.WriteLine("=== GERENTE ===");
            gerente.ExibirDadosGerente();

            Console.ReadKey();
        }
    }
}
