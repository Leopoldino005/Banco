using Banco.Classes;
using System;

Agencia agenciaPrincipal = new Agencia(001, "Agência Central");
Cliente cliente01 = new Cliente(12312312344, "Gabriel Leopoldino", "07/03/2005", 2499999999);
Conta conta01 = new Conta(101, cliente01, agenciaPrincipal);
conta01.Depositar(1000);


Console.WriteLine("Bem-vindo ao Banco");
Console.WriteLine("1 - Criar nova conta");
Console.WriteLine("2 - Acessar conta (Simulação)");
Console.WriteLine("3 - Sair");
int opcao = Convert.ToInt32(Console.ReadLine());

switch (opcao)
{
    case 1:
        Console.WriteLine("\n--- Criação de Conta ---");
        Console.WriteLine("CPF:");
        long cpf = Convert.ToInt64(Console.ReadLine());
        Console.WriteLine("Nome Completo:");
        string nome = Console.ReadLine();
        Console.WriteLine("Data de Nascimento (DD/MM/AAAA):");
        string dt_nascimento = Console.ReadLine();
        Console.WriteLine("Telefone (somente números):");
        long telefone = Convert.ToInt64(Console.ReadLine());

        Cliente novoCliente = new Cliente(cpf, nome, dt_nascimento, telefone);
        Conta novaConta = new Conta(104, novoCliente, agenciaPrincipal);

        Console.WriteLine("Conta Criada Com Sucesso!");
        OperacoesDaConta(novaConta);
        break;

    case 2:
        Console.WriteLine("\nSimulação: Acessando a conta de Gabriel Leopoldino...");
        OperacoesDaConta(conta01);
        break;

    case 3:
        Console.WriteLine("Obrigado por usar nosso banco!");
        break;
}


static void OperacoesDaConta(Conta conta)
{
    int opcaoOperacao = 0;

    do
    {
        Console.WriteLine("\n--- Menu da Conta ---");
        Console.WriteLine($"Olá, {conta.Titular.Nome}. O que deseja fazer?");
        Console.WriteLine("1 - Ver Detalhes da Conta e Perfil");
        Console.WriteLine("2 - Depositar");
        Console.WriteLine("3 - Sacar");
        Console.WriteLine("4 - Consultar Saldo");
        Console.WriteLine("5 - Sair da Conta");

        try
        {
            opcaoOperacao = Convert.ToInt32(Console.ReadLine());

            switch (opcaoOperacao)
            {
                case 1:
                    conta.VerDetalhesConta();
                    break;
                case 2:
                    Console.WriteLine("Informe o valor do depósito:");
                    double valorDeposito = Convert.ToDouble(Console.ReadLine());
                    conta.Depositar(valorDeposito);
                    break;
                case 3:
                    Console.WriteLine("Informe o valor do saque:");
                    double valorSaque = Convert.ToDouble(Console.ReadLine());
                    conta.Sacar(valorSaque);
                    break;
                case 4:
                    conta.ConsultaSaldo();
                    break;
                case 5:
                    Console.WriteLine("Saindo da conta...");
                    break;
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Erro: Por favor, digite um número válido.");
            opcaoOperacao = 0;
        }

    } while (opcaoOperacao != 5);
}