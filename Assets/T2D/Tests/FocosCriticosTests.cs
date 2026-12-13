#nullable enable
using System.Linq;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>UT 1752. Detection of critical seedlings inside operating station coverage.</summary>
    public class FocosCriticosTests
    {
        private Nivel _nivel = null!;
        private DefinicionEstacion _camara = null!;

        [SetUp]
        public void Preparar()
        {
            _nivel = NivelDePrueba.Construir();
            _camara = new DefinicionEstacion("Cámara de prueba", new Costo(10, 10), 2, 3);
        }

        [Test]
        public void PA2_DetectaCoberturaIncluyendoLasDiagonales()
        {
            CrearCamara(new Posicion(1, 1));

            var deteccion = Detectar();

            Assert.AreEqual(2, deteccion.PlantinesCubiertos.Count);
            Assert.IsTrue(deteccion.PlantinesCubiertos.Any(plantin => plantin.Posicion == new Posicion(3, 0)));
        }

        [Test]
        public void PA2_NoDetectaPlantinesMasAllaDelRadio()
        {
            CrearCamara(new Posicion(2, 3));

            var deteccion = Detectar();

            Assert.IsFalse(deteccion.PlantinesCubiertos.Any(plantin => plantin.Posicion == new Posicion(2, 0)));
            Assert.AreEqual(1, deteccion.PlantinesCubiertos.Count);
        }

        [Test]
        public void PA3_IndiceDeEstresEsCienMenosLaHidratacion()
        {
            var plantin = _nivel.Pasillos.Pasillos[0].Plantines[0];

            plantin.Hidratacion.Deshidratar(70);

            Assert.AreEqual(30, plantin.Hidratacion.Actual);
            Assert.AreEqual(70, plantin.IndiceEstresHidrico);
            Assert.IsTrue(plantin.EsFocoCritico);
        }

        [Test]
        public void PA3_ElFocoCriticoRespetaElUmbralSeco()
        {
            var plantin = _nivel.Pasillos.Pasillos[0].Plantines[0];
            plantin.Hidratacion.Deshidratar(Hidratacion.Maxima - Hidratacion.UmbralSeco - 1);
            Assert.IsFalse(plantin.EsFocoCritico);

            plantin.Hidratacion.Deshidratar(1);

            Assert.IsTrue(plantin.EsFocoCritico);
        }

        [Test]
        public void PA4_SoloLosFocosCubiertosAparecenEnLaDeteccion()
        {
            var plantin = _nivel.Pasillos.Pasillos[0].Plantines[0];
            plantin.Hidratacion.Deshidratar(Hidratacion.Maxima);
            CrearCamara(new Posicion(1, 1));

            var deteccion = Detectar();

            Assert.AreEqual(1, deteccion.FocosCriticos.Count);
            Assert.AreSame(plantin, deteccion.FocosCriticos[0]);
        }

        [Test]
        public void PA4_UnPlantinAlcanzadoPorDosCamarasSeCuentaUnaSolaVez()
        {
            CrearCamara(new Posicion(1, 1));
            CrearCamara(new Posicion(4, 1));

            var deteccion = Detectar();

            Assert.AreEqual(2, deteccion.PlantinesCubiertos.Count);
            Assert.AreEqual(2, deteccion.PlantinesCubiertos.Distinct().Count());
        }

        [Test]
        public void PA4_UnaCamaraFueraDeServicioNoDetecta()
        {
            var camara = CrearCamara(new Posicion(1, 1));
            camara.Integridad.RecibirDanio(camara.Integridad.Actual);

            var deteccion = Detectar();

            Assert.IsEmpty(deteccion.PlantinesCubiertos);
            Assert.IsEmpty(deteccion.FocosCriticos);
        }

        [Test]
        public void PA4_UnPlantinMarchitoSigueSiendoFocoMientrasEstaCubierto()
        {
            var plantin = _nivel.Pasillos.Pasillos[0].Plantines[0];
            plantin.Hidratacion.Deshidratar(Hidratacion.Maxima);
            CrearCamara(new Posicion(1, 1));

            var deteccion = Detectar();

            Assert.AreEqual(100, plantin.IndiceEstresHidrico);
            Assert.IsTrue(plantin.EstaMarchito);
            Assert.IsTrue(deteccion.FocosCriticos.Contains(plantin));
        }

        private Estacion CrearCamara(Posicion posicion) =>
            _nivel.Construccion.IntentarColocar(_camara, posicion).Valor;

        private DeteccionDeFocos Detectar() =>
            DetectorDeFocos.Detectar(_nivel.Pasillos.Pasillos, _nivel.Construccion.Estaciones);
    }
}
