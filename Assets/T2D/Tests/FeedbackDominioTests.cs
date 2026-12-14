#nullable enable
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>Domain event tests for silo damage feedback and irrigation burst event targets.</summary>
    public class FeedbackDominioTests
    {
        [Test]
        public void DanioRecibido_AlDescontarAgua_NotificaCantidadExacta()
        {
            var silo = new Silo(new Posicion(0, 0), 100);
            var recibidos = new List<int>();
            silo.DanioRecibido += danio => recibidos.Add(danio);

            silo.RecibirDanio(25);
            silo.RecibirDanio(15);

            CollectionAssert.AreEqual(new[] { 25, 15 }, recibidos);
            Assert.AreEqual(60, silo.Agua);
        }

        [Test]
        public void DanioRecibido_SiDanioSuperaAguaRestante_NotificaSoloLoDescontado()
        {
            var silo = new Silo(new Posicion(0, 0), 20);
            var notificado = -1;
            silo.DanioRecibido += danio => notificado = danio;

            var descontada = silo.RecibirDanio(50);

            Assert.AreEqual(20, descontada);
            Assert.AreEqual(20, notificado);
            Assert.AreEqual(0, silo.Agua);
        }

        [Test]
        public void DanioRecibido_ConDanioCero_NoSeDispara()
        {
            var silo = new Silo(new Posicion(0, 0), 50);
            var disparos = 0;
            silo.DanioRecibido += _ => disparos++;

            var descontada = silo.RecibirDanio(0);

            Assert.AreEqual(0, descontada);
            Assert.AreEqual(0, disparos);
        }

        [Test]
        public void DanioRecibido_ConSiloYaAgotado_NoSeDispara()
        {
            var silo = new Silo(new Posicion(0, 0), 10);
            silo.RecibirDanio(10);
            var disparos = 0;
            silo.DanioRecibido += _ => disparos++;

            var descontada = silo.RecibirDanio(15);

            Assert.AreEqual(0, descontada);
            Assert.AreEqual(0, disparos);
        }

        [Test]
        public void DanioRecibido_AlAgotarElSilo_SeDisparaDespuesDeCambioYAntesQueAgotado()
        {
            var silo = new Silo(new Posicion(0, 0), 10);
            var orden = new List<string>();
            silo.Cambio += () => orden.Add("Cambio");
            silo.DanioRecibido += danio => orden.Add($"Danio:{danio}");
            silo.Agotado += () => orden.Add("Agotado");

            silo.RecibirDanio(10);

            CollectionAssert.AreEqual(new[] { "Cambio", "Danio:10", "Agotado" }, orden);
        }

        [Test]
        public void RafagaDeRiego_AlImpactarEvento_ReportaSuPosicionEnCasillasDeEventos()
        {
            var nivel = NivelDePrueba.Construir();
            var microaspersor = new Microaspersor();
            var camara = new DefinicionEstacion("Cámara de prueba", new Costo(10, 10), 2, 3);
            nivel.Construccion.IntentarColocar(camara, new Posicion(1, 1));
            var evento = new EventoEstres(
                new DefinicionEvento("Ola de prueba", 1f, 5, new EfectoOlaDeCalor(), 3),
                nivel.Rutas[0]);

            var rafagas = microaspersor.Avanzar(
                1.5f,
                nivel.Pasillos.Pasillos,
                nivel.Construccion.Estaciones,
                new[] { evento },
                nivel.Creditos);

            var rafaga = rafagas.Single();
            Assert.AreEqual(1, rafaga.EventosImpactados);
            CollectionAssert.AreEqual(new[] { evento.Posicion }, rafaga.CasillasDeEventos);
            CollectionAssert.Contains(rafaga.CasillasAfectadas, evento.Posicion);
        }

        [Test]
        public void RafagaDeRiego_AlRegarSoloPlantin_CasillasDeEventosEstaVacia()
        {
            var nivel = NivelDePrueba.Construir();
            var microaspersor = new Microaspersor();
            var camara = new DefinicionEstacion("Cámara de prueba", new Costo(10, 10), 2, 3);
            nivel.Construccion.IntentarColocar(camara, new Posicion(1, 1));
            var plantin = nivel.Pasillos.Pasillos[0].Plantines[0];
            plantin.Hidratacion.Deshidratar(70);

            var rafagas = microaspersor.Avanzar(
                1.5f,
                nivel.Pasillos.Pasillos,
                nivel.Construccion.Estaciones,
                System.Array.Empty<EventoEstres>(),
                nivel.Creditos);

            var rafaga = rafagas.Single();
            Assert.AreEqual(0, rafaga.EventosImpactados);
            Assert.IsEmpty(rafaga.CasillasDeEventos);
            CollectionAssert.Contains(rafaga.CasillasAfectadas, plantin.Posicion);
        }
    }
}
