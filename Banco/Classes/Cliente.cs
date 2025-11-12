using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco.Classes
{
    public class Cliente : Pessoa
    {
        public long Telefone { get; private set; }

        public Cliente(long cpf, string nome, string dataNascimento, long telefone)
            : base(cpf, nome, dataNascimento)
        {
            Telefone = telefone;
        }

        public override void VerPerfil()
        {
            base.VerPerfil();
            Console.WriteLine($"Telefone: {Telefone}");
            Console.WriteLine("---------------------------------------");
        }
    }
}