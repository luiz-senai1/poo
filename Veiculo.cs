using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class Veiculo
    {
        public string Nome { get; set; }
        public double Velocidade { get; set; }
        public double Aceleracao { get; set; }
        public void Acelerar()
        {
            Console.WriteLine($"Seu carro {Nome}, está com a velocidade de {Velocidade} Km/h, acelerando {Aceleracao} Km/h, o carro vai ficar {Velocidade+Aceleracao} Km/h");
        }
    }
}