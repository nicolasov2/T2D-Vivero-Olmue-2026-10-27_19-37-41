#nullable enable
using System;
using System.Linq;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>Domain tests for event neutralization rewards, integrity repair and station repair service.</summary>
    public class EconomiaYReparacionTests
    {
        [Test]
        public void DefinicionEvento_SinRecompensaExplicita_UsaCeroCero()
        {
            var definicion = new DefinicionEvento("Ola de prueba", 1.8f, 20, new EfectoOlaDeCalor());

            Assert.AreEqual(new Costo(0, 0), definicion.RecompensaAlNeutralizar);
        }

        [Test]
        public void DefinicionEvento_ConRecompensaPersonalizada_LaConserva()
        {
            var recompensa = new Costo(20, 15);
            var definicion = new DefinicionEvento("Ola de calor", 1.8f, 20, new EfectoOlaDeCalor(), 3, recompensa);

            Assert.AreEqual(recompensa, definicion.RecompensaAlNeutralizar);
        }

        [TestCase(-1, 0, "La recompensa de agua")]
        [TestCase(0, -1, "La recompensa de energía")]
        public void DefinicionEvento_BuscarError_RechazaRecompensasNegativas(int agua, int energia, string prefijoEsperado)
        {
            var error = DefinicionEvento.BuscarError("Ola de calor", 1.8f, 20, 0, 0, agua, energia);

            StringAssert.StartsWith(prefijoEsperado, error);
            StringAssert.Contains("Ola de calor", error);
        }

        [Test]
        public void DefinicionEvento_BuscarError_ConRecompensasNoNegativas_NoReportaError()
        {
            Assert.IsEmpty(DefinicionEvento.BuscarError("Ola de calor", 1.8f, 20, 0, 0, 20, 15));
            Assert.IsEmpty(DefinicionEvento.BuscarError("Ola de calor", 1.8f, 20, 0, 0, 0, 0));
        }

        [Test]
        public void Microaspersor_EnImpactoParcial_NoAbonaRecompensaNiLaReportaEnRafaga()
        {
            var nivel = NivelDePrueba.Construir();
            var microaspersor = new Microaspersor();
            var camara = new DefinicionEstacion("Cámara de prueba", new Costo(10, 10), 2, 3);
            nivel.Construccion.IntentarColocar(camara, new Posicion(1, 1));
            var evento = new EventoEstres(
                new DefinicionEvento("Ola de calor", 1f, 20, new EfectoOlaDeCalor(), 3, new Costo(20, 15)),
                nivel.Rutas[0]);

            var rafagas = microaspersor.Avanzar(
                1.5f,
                nivel.Pasillos.Pasillos,
                nivel.Construccion.Estaciones,
                new[] { evento },
                nivel.Creditos);

            var rafaga = rafagas.Single();
            Assert.IsFalse(evento.Neutralizado);
            Assert.AreEqual(new Costo(0, 0), rafaga.RecompensaObtenida);
            Assert.AreEqual(88, nivel.Creditos.Agua);
            Assert.AreEqual(90, nivel.Creditos.Energia);
        }

        [Test]
        public void Microaspersor_AlNeutralizarEvento_AbonaRecompensaYLaReportaEnRafaga()
        {
            var nivel = NivelDePrueba.Construir();
            var microaspersor = new Microaspersor();
            var camara = new DefinicionEstacion("Cámara de prueba", new Costo(10, 10), 2, 3);
            nivel.Construccion.IntentarColocar(camara, new Posicion(1, 1));
            var recompensa = new Costo(20, 15);
            var evento = new EventoEstres(
                new DefinicionEvento("Ola de calor", 1f, 20, new EfectoOlaDeCalor(), 2, recompensa),
                nivel.Rutas[0]);

            var primera = microaspersor.Avanzar(
                1.5f,
                nivel.Pasillos.Pasillos,
                nivel.Construccion.Estaciones,
                new[] { evento },
                nivel.Creditos).Single();
            Assert.AreEqual(new Costo(0, 0), primera.RecompensaObtenida);
            Assert.AreEqual(88, nivel.Creditos.Agua);
            Assert.AreEqual(90, nivel.Creditos.Energia);

            var segunda = microaspersor.Avanzar(
                1.5f,
                nivel.Pasillos.Pasillos,
                nivel.Construccion.Estaciones,
                new[] { evento },
                nivel.Creditos).Single();

            Assert.IsTrue(evento.Neutralizado);
            Assert.AreEqual(recompensa, segunda.RecompensaObtenida);
            // 88 - 2 (burst cost) + 20 (reward) = 106 water; 90 + 15 = 105 energy.
            Assert.AreEqual(106, nivel.Creditos.Agua);
            Assert.AreEqual(105, nivel.Creditos.Energia);
        }

        [Test]
        public void Microaspersor_AlNeutralizarVariosEventosEnUnaRafaga_SumaRecompensas()
        {
            var nivel = NivelDePrueba.Construir();
            var microaspersor = new Microaspersor();
            var camara = new DefinicionEstacion("Cámara de prueba", new Costo(10, 10), 2, 3);
            nivel.Construccion.IntentarColocar(camara, new Posicion(1, 1));
            var ola = new EventoEstres(
                new DefinicionEvento("Ola", 1f, 20, new EfectoOlaDeCalor(), 1, new Costo(20, 15)),
                nivel.Rutas[0]);
            var viento = new EventoEstres(
                new DefinicionEvento("Viento", 1f, 12, new EfectoViento(1, 1), 1, new Costo(15, 20)),
                nivel.Rutas[0]);

            var rafaga = microaspersor.Avanzar(
                1.5f,
                nivel.Pasillos.Pasillos,
                nivel.Construccion.Estaciones,
                new[] { ola, viento },
                nivel.Creditos).Single();

            Assert.AreEqual(2, microaspersor.EventosNeutralizados);
            Assert.AreEqual(new Costo(35, 35), rafaga.RecompensaObtenida);
            Assert.AreEqual(123, nivel.Creditos.Agua);
            Assert.AreEqual(125, nivel.Creditos.Energia);
        }

        [Test]
        public void Integridad_Reparar_ClampeaAlMaximoYDisparaCambioSoloSiSube()
        {
            var integridad = new Integridad(6);
            var cambios = 0;
            integridad.Cambio += () => cambios++;

            Assert.AreEqual(0, integridad.Reparar(2));
            Assert.AreEqual(0, cambios);

            integridad.RecibirDanio(4);
            cambios = 0;

            Assert.AreEqual(0, integridad.Reparar(0));
            Assert.AreEqual(0, cambios);

            Assert.AreEqual(2, integridad.Reparar(2));
            Assert.AreEqual(4, integridad.Actual);
            Assert.AreEqual(1, cambios);

            Assert.AreEqual(2, integridad.Reparar(10));
            Assert.AreEqual(6, integridad.Actual);
            Assert.AreEqual(2, cambios);

            Assert.AreEqual(0, integridad.Reparar(1));
            Assert.AreEqual(2, cambios);
        }

        [Test]
        public void Integridad_RepararNegativo_LanzaExcepcion()
        {
            var integridad = new Integridad(6);

            Assert.Throws<ArgumentOutOfRangeException>(() => integridad.Reparar(-1));
        }

        [Test]
        public void Integridad_RepararPorCompleto_RestauraDesdeFueraDeServicio()
        {
            var integridad = new Integridad(6);
            integridad.RecibirDanio(6);
            Assert.IsTrue(integridad.EstaFueraDeServicio);

            var cambios = 0;
            integridad.Cambio += () => cambios++;

            var restaurados = integridad.RepararPorCompleto();

            Assert.AreEqual(6, restaurados);
            Assert.AreEqual(6, integridad.Actual);
            Assert.IsFalse(integridad.EstaFueraDeServicio);
            Assert.AreEqual(1, cambios);

            Assert.AreEqual(0, integridad.RepararPorCompleto());
            Assert.AreEqual(1, cambios);
        }

        [Test]
        public void ServicioDeConstruccion_CostoDeReparacion_CalculaUnTercioDeAguaYUnCuartoDeEnergia()
        {
            var nivel = NivelDePrueba.Construir();
            var estacion = nivel.Construccion.IntentarColocar(NivelDePrueba.Camara(), NivelDePrueba.SueloLibre).Valor;

            Assert.AreEqual(new Costo(20, 10), nivel.Construccion.CostoDeReparacion(estacion));
        }

        [Test]
        public void ServicioDeConstruccion_Reparar_EstacionDaniadaCobraRestauraYNotifica()
        {
            var nivel = NivelDePrueba.Construir();
            var estacion = nivel.Construccion.IntentarColocar(NivelDePrueba.Camara(), NivelDePrueba.SueloLibre).Valor;
            estacion.Integridad.RecibirDanio(2);
            Estacion? reparada = null;
            var costoNotificado = default(Costo);
            nivel.Construccion.EstacionReparada += (e, costo) =>
            {
                reparada = e;
                costoNotificado = costo;
            };

            var resultado = nivel.Construccion.Reparar(estacion);

            Assert.IsTrue(resultado.EsExito);
            Assert.AreEqual(new Costo(20, 10), resultado.Valor);
            Assert.AreEqual(estacion.Integridad.Maxima, estacion.Integridad.Actual);
            Assert.AreEqual(20, nivel.Creditos.Agua);
            Assert.AreEqual(50, nivel.Creditos.Energia);
            Assert.AreSame(estacion, reparada);
            Assert.AreEqual(new Costo(20, 10), costoNotificado);
        }

        [Test]
        public void ServicioDeConstruccion_Reparar_RecuperaEstacionFueraDeServicioParaVolverARegar()
        {
            var nivel = NivelDePrueba.Construir();
            var camara = new DefinicionEstacion("Cámara de prueba", new Costo(30, 20), 2, 6);
            var estacion = nivel.Construccion.IntentarColocar(camara, new Posicion(1, 1)).Valor;
            estacion.Integridad.RecibirDanio(6);
            Assert.IsFalse(estacion.EstaOperativa);

            var resultado = nivel.Construccion.Reparar(estacion);

            Assert.IsTrue(resultado.EsExito);
            Assert.IsTrue(estacion.EstaOperativa);
            Assert.AreEqual(6, estacion.Integridad.Actual);

            var microaspersor = new Microaspersor();
            var plantin = nivel.Pasillos.Pasillos[0].Plantines[0];
            plantin.Hidratacion.Deshidratar(70);

            var rafagas = microaspersor.Avanzar(
                1.5f,
                nivel.Pasillos.Pasillos,
                nivel.Construccion.Estaciones,
                Array.Empty<EventoEstres>(),
                nivel.Creditos);

            Assert.AreEqual(1, rafagas.Count);
            Assert.AreEqual(45, plantin.Hidratacion.Actual);
        }

        [Test]
        public void ServicioDeConstruccion_Reparar_ConIntegridadCompleta_RechazaSinCobrar()
        {
            var nivel = NivelDePrueba.Construir();
            var estacion = nivel.Construccion.IntentarColocar(NivelDePrueba.Camara(), NivelDePrueba.SueloLibre).Valor;
            var aguaAntes = nivel.Creditos.Agua;
            var energiaAntes = nivel.Creditos.Energia;
            var disparos = 0;
            nivel.Construccion.EstacionReparada += (_, _) => disparos++;

            var resultado = nivel.Construccion.Reparar(estacion);

            Assert.IsFalse(resultado.EsExito);
            Assert.AreEqual(ResultadoReparacion.IntegridadCompleta, resultado.Error);
            Assert.AreEqual(aguaAntes, nivel.Creditos.Agua);
            Assert.AreEqual(energiaAntes, nivel.Creditos.Energia);
            Assert.AreEqual(0, disparos);
        }

        [Test]
        public void ServicioDeConstruccion_Reparar_SinCreditosSuficientes_RechazaSinCambiarNada()
        {
            var nivel = NivelDePrueba.Construir();
            var estacion = nivel.Construccion.IntentarColocar(NivelDePrueba.Camara(), NivelDePrueba.SueloLibre).Valor;
            estacion.Integridad.RecibirDanio(2);
            // Leave only 10 water (repair needs 20 water, 10 energy).
            nivel.Creditos.Pagar(new Costo(30, 0));
            var disparos = 0;
            nivel.Construccion.EstacionReparada += (_, _) => disparos++;

            var resultado = nivel.Construccion.Reparar(estacion);

            Assert.IsFalse(resultado.EsExito);
            Assert.AreEqual(ResultadoReparacion.SinCreditos, resultado.Error);
            Assert.AreEqual(1, estacion.Integridad.Actual);
            Assert.AreEqual(10, nivel.Creditos.Agua);
            Assert.AreEqual(60, nivel.Creditos.Energia);
            Assert.AreEqual(0, disparos);
        }

        [Test]
        public void ServicioDeConstruccion_Reparar_EstacionNoRegistrada_RechazaSinCobrar()
        {
            var nivel = NivelDePrueba.Construir();
            var estacion = nivel.Construccion.IntentarColocar(NivelDePrueba.Camara(), NivelDePrueba.SueloLibre).Valor;
            estacion.Integridad.RecibirDanio(1);
            nivel.Construccion.Desmantelar(estacion);
            var aguaAntes = nivel.Creditos.Agua;
            var energiaAntes = nivel.Creditos.Energia;
            var disparos = 0;
            nivel.Construccion.EstacionReparada += (_, _) => disparos++;

            var resultado = nivel.Construccion.Reparar(estacion);

            Assert.IsFalse(resultado.EsExito);
            Assert.AreEqual(ResultadoReparacion.EstacionNoEncontrada, resultado.Error);
            Assert.AreEqual(aguaAntes, nivel.Creditos.Agua);
            Assert.AreEqual(energiaAntes, nivel.Creditos.Energia);
            Assert.AreEqual(0, disparos);
        }
    }
}
