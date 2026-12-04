using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadrastroDePessoas
{
    internal class Funcionario : Pessoa
    {
        public Funcionario(string nome, int idade, decimal salario)
        : base(nome, idade)
        {
            this.salario = salario;
        }

        public Funcionario(string nome, int idade) : base(nome, idade)
        {
        }

        public decimal salario;


        public decimal CalcularBonus()
        {
            return salario * 0.10m;

        }
        public void ExibirDadosFuncionario()
        {

          Console.WriteLine("Salário: " + salario);
          Console.WriteLine("Bonus: " + CalcularBonus());
          Apresentar();
        }

        public override void Apresentar()
        {
            Console.WriteLine("Funcionário: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("Salário: " + salario);
        }

    }
}
