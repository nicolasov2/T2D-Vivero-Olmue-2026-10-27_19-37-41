using System;
using System.Linq;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>UT 1691 Plantas. Palto row at (2,0)-(3,0), citrus row at (4,4)-(5,4), route on row 2.</summary>
    public class PlantasTests
    {
        private Nivel _nivel;
        private PasilloDePlantines _palto;

        [SetUp]
        public void Preparar()
        {
            _nivel = NivelDePrueba.Construir();
            _palto = _nivel.Pasillos.Pasillos[0];
        }

        [Test]
        public void PA1_AlEmpezar_CadaPlantinTieneCienDeHidratacion()
        {
            foreach (var pasillo in _nivel.Pasillos.Pasillos)
            {
                CollectionAssert.AreEqual(pasillo.Casillas, pasillo.Plantines.Select(plantin => plantin.Posicion));
                Assert.IsTrue(pasillo.Plantines.All(plantin => plantin.Hidratacion.Actual == 100 && plantin.Especie == pasillo.Especie));
                Assert.AreEqual(100, pasillo.Hidratacion.Actual);
                Assert.AreEqual(0, pasillo.CantidadDeMarchitos);
            }
        }

        [Test]
        public void PA2_CuandoPasaUnVector_TodosLosPlantinesDelPasilloPierdenHidratacion()
        {
            NuevoVector(10).Avanzar(1f, _nivel);

            Assert.IsTrue(_palto.Plantines.All(plantin => plantin.Hidratacion.Actual == 90));
            Assert.AreEqual(90, _palto.Hidratacion.Actual);
        }

        [Test]
        public void PA3_UnPlantinQueLlegaACero_SeMarchita()
        {
            NuevoVector(60).Avanzar(20f, _nivel);

            Assert.IsTrue(_palto.Plantines.All(plantin => plantin.EstaMarchito));
            Assert.AreEqual(2, _palto.CantidadDeMarchitos);
        }

        [Test]
        public void PA3_UnPlantinMarchito_NoBajaDeCeroNiVuelveASubirSolo()
        {
            var plantin = _palto.Plantines[0];
            plantin.Hidratacion.Deshidratar(95);
            plantin.Hidratacion.Deshidratar(10);

            Assert.AreEqual(0, plantin.Hidratacion.Deshidratar(10));
            Assert.AreEqual(0, plantin.Hidratacion.Hidratar(50));
            Assert.IsTrue(plantin.EstaMarchito);
        }

        [Test]
        public void CadaPlantinTieneSuPropioEstado()
        {
            _palto.Plantines[0].Hidratacion.Deshidratar(100);

            Assert.IsFalse(_palto.Plantines[1].EstaMarchito);
            Assert.AreEqual(1, _palto.CantidadDeMarchitos);
            Assert.AreEqual(50, _palto.Hidratacion.Actual);
        }

        [Test]
        public void ElPromedioSoloEsCeroConTodosMarchitos()
        {
            _palto.Plantines[0].Hidratacion.Deshidratar(100);
            _palto.Plantines[1].Hidratacion.Deshidratar(99);

            Assert.AreEqual(1, _palto.Hidratacion.Actual);
        }

        [Test]
        public void Hidratar_NoPasaDeCien()
        {
            var hidratacion = new Hidratacion();
            hidratacion.Deshidratar(10);

            Assert.AreEqual(10, hidratacion.Hidratar(50));
            Assert.AreEqual(Hidratacion.Maxima, hidratacion.Actual);
        }

        [Test]
        public void Restablecer_RecuperaUnMarchitoYAvisaUnaVez()
        {
            var hidratacion = new Hidratacion();
            hidratacion.Deshidratar(100);
            var avisos = 0;
            hidratacion.Cambio += () => avisos++;

            hidratacion.Restablecer();
            hidratacion.Restablecer();

            Assert.AreEqual(Hidratacion.Maxima, hidratacion.Actual);
            Assert.AreEqual(1, avisos);
        }

        [Test]
        public void CantidadNegativa_Lanza()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Hidratacion().Hidratar(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => _palto.Deshidratar(-1));
        }

        private EventoEstres NuevoVector(int danio) =>
            new EventoEstres(new DefinicionEvento("Vector de deshidratación", 1f, 5, new EfectoDeshidratacion(2, danio)), _nivel.Rutas[0]);
    }
}
