using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class IngressoVip : Ingresso
    {
        public double Extra { get; set; }
        public IngressoVip(double valor, double extra)
        {
            Valor = valor;
            Extra = extra;
        }
        public override void MostrarValor()
        {
            Console.WriteLine($"O valor do Ingresso Vip é {Valor + Extra}");
        }
    }
}