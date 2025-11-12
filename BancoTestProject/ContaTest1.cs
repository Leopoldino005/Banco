using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banco.Classes;

namespace BancoTestProject1
{
    [TestClass]
    public class ContaTest1
    {
        private Cliente _clientePadrao;
        private Agencia _agenciaPadrao;

        [TestInitialize]
        public void Setup()
        {
            _clientePadrao = new Cliente(12312312344, "Gabriel", "07/03/2005", 2499999999);
            _agenciaPadrao = new Agencia(1, "Agência Central");
        }

        [TestMethod]
        public void DeveCriarContaComDadosCorretos()
        {
            var conta = new Conta(101, _clientePadrao, _agenciaPadrao);

            Assert.IsNotNull(conta);
            Assert.AreEqual(101, conta.NumeroConta);
            Assert.AreEqual(_clientePadrao, conta.Titular);
            Assert.AreEqual(_agenciaPadrao, conta.Agencia);
            Assert.AreEqual(0, conta.Saldo);
        }

        [TestMethod]
        public void Depositar_ValorPositivo_DeveAumentarSaldo()
        {
            var conta = new Conta(101, _clientePadrao, _agenciaPadrao);

            conta.Depositar(500);

            Assert.AreEqual(500, conta.Saldo);
        }
        
        [TestMethod]
        public void Depositar_ValorNegativo_NaoDeveAlterarSaldo()
        {
            var conta = new Conta(101, _clientePadrao, _agenciaPadrao);

            conta.Depositar(-100);

            Assert.AreEqual(0, conta.Saldo);
        }

        [TestMethod]
        public void Sacar_ValorMenorQueSaldo_DeveDiminuirSaldo()
        {
            var conta = new Conta(101, _clientePadrao, _agenciaPadrao);
            conta.Depositar(500);

            conta.Sacar(200);
            
            Assert.AreEqual(300, conta.Saldo);
        }

        [TestMethod]
        public void Sacar_ValorMaiorQueSaldo_NaoDeveAlterarSaldo()
        {
            var conta = new Conta(101, _clientePadrao, _agenciaPadrao);
            conta.Depositar(100);

            conta.Sacar(200); 

            Assert.AreEqual(100, conta.Saldo);
        }
    }
}