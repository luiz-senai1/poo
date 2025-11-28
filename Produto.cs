using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public void Apresentar()
        {
            Console.WriteLine($"Dados do produto: {Nome}, $ {Preco}.00, {Quantidade} unidades, Total: $ {ValorTotalEmEstoque()}.00 ");
        }
        public double ValorTotalEmEstoque()
        {
            return Preco*Quantidade;
        }
        public void AdicionarProdutos(int Nq)
        {
            Quantidade += Nq;
        }
        public void RemoverProdutos(int Rq)
        {
            Quantidade -= Rq;
        }

    }
}