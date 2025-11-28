using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class Retangulo
    {
        public double Largura { get; set; }
        public double Altura { get; set; }

        public double CalcularPerimetro()
        {
            return 2*(Largura+Altura);
        }
        public double CalcularArea()
        {
            return Largura*Altura;
        }
    }
}