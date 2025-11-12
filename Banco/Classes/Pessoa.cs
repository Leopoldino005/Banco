using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco.Classes
{
    public class Pessoa
    {
        public long Cpf { get; private set; }
        public string Nome { get; private set; }
        public string DataNascimento { get; private set; }

        public Pessoa(long cpf, string nome, string dataNascimento)
        {
            Cpf = cpf;
            Nome = nome;
            DataNascimento = dataNascimento;
        }

        public virtual void VerPerfil()
        {
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Perfil:");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"CPF: {Cpf}");
            Console.WriteLine($"Data de Nascimento: {DataNascimento}");
        }
    }
}