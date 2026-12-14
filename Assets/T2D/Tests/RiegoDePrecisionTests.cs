#nullable enable
using System.Linq;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>UT 1751. Automatic water bursts for critical seedlings and stress events.</summary>
    public class RiegoDePrecisionTests
    {
        private Nivel _nivel = null!;
        private Microaspersor _microaspersor = null!;
        private DefinicionEstacion _camara = null!;

        [SetUp]
        public void Preparar()
        {
            _nivel = NivelDePrueba.Construir();
            _microaspersor = new Microaspersor();
            _camara = new DefinicionEstacion("Cámara de prueba", new Costo(10, 10), 2, 3);
        }

        [Test]
        public void PA1_LaCamaraRiegaFocosCadaUnoPuntoCincoSegundosYGastaDosDeAgua()
        {
            var camara = CrearCamara(new Posicion(1, 1));
            var plantin = _nivel.Pasillos.Pasillos[0].Plantines[0];
            plantin.Hidratacion.Deshidratar(70);

            Assert.IsEmpty(Avanzar(1.49f));
            Assert.AreEqual(30, plantin.Hidratacion.Actual);
            Assert.AreEqual(90, _nivel.Creditos.Agua);

            var rafagas = Avanzar(0.02f);

            Assert.AreEqual(1, rafagas.Count);
            Assert.AreSame(camara, rafagas[0].Estacion);
            Assert.AreEqual(45, plantin.Hidratacion.Actual);
            Assert.AreEqual(88, _nivel.Creditos.Agua);
            Assert.AreEqual(90, _nivel.Creditos.Energia);
            Assert.Contains(plantin.Posicion, rafagas[0].CasillasAfectadas.ToArray());
        }

        [Test]
        public void PA1_SinFocosNiEventosLaCamaraNoGastaAgua()
        {
            CrearCamara(new Posicion(1, 1));

            var rafagas = Avanzar(1.5f);

            Assert.IsEmpty(rafagas);
            Assert.AreEqual(90, _nivel.Creditos.Agua);
        }

        [Test]
        public void PA1_SinAguaSuficienteNoLanzaNiHidrata()
        {
            CrearCamara(new Posicion(1, 1));
            var plantin = _nivel.Pasillos.Pasillos[0].Plantines[0];
            plantin.Hidratacion.Deshidratar(70);
            _nivel.Creditos.Pagar(new Costo(_nivel.Creditos.Agua, _nivel.Creditos.Energia));

            var rafagas = Avanzar(1.5f);

            Assert.IsEmpty(rafagas);
            Assert.AreEqual(30, plantin.Hidratacion.Actual);
            Assert.AreEqual(0, _nivel.Creditos.Agua);
        }

        [Test]
        public void PA2_DosCamarasRieganElMismoFocoPorSeparadoSinSuperarCien()
        {
            CrearCamara(new Posicion(1, 1));
            CrearCamara(new Posicion(4, 1));
            var plantin = _nivel.Pasillos.Pasillos[0].Plantines[1];
            plantin.Hidratacion.Deshidratar(70);

            var rafagas = Avanzar(1.5f);

            Assert.AreEqual(2, rafagas.Count);
            Assert.AreEqual(60, plantin.Hidratacion.Actual);
            Assert.LessOrEqual(plantin.Hidratacion.Actual, Hidratacion.Maxima);
        }

        [Test]
        public void PA2_LaRafagaNoReviveUnPlantinMarchito()
        {
            CrearCamara(new Posicion(1, 1));
            var plantin = _nivel.Pasillos.Pasillos[0].Plantines[0];
            plantin.Hidratacion.Deshidratar(Hidratacion.Maxima);

            var rafagas = Avanzar(1.5f);

            Assert.AreEqual(1, rafagas.Count);
            Assert.AreEqual(0, plantin.Hidratacion.Actual);
            Assert.IsTrue(plantin.EstaMarchito);
        }

        [Test]
        public void PA3_LaRafagaReduceLaIntensidadYNeutralizaAlLlegarACeroSinDaniarElSilo()
        {
            var camara = CrearCamara(new Posicion(1, 1));
            var evento = NuevoEvento(intensidad: 3);
            Assert.AreEqual(3, evento.IntensidadRestante);

            Assert.AreEqual(1, Avanzar(1.5f, evento).Single().EventosImpactados);
            Assert.AreEqual(2, evento.IntensidadRestante);
            Avanzar(1.5f, evento);
            Assert.AreEqual(1, evento.IntensidadRestante);
            Avanzar(1.5f, evento);

            Assert.IsTrue(evento.Neutralizado);
            Assert.AreEqual(1, _microaspersor.EventosNeutralizados);
            Assert.AreEqual(50, _nivel.Silo.Agua);
            Assert.AreEqual(AvanceEvento.Neutralizado, evento.Avanzar(100f, _nivel));
            Assert.AreEqual(50, _nivel.Silo.Agua);
            Assert.IsTrue(camara.EstaOperativa);
        }

        [Test]
        public void PA3_UnEventoFueraDeCoberturaNoConsumeAgua()
        {
            CrearCamara(new Posicion(5, 0));
            var evento = NuevoEvento(intensidad: 3);

            var rafagas = Avanzar(1.5f, evento);

            Assert.IsEmpty(rafagas);
            Assert.AreEqual(3, evento.IntensidadRestante);
            Assert.AreEqual(90, _nivel.Creditos.Agua);
        }

        [Test]
        public void PA4_UnaCamaraFueraDeServicioNoRiega()
        {
            var camara = CrearCamara(new Posicion(1, 1));
            var plantin = _nivel.Pasillos.Pasillos[0].Plantines[0];
            plantin.Hidratacion.Deshidratar(70);
            camara.Integridad.RecibirDanio(camara.Integridad.Actual);

            var rafagas = Avanzar(3f);

            Assert.IsEmpty(rafagas);
            Assert.AreEqual(30, plantin.Hidratacion.Actual);
            Assert.AreEqual(90, _nivel.Creditos.Agua);
        }

        [Test]
        public void PotenciaUnoNeutralizaUnEventoEnTresRafagas()
        {
            CrearCamara(new Posicion(1, 1));
            var evento = NuevoEvento(intensidad: 3);

            Avanzar(4.5f, evento);

            Assert.IsTrue(evento.Neutralizado);
            Assert.AreEqual(1, _microaspersor.EventosNeutralizados);
        }

        private Estacion CrearCamara(Posicion posicion) =>
            _nivel.Construccion.IntentarColocar(_camara, posicion).Valor;

        private EventoEstres NuevoEvento(int intensidad) =>
            new EventoEstres(
                new DefinicionEvento("Vector de prueba", 1f, 5, new EfectoOlaDeCalor(), intensidad),
                _nivel.Rutas[0]);

        private System.Collections.Generic.IReadOnlyList<RafagaDeRiego> Avanzar(
            float segundos,
            params EventoEstres[] eventos) =>
            _microaspersor.Avanzar(
                segundos,
                _nivel.Pasillos.Pasillos,
                _nivel.Construccion.Estaciones,
                eventos,
                _nivel.Creditos);
    }
}
