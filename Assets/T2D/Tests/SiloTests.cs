using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>UT 1750 · Controlar silo principal. Covers PA 2, 3 and 4.</summary>
    public class SiloTests
    {
        [Test]
        public void PA2_CuandoUnEventoLlegaAlSilo_ElMedidorBajaSegunSuDanio()
        {
            var silo = new Silo(new Posicion(0, 0), 100);

            var descontada = silo.RecibirDanio(30);

            Assert.AreEqual(30, descontada);
            Assert.AreEqual(70, silo.Agua);
            Assert.AreEqual(0.7f, silo.Fraccion, 0.0001f);
            Assert.IsFalse(silo.EstaAgotado);
        }

        [Test]
        public void PA3_AlLlegarACero_QuedaAgotadoSinNegativosYAvisaUnaSolaVez()
        {
            var silo = new Silo(new Posicion(0, 0), 10);
            var avisos = 0;
            silo.Agotado += () => avisos++;

            silo.RecibirDanio(30);
            var segundaDescontada = silo.RecibirDanio(10);

            Assert.AreEqual(0, silo.Agua);
            Assert.AreEqual(0, segundaDescontada);
            Assert.IsTrue(silo.EstaAgotado);
            Assert.AreEqual(1, avisos);
        }

        [Test]
        public void PA3_SiQuedaAgua_NoAvisaQueSeAgoto()
        {
            var silo = new Silo(new Posicion(0, 0), 10);
            var avisos = 0;
            silo.Agotado += () => avisos++;

            silo.RecibirDanio(9);

            Assert.AreEqual(1, silo.Agua);
            Assert.AreEqual(0, avisos);
        }

        [TestCase(0)]
        [TestCase(-5)]
        public void PA4_CapacidadCeroONegativa_ElNivelNoParteYLoExplica(int capacidad)
        {
            var datos = NivelDePrueba.Datos();
            datos.CapacidadSilo = capacidad;

            var resultado = ConstructorDeNivel.Construir(datos);

            Assert.IsFalse(resultado.EsExito);
            StringAssert.Contains("La capacidad del silo debe ser mayor que 0", resultado.Error);
        }
    }
}
