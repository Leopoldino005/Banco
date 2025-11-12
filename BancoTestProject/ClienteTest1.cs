using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banco.Classes;

namespace BancoTestProject1
{
    [TestClass]
    public class ClienteTest1
    {
        [TestMethod]
        public void DeveCriarClienteComDadosCorretos()
        {
            long cpf = 12312312344;
            string nome = "Gabriel Leopoldino";
            string dtNascimento = "07/03/2005";
            long telefone = 2499999999;

            var cliente = new Cliente(cpf, nome, dtNascimento, telefone);

            Assert.IsNotNull(cliente);
            Assert.AreEqual(cpf, cliente.Cpf);
            Assert.AreEqual(nome, cliente.Nome);
            Assert.AreEqual(dtNascimento, cliente.DataNascimento);
            Assert.AreEqual(telefone, cliente.Telefone);
        }
    }
}