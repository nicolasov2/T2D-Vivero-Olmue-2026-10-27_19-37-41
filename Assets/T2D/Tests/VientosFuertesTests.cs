using System;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>UT 1689 Vientos fuertes and its continuation 1811. The camera stands at (3,1), next to the route on row 2.</summary>
    public class VientosFuertesTests
    {
        private Nivel _nivel;
        private Estacion _camara;

        [SetUp]
        public void Preparar()
        {
            _nivel = NivelDePrueba.Construir();
            _camara = _nivel.Construccion.IntentarColocar(NivelDePrueba.Camara(), NivelDePrueba.SueloLibre).Valor;
        }

        [Test]
        public void PA1_ElVientoApareceEnLaEntradaYAvanzaASuVelocidad()
        {
            var viento = NuevoViento(3f, new EfectoViento(1, 1));

            Assert.AreEqual(_nivel.Rutas[0].Entrada, viento.Recorrido.CasillaActual);
            viento.Avanzar(1f, _nivel);
            Assert.AreEqual(3, viento.Recorrido.IndiceActual);
        }

        [Test]
        public void PA2_AlPasarAUnaCasillaOMenos_LeRestaIntegridad()
        {
            var viento = NuevoViento(1f, new EfectoViento(1, 1));

            viento.Avanzar(2f, _nivel);

            Assert.AreEqual(2, _camara.Integridad.Actual);
        }

        [Test]
        public void PA3_ConIntegridadCero_LaEstacionQuedaFueraDeServicio()
        {
            NuevoViento(1f, new EfectoViento(1, 1)).Avanzar(20f, _nivel);

            Assert.AreEqual(0, _camara.Integridad.Actual);
            Assert.IsFalse(_camara.EstaOperativa);
        }

        [Test]
        public void PA4_AlLlegarAlSilo_DescuentaSuDanio()
        {
            NuevoViento(1f, new EfectoViento(1, 1)).Avanzar(20f, _nivel);

            Assert.AreEqual(45, _nivel.Silo.Agua);
        }

        [Test]
        public void PA5_ConAlcanceCeroNoAlcanzaLaEstacionVecina()
        {
            NuevoViento(1f, new EfectoViento(0, 2)).Avanzar(20f, _nivel);

            Assert.AreEqual(3, _camara.Integridad.Actual);
        }

        [Test]
        public void EstacionesAlAlcance_CuentaDiagonales()
        {
            var alcanzadas = DanioPorViento.EstacionesAlAlcance(new Posicion(2, 2), 1, _nivel.Construccion.Estaciones);

            Assert.AreEqual(1, alcanzadas.Count);
        }

        [Test]
        public void Integridad_DanioNegativoOMaximaCero_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Integridad(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Integridad(3).RecibirDanio(-1));
        }

        [TestCase(3f, 5, 1, 1)]
        [TestCase(3f, 0, 0, 0)]
        public void UT1811_PA4_ConValoresValidos_NoHayError(float velocidad, int danioAlSilo, int alcance, int danio)
        {
            Assert.IsEmpty(DefinicionEvento.BuscarError("Viento fuerte", velocidad, danioAlSilo, alcance, danio));
        }

        [TestCase(-1f, 5, 1, 1, "La velocidad")]
        [TestCase(0f, 5, 1, 1, "La velocidad")]
        [TestCase(3f, -1, 1, 1, "El daño al silo")]
        [TestCase(3f, 5, -1, 1, "El alcance")]
        [TestCase(3f, 5, 1, -1, "El daño de")]
        public void UT1811_PA4_ConUnValorInvalido_ElErrorDiceCualEs(float velocidad, int danioAlSilo, int alcance, int danio, string esperado)
        {
            var error = DefinicionEvento.BuscarError("Viento fuerte", velocidad, danioAlSilo, alcance, danio);

            StringAssert.StartsWith(esperado, error);
            StringAssert.Contains("Viento fuerte", error);
        }

        [Test]
        public void UT1811_PA3_LaEstacionSigueOperativaHastaPerderTodaSuIntegridad()
        {
            _camara.Integridad.RecibirDanio(2);
            Assert.IsTrue(_camara.EstaOperativa);

            _camara.Integridad.RecibirDanio(1);
            Assert.IsFalse(_camara.EstaOperativa);
        }

        private EventoEstres NuevoViento(float velocidad, EfectoViento efecto) =>
            new EventoEstres(new DefinicionEvento("Viento fuerte", velocidad, 5, efecto), _nivel.Rutas[0]);
    }
}
