using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace CadrastroDePessoas
{
    public abstract class Pessoa
    {
        private string nome;
        private int idade;

        public Pessoa(string nome, int idade)
        {
            this.nome = nome;
            this.idade = idade;
        }

        public string GetNome()
        {
            return nome;
        }

        public void SetNome(string novoNome)
        {
            nome = novoNome;
        }

        public int GetIdade()
        {
            return idade;
        }

        public int Idade
        {
            get
            {
                return idade;
            }
            set
            {
                if (value >= 0)
                {
                    idade = value;
                }
            }
        }

        public void SetIdade(int novaIdade)
        {
            idade = novaIdade;
        }

        public virtual void Apresentar()
        {
            Console.WriteLine("Nome: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
        }

        public void Apresentar(bool mostrarTipo)
        {
            Apresentar();

            if (mostrarTipo)
            {
                Console.WriteLine("Tipo: Pessoa");
            }
        }
    }
}
