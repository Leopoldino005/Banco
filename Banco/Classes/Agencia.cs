using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Banco.Classes
{
    public class Agencia
    {
        public int Codigo { get; private set; }
        public string Nome { get; private set; }

        public Agencia(int codigo, string nome)
        {
            Codigo = codigo;
            Nome = nome;
        }

        public void ListarAgencias()
        {
            Console.WriteLine($"Agência: {Nome} | Código: {Codigo}");
        }
    }
}