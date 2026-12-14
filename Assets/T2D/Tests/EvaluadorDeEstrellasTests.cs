using System;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>
    /// Unit tests for <see cref="EvaluadorDeEstrellas"/> and <see cref="ResumenDePartida"/>.
    /// </summary>
    public class EvaluadorDeEstrellasTests
    {
        [Test]
        public void EnDerrota_SiempreDevuelveCeroEstrellas()
        {
            Assert.AreEqual(0, EvaluadorDeEstrellas.Calcular(FasePartida.Derrota, 0f, 0, 4));
            Assert.AreEqual(0, EvaluadorDeEstrellas.Calcular(FasePartida.Derrota, 1f, 0, 4));
        }

        [Test]
        public void EnCurso_SiempreDevuelveCeroEstrellas()
        {
            Assert.AreEqual(0, EvaluadorDeEstrellas.Calcular(FasePartida.EnCurso, 1f, 0, 4));
            Assert.AreEqual(0, EvaluadorDeEstrellas.Calcular(FasePartida.EnCurso, 0.8f, 0, 4));
        }

        [Test]
        public void VictoriaConSiloEn80PorCientoExactoYSinMarchitos_DaTresEstrellas()
        {
            Assert.AreEqual(3, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 0.8f, 0, 4));
            Assert.AreEqual(3, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 1f, 0, 12));
        }

        [Test]
        public void VictoriaConSiloEn50PorCientoExactoY25PorCientoMarchitos_DaDosEstrellas()
        {
            Assert.AreEqual(2, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 0.5f, 1, 4));
            Assert.AreEqual(2, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 0.5f, 2, 8));
            Assert.AreEqual(2, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 0.5f, 0, 0));
        }

        [Test]
        public void VictoriaConSiloAltoPeroAlgunMarchitoDentroDel25PorCiento_DaDosEstrellas()
        {
            Assert.AreEqual(2, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 0.95f, 1, 4));
        }

        [Test]
        public void VictoriaSinMarchitosPeroSiloBajo80PorCiento_DaDosEstrellasSiSupera50()
        {
            Assert.AreEqual(2, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 0.799f, 0, 4));
        }

        [Test]
        public void VictoriaConSiloBajo50PorCiento_DaUnaEstrellaAunqueNoHayaMarchitos()
        {
            Assert.AreEqual(1, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 0.499f, 0, 4));
            Assert.AreEqual(1, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 0.01f, 0, 4));
        }

        [Test]
        public void VictoriaConMasDel25PorCientoMarchitos_DaUnaEstrellaAunqueElSiloEsteLleno()
        {
            Assert.AreEqual(1, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 1f, 2, 4));
            Assert.AreEqual(1, EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 0.9f, 2, 7));
        }

        [Test]
        public void ParametrosInvalidos_LanzanExcepcion()
        {
            Assert.Throws<ArgumentNullException>(() => EvaluadorDeEstrellas.Calcular(null));
            Assert.Throws<ArgumentNullException>(() => ResumenDePartida.Desde(null));
            Assert.Throws<ArgumentOutOfRangeException>(() => EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 1f, -1, 4));
            Assert.Throws<ArgumentOutOfRangeException>(() => EvaluadorDeEstrellas.Calcular(FasePartida.Victoria, 1f, 0, -1));
        }

        [Test]
        public void CalcularDesdeNivel_ReflejaTresDosUnaYCeroEstrellas()
        {
            var nivelTres = CrearNivelConVictoria(danioSilo: 10, marchitos: 0); // 40/50 = 80%, 0/4 wilted
            Assert.AreEqual(3, EvaluadorDeEstrellas.Calcular(nivelTres));

            var nivelDos = CrearNivelConVictoria(danioSilo: 25, marchitos: 1); // 25/50 = 50%, 1/4 = 25% wilted
            Assert.AreEqual(2, EvaluadorDeEstrellas.Calcular(nivelDos));

            var nivelUnaPorSilo = CrearNivelConVictoria(danioSilo: 26, marchitos: 0); // 24/50 = 48%, 0/4 wilted
            Assert.AreEqual(1, EvaluadorDeEstrellas.Calcular(nivelUnaPorSilo));

            var nivelUnaPorMarchitos = CrearNivelConVictoria(danioSilo: 0, marchitos: 2); // 50/50 = 100%, 2/4 = 50% wilted
            Assert.AreEqual(1, EvaluadorDeEstrellas.Calcular(nivelUnaPorMarchitos));

            var nivelEnCurso = NivelDePrueba.Construir();
            Assert.AreEqual(0, EvaluadorDeEstrellas.Calcular(nivelEnCurso));

            var nivelDerrota = NivelDePrueba.Construir();
            nivelDerrota.Silo.RecibirDanio(nivelDerrota.Silo.Capacidad);
            Assert.AreEqual(FasePartida.Derrota, nivelDerrota.Estado.Fase);
            Assert.AreEqual(0, EvaluadorDeEstrellas.Calcular(nivelDerrota));
        }

        [Test]
        public void ResumenDePartidaDesdeNivel_CapturaTodasLasMetricasConPrecision()
        {
            var datos = NivelDePrueba.Datos();
            datos.TotalDeEventos = 4;
            datos.CreditosIniciales = new Costo(200, 200);
            var nivel = NivelDePrueba.Construir(datos);

            var camara = NivelDePrueba.Camara();
            var primera = nivel.Construccion.IntentarColocar(camara, new Posicion(1, 1)).Valor;
            var segunda = nivel.Construccion.IntentarColocar(camara, new Posicion(2, 1)).Valor;
            segunda.Integridad.RecibirDanio(segunda.Integridad.Maxima);

            // Wilt 1 of the 4 seedlings (25%) and lower silo to 25/50 (50%) -> 2 stars on victory.
            nivel.Pasillos.Pasillos[0].Plantines[0].Hidratacion.Deshidratar(100);
            nivel.Silo.RecibirDanio(25);

            CompletarEventos(nivel, neutralizados: 3);

            var resumen = ResumenDePartida.Desde(nivel);

            Assert.AreEqual(FasePartida.Victoria, resumen.Fase);
            Assert.AreEqual(2, resumen.Estrellas);
            Assert.AreEqual(3, resumen.EventosNeutralizados);
            Assert.AreEqual(4, resumen.TotalDeEventos);
            Assert.AreEqual(25, resumen.AguaSilo);
            Assert.AreEqual(50, resumen.CapacidadSilo);
            Assert.AreEqual(50, resumen.PorcentajeSilo);
            Assert.AreEqual(3, resumen.PlantinesVivos);
            Assert.AreEqual(1, resumen.PlantinesMarchitos);
            Assert.AreEqual(4, resumen.TotalPlantines);
            Assert.AreEqual(2, resumen.EstacionesInstaladas);
            Assert.AreEqual(1, resumen.EstacionesOperativas);
            Assert.IsTrue(primera.EstaOperativa);
            Assert.IsFalse(segunda.EstaOperativa);
        }

        [Test]
        public void ResumenDePartidaEnDerrota_ReportaCeroEstrellasYSiloEnCero()
        {
            var datos = NivelDePrueba.Datos();
            datos.TotalDeEventos = 3;
            var nivel = NivelDePrueba.Construir(datos);

            nivel.Estado.RegistrarAparicion();
            nivel.Estado.RegistrarFin(fueNeutralizado: true);
            nivel.Silo.RecibirDanio(nivel.Silo.Capacidad);

            var resumen = ResumenDePartida.Desde(nivel);

            Assert.AreEqual(FasePartida.Derrota, resumen.Fase);
            Assert.AreEqual(0, resumen.Estrellas);
            Assert.AreEqual(1, resumen.EventosNeutralizados);
            Assert.AreEqual(3, resumen.TotalDeEventos);
            Assert.AreEqual(0, resumen.AguaSilo);
            Assert.AreEqual(50, resumen.CapacidadSilo);
            Assert.AreEqual(0, resumen.PorcentajeSilo);
            Assert.AreEqual(4, resumen.PlantinesVivos);
            Assert.AreEqual(0, resumen.PlantinesMarchitos);
            Assert.AreEqual(4, resumen.TotalPlantines);
            Assert.AreEqual(0, resumen.EstacionesInstaladas);
            Assert.AreEqual(0, resumen.EstacionesOperativas);
        }

        private static Nivel CrearNivelConVictoria(int danioSilo, int marchitos)
        {
            var datos = NivelDePrueba.Datos();
            datos.TotalDeEventos = 2;
            var nivel = NivelDePrueba.Construir(datos);

            if (danioSilo > 0)
            {
                nivel.Silo.RecibirDanio(danioSilo);
            }

            var restantesPorMarchitar = marchitos;
            foreach (var pasillo in nivel.Pasillos.Pasillos)
            {
                foreach (var plantin in pasillo.Plantines)
                {
                    if (restantesPorMarchitar <= 0)
                    {
                        break;
                    }

                    plantin.Hidratacion.Deshidratar(100);
                    restantesPorMarchitar--;
                }
            }

            CompletarEventos(nivel, neutralizados: 2);
            return nivel;
        }

        private static void CompletarEventos(Nivel nivel, int neutralizados)
        {
            for (var i = 0; i < nivel.Estado.TotalDeEventos; i++)
            {
                nivel.Estado.RegistrarAparicion();
            }

            for (var i = 0; i < nivel.Estado.TotalDeEventos; i++)
            {
                nivel.Estado.RegistrarFin(fueNeutralizado: i < neutralizados);
            }
        }
    }
}
