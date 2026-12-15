#nullable enable
using System;
using System.Collections.Generic;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>Fase 7. Invalid wave configurations are rejected with a message the console can show.</summary>
    public class ValidacionDeOleadasTests
    {
        private static readonly EntradaDeOleada[] UnEvento = { new EntradaDeOleada(0, 1) };

        private static DefinicionDeOleada Oleada(int cantidad, float pausa = 5f) =>
            new DefinicionDeOleada("Oleada", new[] { new EntradaDeOleada(0, cantidad) }, 1f, pausa);

        [TestCase(0f, "La oleada \"Calor\" necesita un intervalo mayor que 0 s (vale 0).")]
        [TestCase(-2f, "La oleada \"Calor\" necesita un intervalo mayor que 0 s (vale -2).")]
        public void Intervalo_CeroONegativo_SeRechaza(float intervalo, string mensaje)
        {
            Assert.AreEqual(mensaje, DefinicionDeOleada.BuscarError("Calor", UnEvento, intervalo, 1f));
            var excepcion = Assert.Throws<ArgumentException>(() => new DefinicionDeOleada("Calor", UnEvento, intervalo, 1f));
            StringAssert.StartsWith(mensaje, excepcion.Message);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Cantidad_CeroONegativa_SeRechaza(int cantidad)
        {
            var error = DefinicionDeOleada.BuscarError("Calor", new[] { new EntradaDeOleada(0, cantidad) }, 1f, 1f);

            Assert.AreEqual($"La oleada \"Calor\" necesita una cantidad mayor que 0 en cada evento (vale {cantidad}).", error);
        }

        [Test]
        public void PausaNegativa_TipoInvalidoYSinEventos_SeRechazan()
        {
            Assert.AreEqual(
                "La oleada \"Calor\" no puede tener una pausa de preparación negativa (vale -1).",
                DefinicionDeOleada.BuscarError("Calor", UnEvento, 1f, -1f));
            Assert.AreEqual(
                "La oleada tiene un tipo de evento inválido (-1).",
                DefinicionDeOleada.BuscarError(string.Empty, new[] { new EntradaDeOleada(-1, 1) }, 1f, 1f));
            Assert.AreEqual("La oleada \"Calor\" no tiene eventos.", DefinicionDeOleada.BuscarError("Calor", Array.Empty<EntradaDeOleada>(), 1f, 1f));
            Assert.AreEqual("La oleada \"Calor\" no tiene eventos.", DefinicionDeOleada.BuscarError("Calor", null, 1f, 1f));
            Assert.AreEqual(string.Empty, DefinicionDeOleada.BuscarError("Calor", UnEvento, 1f, 0f));
        }

        [Test]
        public void Plan_VacioONulo_SeRechaza()
        {
            Assert.AreEqual("El plan de oleadas no tiene oleadas.", PlanDeOleadas.Crear(null, default, 12).Error);
            Assert.AreEqual("El plan de oleadas no tiene oleadas.", PlanDeOleadas.Crear(new List<DefinicionDeOleada>(), default, 12).Error);
            Assert.AreEqual("La oleada 2 está vacía.", PlanDeOleadas.Crear(new[] { Oleada(1), null }, default, 2).Error);
        }

        [Test]
        public void Plan_PausaCeroEntreOleadas_SeRechazaPeroNoEnLaUltima()
        {
            var error = PlanDeOleadas.Crear(new[] { Oleada(1, 0f), Oleada(1) }, default, 2).Error;
            Assert.AreEqual("La oleada 1 necesita una pausa de preparación mayor que 0 s antes de la siguiente (vale 0).", error);

            Assert.IsTrue(PlanDeOleadas.Crear(new[] { Oleada(1), Oleada(1, 0f) }, default, 2).EsExito);
        }

        [Test]
        public void Plan_TotalDistintoAlDelNivel_SeRechaza()
        {
            var resultado = PlanDeOleadas.Crear(new[] { Oleada(3), Oleada(4), Oleada(4, 0f) }, default, 12);

            Assert.IsFalse(resultado.EsExito);
            Assert.AreEqual("Las oleadas suman 11 eventos, pero el nivel trae 12.", resultado.Error);
        }

        [Test]
        public void Plan_Valido_SumaEventosYGuardaLaBonificacion()
        {
            var plan = PlanDeOleadas.Crear(new[] { Oleada(3), Oleada(4), Oleada(5, 0f) }, new Costo(15, 0), 12).Valor;

            Assert.AreEqual(12, plan.TotalDeEventos);
            Assert.AreEqual(3, plan.Oleadas.Count);
            Assert.AreEqual(new Costo(15, 0), plan.BonificacionPorAdelantar);
        }

        [Test]
        public void Planificador_ValoresInvalidos_LanzanExcepcion()
        {
            Assert.Throws<ArgumentNullException>(() => new PlanificadorDeOleadas(null!));
            var planificador = new PlanificadorDeOleadas(PlanDeOleadas.Crear(new[] { Oleada(1, 0f) }, default, 1).Valor);

            Assert.Throws<ArgumentOutOfRangeException>(() => planificador.Avanzar(-1f, 0, new List<int>()));
            Assert.Throws<ArgumentOutOfRangeException>(() => planificador.Avanzar(1f, -1, new List<int>()));
            Assert.Throws<ArgumentNullException>(() => planificador.Avanzar(1f, 0, null!));
        }
    }
}
