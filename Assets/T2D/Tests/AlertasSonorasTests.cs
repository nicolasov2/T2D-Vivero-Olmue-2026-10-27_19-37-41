using System;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>UT 1708 · Alertas sonoras. Covers PA 1, 2 and 3; silencing is checked by hand in Play.</summary>
    public class AlertasSonorasTests
    {
        private PasilloDePlantines _palto;
        private PasilloDePlantines _citrico;
        private DetectorDeCaidas _detector;

        [SetUp]
        public void Preparar()
        {
            var pasillos = NivelDePrueba.Construir().Pasillos.Pasillos;
            _palto = pasillos[0];
            _citrico = pasillos[1];
            _detector = DetectorDeCaidas.ConValoresDelNivel(0, 0f);
        }

        [Test]
        public void PA1_CaidaDe20PuntosEnMenosDe5Segundos_DaAlerta()
        {
            _detector.Observar(_palto, 100, 0f);

            Assert.IsTrue(_detector.Observar(_palto, 75, 2f));
        }

        [Test]
        public void PA1_CaidaMenorAlUmbral_NoDaAlerta()
        {
            _detector.Observar(_palto, 100, 0f);

            Assert.IsFalse(_detector.Observar(_palto, 81, 2f));
        }

        [Test]
        public void PA1_CaidaLentaFueraDeLaVentana_NoDaAlerta()
        {
            _detector.Observar(_palto, 100, 0f);
            _detector.Observar(_palto, 90, 4f);

            Assert.IsFalse(_detector.Observar(_palto, 80, 8f));
        }

        [Test]
        public void PA2_OtraCaidaDelMismoPasilloAntesDe5Segundos_NoRepiteLaAlerta()
        {
            _detector.Observar(_palto, 100, 0f);
            _detector.Observar(_palto, 75, 1f);

            Assert.IsFalse(_detector.Observar(_palto, 50, 3f));
        }

        [Test]
        public void PA2_PasadaLaVentana_UnaNuevaCaidaVuelveASonar()
        {
            _detector.Observar(_palto, 100, 0f);
            _detector.Observar(_palto, 75, 1f);
            _detector.Observar(_palto, 75, 6.5f);

            Assert.IsTrue(_detector.Observar(_palto, 50, 7f));
        }

        [Test]
        public void PA2_CadaPasilloTieneSuPropiaAlerta()
        {
            _detector.Observar(_palto, 100, 0f);
            _detector.Observar(_citrico, 100, 0f);
            _detector.Observar(_palto, 75, 1f);

            Assert.IsTrue(_detector.Observar(_citrico, 75, 1.5f));
        }

        [Test]
        public void PA3_SinValoresEnElNivel_UsaUmbral20YVentana5()
        {
            Assert.AreEqual(20, _detector.Umbral);
            Assert.AreEqual(5f, _detector.VentanaSegundos, 0.0001f);
        }

        [Test]
        public void PA3_ConValoresEnElNivel_UsaEsosValores()
        {
            var detector = DetectorDeCaidas.ConValoresDelNivel(10, 3f);

            Assert.AreEqual(10, detector.Umbral);
            Assert.AreEqual(3f, detector.VentanaSegundos, 0.0001f);
        }

        [Test]
        public void PA3_UmbralOVentanaInvalidosAlCrearlo_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new DetectorDeCaidas(0, 5f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new DetectorDeCaidas(20, 0f));
        }
    }
}
