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
            Cliente cliente = new Cliente("CLI-001");

            cliente.SetNome("Ana Souza");
            cliente.SetIdade(28);

            Funcionario funcionario = new Funcionario(4500.00m);

            funcionario.SetNome("Carlos Lima");
            funcionario.SetIdade(35);

            Gerente gerente = new Gerente(42, 7000.00m, "Tecnologia");

            gerente.SetNome("Marina Alves");
            gerente.SetIdade(35);

            cliente.CodigoCliente = "CLI-001";
            Console.WriteLine(cliente.CodigoCliente);

            Console.WriteLine("=== CLIENTE ===");
            cliente.ExibirDadosCliente();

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
