using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class Triangulo
    {
        public double a { get; set; }
        public double b { get; set; }
        public double c { get; set; }

        public double Area()
        {
            double p = (a+b+c)/2;

            return Math.Sqrt(p*(p-a)*(p-b)*(p-c));
        }
    }
}