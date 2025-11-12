using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco.Classes
{
    public class Conta
    {
        public int NumeroConta { get; private set; }
        public double Saldo { get; private set; }

        public Cliente Titular { get; private set; }
        public Agencia Agencia { get; private set; }

        public Conta(int numeroConta, Cliente titular, Agencia agencia)
        {
            NumeroConta = numeroConta;
            Titular = titular;
            Agencia = agencia;
            Saldo = 0;
        }

        public void Depositar(double valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Console.WriteLine($"Depósito de R${valor:F2} realizado.");
                ConsultaSaldo();
            }
            else
            {
                Console.WriteLine("Valor de depósito inválido.");
            }
        }

        public void Sacar(double valor)
        {
            if (valor > 0 && valor <= Saldo)
            {
                Saldo -= valor;
                Console.WriteLine($"Saque de R${valor:F2} realizado.");
                ConsultaSaldo();
            }
            else if (valor > Saldo)
            {
                Console.WriteLine("Saldo insuficiente.");
            }
            else
            {
                Console.WriteLine("Valor de saque inválido.");
            }
        }

        public void ConsultaSaldo()
        {
            Console.WriteLine($"Saldo Atual: R${Saldo:F2}");
        }

        public void VerDetalhesConta()
        {
            Console.WriteLine("\n--- Detalhes da Conta ---");
            Agencia.ListarAgencias();
            Console.WriteLine($"Conta: {NumeroConta}");
            Titular.VerPerfil();
        }
    }
}