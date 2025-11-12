using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banco.Classes;

namespace BancoTestProject1
{
    [TestClass]
    public class ProgramaTest1
    {
        [TestMethod]
        public void DeveCriarClienteERealizarOperacoesNaConta()
        {
            var agencia = new Agencia(1, "Agência Central");
            
            var cliente01 = new Cliente(12312312344, "Gabriel Leopoldino", "07/03/2005", 2499999999);
            var cliente02 = new Cliente(22233344412, "Maria Eduarda", "01/11/2002", 2488888888);

            var conta01 = new Conta(1, cliente01, agencia);
            var conta02 = new Conta(2, cliente02, agencia);

            var cliente04 = new Cliente(44455566677, "Novo Cliente", "15/08/2000", 2199999999);
            var conta04 = new Conta(4, cliente04, agencia);

            conta04.Depositar(1000);
            Assert.AreEqual(1000, conta04.Saldo);

            conta04.Sacar(300);
            Assert.AreEqual(700, conta04.Saldo);
        }
    }
}