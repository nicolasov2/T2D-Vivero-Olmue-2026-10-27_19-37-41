using System;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>
    /// UT 1755 · Gestionar Victoria, with the end of the match that was planned for 1754
    /// (CA-1754-1 to CA-1754-5). The screen itself is checked by hand in Play.
    /// </summary>
    public class FinDePartidaTests
    {
        private Silo _silo;

        [SetUp]
        public void Preparar()
        {
            _silo = new Silo(new Posicion(0, 0), 10);
        }

        [Test]
        public void ConCantidadFija_DespuesDelUltimoEventoNoAparecenMas()
        {
            var estado = new EstadoDePartida(3, _silo);

            for (var i = 0; i < 3; i++)
            {
                estado.RegistrarAparicion();
            }

            Assert.IsFalse(estado.PuedeAparecer);
            Assert.AreEqual(0, estado.Restantes);
            Assert.Throws<InvalidOperationException>(() => estado.RegistrarAparicion());
        }

        [Test]
        public void PA1_TerminadosTodosLosEventosConAguaEnElSilo_QuedaEnVictoriaYAvisaUnaVez()
        {
            var estado = new EstadoDePartida(3, _silo);
            var avisos = 0;
            var fase = FasePartida.EnCurso;
            estado.Cambio += nueva => { avisos++; fase = nueva; };

            for (var i = 0; i < 3; i++)
            {
                estado.RegistrarAparicion();
            }

            estado.RegistrarFin(fueNeutralizado: true);
            estado.RegistrarFin(fueNeutralizado: false);
            estado.RegistrarFin(fueNeutralizado: false);

            Assert.AreEqual(FasePartida.Victoria, estado.Fase);
            Assert.AreEqual(FasePartida.Victoria, fase);
            Assert.AreEqual(1, avisos);
            Assert.AreEqual(1, estado.Neutralizados);
        }

        [Test]
        public void SiQuedanEventosPorAparecer_SigueEnCurso()
        {
            var estado = new EstadoDePartida(3, _silo);

            estado.RegistrarAparicion();
            estado.RegistrarFin(fueNeutralizado: false);

            Assert.AreEqual(FasePartida.EnCurso, estado.Fase);
            Assert.IsTrue(estado.PuedeAparecer);
        }

        [Test]
        public void SiQuedaUnEventoEnCamino_SigueEnCurso()
        {
            var estado = new EstadoDePartida(2, _silo);

            estado.RegistrarAparicion();
            estado.RegistrarAparicion();
            estado.RegistrarFin(fueNeutralizado: false);

            Assert.AreEqual(FasePartida.EnCurso, estado.Fase);
            Assert.AreEqual(1, estado.Activos);
        }

        [Test]
        public void SiElSiloSeAgota_QuedaEnDerrotaYNoAparecenMas()
        {
            var estado = new EstadoDePartida(3, _silo);
            estado.RegistrarAparicion();

            _silo.RecibirDanio(10);

            Assert.AreEqual(FasePartida.Derrota, estado.Fase);
            Assert.IsFalse(estado.PuedeAparecer);
        }

        [Test]
        public void TerminarSinEventosEnCamino_EsUnErrorDeProgramacion()
        {
            var estado = new EstadoDePartida(3, _silo);

            Assert.Throws<InvalidOperationException>(() => estado.RegistrarFin(fueNeutralizado: false));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void NivelConCeroEventosOMenos_NoParteYLoExplica(int eventos)
        {
            var datos = NivelDePrueba.Datos();
            datos.TotalDeEventos = eventos;

            var resultado = ConstructorDeNivel.Construir(datos);

            Assert.IsFalse(resultado.EsExito);
            StringAssert.Contains("La cantidad de eventos del nivel debe ser mayor que 0", resultado.Error);
        }

        [Test]
        public void ElNivelConstruido_TraeElEstadoConSusEventos()
        {
            var nivel = NivelDePrueba.Construir();

            Assert.AreEqual(12, nivel.Estado.TotalDeEventos);
            Assert.AreEqual(FasePartida.EnCurso, nivel.Estado.Fase);
        }
    }
}
