#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>Fase 7. Wave planner: spawning, clearing, preparation pause, skipping and the last wave.</summary>
    public class OleadasTests
    {
        private const int A = 0;
        private const int B = 1;
        private readonly List<int> _aparecen = new List<int>();

        // Wave 1: A, B every 1 s, then 3 s of preparation. Wave 2: A, A every 2 s.
        private static PlanificadorDeOleadas CrearPlanificador(Costo bonificacion = default)
        {
            var oleadas = new List<DefinicionDeOleada>
            {
                new DefinicionDeOleada("Primeros calores", new[] { new EntradaDeOleada(A, 1), new EntradaDeOleada(B, 1) }, 1f, 3f),
                new DefinicionDeOleada("Vientos del Valle", new[] { new EntradaDeOleada(A, 2) }, 2f, 0f),
            };
            return new PlanificadorDeOleadas(PlanDeOleadas.Crear(oleadas, bonificacion, 4).Valor);
        }

        [Test]
        public void Secuencia_IntercalaLosTiposDeLaOleada()
        {
            var oleada = new DefinicionDeOleada("Mixta", new[] { new EntradaDeOleada(A, 3), new EntradaDeOleada(B, 1) }, 1f, 1f);

            CollectionAssert.AreEqual(new[] { A, B, A, A }, oleada.Secuencia);
            Assert.AreEqual(4, oleada.TotalDeEventos);
        }

        [Test]
        public void PrimerTick_IniciaLaPrimeraOleadaYApareceCadaIntervalo()
        {
            var planificador = CrearPlanificador();
            var iniciadas = new List<int>();
            planificador.OleadaIniciada += iniciadas.Add;

            planificador.Avanzar(0.5f, 0, _aparecen);
            CollectionAssert.AreEqual(new[] { 0 }, iniciadas);
            CollectionAssert.IsEmpty(_aparecen);
            Assert.IsTrue(planificador.TryObtenerProximo(out var tipo, out var segundos));
            Assert.AreEqual(A, tipo);
            Assert.AreEqual(0.5f, segundos, 0.0001f);

            planificador.Avanzar(0.5f, 0, _aparecen);
            CollectionAssert.AreEqual(new[] { A }, _aparecen);
            planificador.Avanzar(1f, 1, _aparecen);
            CollectionAssert.AreEqual(new[] { B }, _aparecen);
            Assert.AreEqual(FaseDeOleada.Despejando, planificador.Fase);
            Assert.IsFalse(planificador.TryObtenerProximo(out _, out _));
        }

        [Test]
        public void Despejando_EsperaQueTerminenLosEventosAntesDeLaPausa()
        {
            var planificador = CrearPlanificador();
            planificador.Avanzar(2f, 0, _aparecen);
            CollectionAssert.AreEqual(new[] { A, B }, _aparecen);

            planificador.Avanzar(5f, 2, _aparecen);
            Assert.AreEqual(FaseDeOleada.Despejando, planificador.Fase);
            Assert.AreEqual(0, planificador.OleadasSuperadas);

            planificador.Avanzar(0.1f, 0, _aparecen);
            Assert.IsTrue(planificador.EnPreparacion);
            Assert.AreEqual(1, planificador.OleadasSuperadas);
            Assert.AreEqual(1, planificador.IndiceDeOleada);
            Assert.AreEqual("Vientos del Valle", planificador.OleadaActual.Nombre);
            Assert.AreEqual(3f, planificador.SegundosDePreparacionRestantes, 0.0001f);
            Assert.AreEqual(3f, planificador.DuracionDePreparacion, 0.0001f);
        }

        [Test]
        public void Preparacion_DescuentaElTiempoEscaladoEIniciaLaSiguienteOleada()
        {
            var planificador = CrearPlanificador();
            LlevarAPreparacion(planificador);
            var iniciadas = new List<int>();
            planificador.OleadaIniciada += iniciadas.Add;

            planificador.Avanzar(0f, 0, _aparecen);
            Assert.AreEqual(3f, planificador.SegundosDePreparacionRestantes, 0.0001f);
            planificador.Avanzar(1f, 0, _aparecen);
            Assert.AreEqual(2f, planificador.SegundosDePreparacionRestantes, 0.0001f);
            Assert.IsTrue(planificador.TryObtenerProximo(out var tipo, out var segundos));
            Assert.AreEqual(A, tipo);
            Assert.AreEqual(4f, segundos, 0.0001f);

            // A x3 tick overshoots the pause: the leftover second counts toward the new wave.
            planificador.Avanzar(3f, 0, _aparecen);
            Assert.AreEqual(FaseDeOleada.EnOleada, planificador.Fase);
            CollectionAssert.AreEqual(new[] { 1 }, iniciadas);
            CollectionAssert.IsEmpty(_aparecen);
            Assert.IsTrue(planificador.TryObtenerProximo(out _, out segundos));
            Assert.AreEqual(1f, segundos, 0.0001f);
        }

        [Test]
        public void LanzarSiguienteOleada_TerminaLaPausaYDevuelveLaBonificacion()
        {
            var planificador = CrearPlanificador(new Costo(15, 5));
            Assert.IsFalse(planificador.LanzarSiguienteOleada().EsExito);
            LlevarAPreparacion(planificador);

            var resultado = planificador.LanzarSiguienteOleada();

            Assert.IsTrue(resultado.EsExito);
            Assert.AreEqual(new Costo(15, 5), resultado.Valor);
            Assert.AreEqual(FaseDeOleada.EnOleada, planificador.Fase);
            Assert.AreEqual(0f, planificador.SegundosDePreparacionRestantes);
            Assert.AreEqual("No hay una pausa de preparación en curso.", planificador.LanzarSiguienteOleada().Error);
        }

        [Test]
        public void UltimaOleada_TerminaSinPausa()
        {
            var planificador = CrearPlanificador();
            LlevarAPreparacion(planificador);
            planificador.LanzarSiguienteOleada();

            planificador.Avanzar(4f, 0, _aparecen);
            CollectionAssert.AreEqual(new[] { A, A }, _aparecen);
            planificador.Avanzar(1f, 2, _aparecen);
            planificador.Avanzar(1f, 0, _aparecen);

            Assert.IsTrue(planificador.Terminado);
            Assert.IsFalse(planificador.EnPreparacion);
            Assert.AreEqual(2, planificador.OleadasSuperadas);
            Assert.IsFalse(planificador.TryObtenerProximo(out _, out _));
            planificador.Avanzar(10f, 0, _aparecen);
            CollectionAssert.IsEmpty(_aparecen);
        }

        private void LlevarAPreparacion(PlanificadorDeOleadas planificador)
        {
            planificador.Avanzar(2f, 0, _aparecen);
            planificador.Avanzar(0.1f, 0, _aparecen);
            Assert.IsTrue(planificador.EnPreparacion);
        }
    }
}
