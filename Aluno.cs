using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class Aluno
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public double N1 { get; set; }
        public double N2 { get; set; }
        public double Media()
        {
            return (N1+N2)/2;
        }
        public bool Aprovacao()
        {
            return Media() >= 7;
        }
    }
}