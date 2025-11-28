using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class Carro
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public double VelocidadeAtual { get; set; }
        public void Acelerar(double mudanca)
        {
            VelocidadeAtual = VelocidadeAtual+mudanca;
        }
        public void Freiar(double mudanca)
        {
            VelocidadeAtual = VelocidadeAtual-mudanca;
        }
        public void Apresentar()
        {
            Console.WriteLine($"A Velocidade atual é {VelocidadeAtual} Km/h");   
        }
    }
}