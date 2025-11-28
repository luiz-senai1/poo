using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class Pessoa
    {
        private string Nome { get; set; }
        private string Idade { get; set; }
        private string Telefone { get; set; }

        public Pessoa(string nome, string idade, string telefone)
        {
            Nome = nome;
            Idade = idade;
            Telefone = telefone;
        }
        public void Apresentar()
        {
            Console.WriteLine($"Olá, meu nome é {Nome}, tenho {Idade} e meu telefone é {Telefone}");
        }
    }
}