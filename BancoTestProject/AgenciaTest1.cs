using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banco.Classes;

namespace BancoTestProject1
{
    [TestClass]
    public class AgenciaTest1
    {
        [TestMethod]
        public void DeveCriarAgenciaComDadosCorretos()
        {
            int codigoEsperado = 1;
            string nomeEsperado = "Agência Central";

            var agencia = new Agencia(codigoEsperado, nomeEsperado);

            Assert.IsNotNull(agencia);
            Assert.AreEqual(codigoEsperado, agencia.Codigo);
            Assert.AreEqual(nomeEsperado, agencia.Nome);
        }
    }
}