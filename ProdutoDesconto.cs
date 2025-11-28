using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class ProdutoDesconto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }

        public double Porcentagem { get; set; }

        public double AplicarDesconto()
        {
            double desc = Porcentagem/100;
            double Np = Preco*desc;
            return Preco - Np;
        }
    }
}