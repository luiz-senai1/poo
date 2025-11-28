using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class ContaBancaria
    {
        public string Titular { get; set; }
        public double Saldo { get; set; }
        public double Saque { get; set; }
        public double Deposito { get; set; }
        public void AresentacaoSaldo()
        {
            Console.WriteLine($"Você tem R$ {Saldo} de saldo!");
        }
        public void Depositar()
        {
            Saldo = Saldo + Deposito;
        }
        public void Sacar()
        {
            if (Saldo <= 0)
            {
                Console.WriteLine("Você não pode Sacar, ta muito liso");
            }
            else
            {
                Saldo = Saldo - Saque;
            }
        }
    }
}