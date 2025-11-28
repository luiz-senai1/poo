using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class Ingresso
    {
        public double Valor = 110.00;
        public virtual void MostrarValor()
        {
            Console.WriteLine($"O valor do Ingresso é {Valor}");
        }
    }
}