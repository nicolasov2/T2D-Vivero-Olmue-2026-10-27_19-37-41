using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>
    /// UT 1756 · Gestionar Derrota. The rule behind PA 1; the screen and the Reintentar button are
    /// checked by hand in Play.
    /// </summary>
    public class DerrotaTests
    {
        [Test]
        public void PA1_CuandoElSiloSeAgota_LaPartidaQuedaEnDerrotaYAvisaUnaVez()
        {
            var nivel = NivelDePrueba.Construir();
            var avisos = 0;
            var fase = FasePartida.EnCurso;
            nivel.Estado.Cambio += nueva => { avisos++; fase = nueva; };
            nivel.Estado.RegistrarAparicion();

            nivel.Silo.RecibirDanio(nivel.Silo.Capacidad);
            nivel.Estado.RegistrarFin(fueNeutralizado: false);

            Assert.AreEqual(FasePartida.Derrota, nivel.Estado.Fase);
            Assert.AreEqual(FasePartida.Derrota, fase);
            Assert.AreEqual(1, avisos);
            Assert.IsFalse(nivel.Estado.PuedeAparecer);
        }

        [Test]
        public void PA1_SiElSiloSeAgotaConElUltimoEvento_EsDerrotaYNoVictoria()
        {
            var datos = NivelDePrueba.Datos();
            datos.TotalDeEventos = 1;
            var nivel = NivelDePrueba.Construir(datos);
            nivel.Estado.RegistrarAparicion();

            nivel.Silo.RecibirDanio(nivel.Silo.Capacidad);
            nivel.Estado.RegistrarFin(fueNeutralizado: false);

            Assert.AreEqual(FasePartida.Derrota, nivel.Estado.Fase);
        }

        [Test]
        public void PA1_LosNeutralizadosAntesDeLaDerrotaSeMantienen()
        {
            var nivel = NivelDePrueba.Construir();
            nivel.Estado.RegistrarAparicion();
            nivel.Estado.RegistrarAparicion();
            nivel.Estado.RegistrarFin(fueNeutralizado: true);

            nivel.Silo.RecibirDanio(nivel.Silo.Capacidad);

            Assert.AreEqual(FasePartida.Derrota, nivel.Estado.Fase);
            Assert.AreEqual(1, nivel.Estado.Neutralizados);
        }
    }
}
