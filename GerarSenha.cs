using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace poo_27_11_tarde
{
    public class GerarSenha
    {
        public string Gerador(int x)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890!@#$%&*";

            Random random= new Random();

            string senha = "";

            for (int i=0; i<x; i++)
            {
                senha = senha + caracteres[random.Next(caracteres.Length)];
            }
            return senha;
        }
    }
}