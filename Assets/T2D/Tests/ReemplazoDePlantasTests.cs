using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>UT 1693. Replacement is limited to plant cells, charges the new species and resets hydration.</summary>
    public class ReemplazoDePlantasTests
    {
        private Nivel _nivel;
        private Plantin _palto;

        [SetUp]
        public void Preparar()
        {
            _nivel = NivelDePrueba.Construir();
            _palto = _nivel.Pasillos.PlantinEn(new Posicion(2, 0));
        }

        [Test]
        public void PuedeReemplazar_SoloEnUnaCasillaConPlanta()
        {
            Assert.IsTrue(_nivel.ReemplazoDePlantas.PuedeReemplazar(_palto.Posicion));
            Assert.IsFalse(_nivel.ReemplazoDePlantas.PuedeReemplazar(NivelDePrueba.SueloLibre));
        }

        [Test]
        public void Catalogo_ExponeEspeciesYPreciosDeReemplazo()
        {
            CollectionAssert.AreEqual(
                new[] { Especie.Palto, Especie.Citrico },
                CatalogoDePlantas.EspeciesDisponibles);
            Assert.AreEqual(new Costo(30, 20), CatalogoDePlantas.CostoDeReemplazo(Especie.Palto));
            Assert.AreEqual(new Costo(20, 15), CatalogoDePlantas.CostoDeReemplazo(Especie.Citrico));
        }

        [Test]
        public void Reemplazar_ConservaCasillaCobraPrecioYReiniciaHidratacion()
        {
            _palto.Hidratacion.Deshidratar(65);
            var cambiosDeEspecie = 0;
            _palto.EspecieCambiada += _ => cambiosDeEspecie++;

            var resultado = _nivel.ReemplazoDePlantas.IntentarReemplazar(
                _palto.Posicion,
                Especie.Citrico);

            Assert.IsTrue(resultado.EsExito);
            Assert.AreSame(_palto, resultado.Valor);
            Assert.AreEqual(new Posicion(2, 0), resultado.Valor.Posicion);
            Assert.AreEqual(Especie.Citrico, resultado.Valor.Especie);
            Assert.AreEqual(Hidratacion.Maxima, resultado.Valor.Hidratacion.Actual);
            Assert.AreEqual(80, _nivel.Creditos.Agua);
            Assert.AreEqual(85, _nivel.Creditos.Energia);
            Assert.AreEqual(1, cambiosDeEspecie);
        }

        [Test]
        public void CreditosInsuficientes_NoReemplazaNiConsumeRecursos()
        {
            _palto.Hidratacion.Deshidratar(40);
            _nivel.Creditos.Pagar(new Costo(90, 90));

            var resultado = _nivel.ReemplazoDePlantas.IntentarReemplazar(
                _palto.Posicion,
                Especie.Citrico);

            Assert.IsFalse(resultado.EsExito);
            Assert.AreEqual(ResultadoDeReemplazo.CreditosInsuficientes, resultado.Error);
            Assert.AreEqual(Especie.Palto, _palto.Especie);
            Assert.AreEqual(60, _palto.Hidratacion.Actual);
            Assert.AreEqual(10, _nivel.Creditos.Agua);
            Assert.AreEqual(10, _nivel.Creditos.Energia);
        }

        [Test]
        public void CasillaVacia_NoPermiteReemplazoNiCobro()
        {
            var resultado = _nivel.ReemplazoDePlantas.IntentarReemplazar(
                NivelDePrueba.SueloLibre,
                Especie.Citrico);

            Assert.IsFalse(resultado.EsExito);
            Assert.AreEqual(ResultadoDeReemplazo.CasillaSinPlanta, resultado.Error);
            Assert.AreEqual(100, _nivel.Creditos.Agua);
            Assert.AreEqual(100, _nivel.Creditos.Energia);
        }

        [Test]
        public void ReemplazarPorLaMismaEspecie_NoConsumeRecursos()
        {
            var resultado = _nivel.ReemplazoDePlantas.IntentarReemplazar(
                _palto.Posicion,
                Especie.Palto);

            Assert.IsFalse(resultado.EsExito);
            Assert.AreEqual(ResultadoDeReemplazo.MismaEspecie, resultado.Error);
            Assert.AreEqual(Especie.Palto, _palto.Especie);
            Assert.AreEqual(100, _nivel.Creditos.Agua);
            Assert.AreEqual(100, _nivel.Creditos.Energia);
        }

        [Test]
        public void CancelarSelector_NoModificaLaPlantaNiConsumeRecursos()
        {
            var selector = new SelectorDeReemplazo();
            selector.Abrir(_palto);
            selector.Elegir(Especie.Citrico);

            selector.Cancelar();

            Assert.IsFalse(selector.EstaAbierto);
            Assert.IsFalse(selector.EspecieElegida.HasValue);
            Assert.AreEqual(Especie.Palto, _palto.Especie);
            Assert.AreEqual(100, _nivel.Creditos.Agua);
            Assert.AreEqual(100, _nivel.Creditos.Energia);
        }

        [Test]
        public void ConfirmarSelector_SoloReemplazaTrasElegirUnaEspecie()
        {
            var selector = new SelectorDeReemplazo();
            selector.Abrir(_palto);

            var sinEspecie = selector.Confirmar(_nivel.ReemplazoDePlantas);

            Assert.IsFalse(sinEspecie.EsExito);
            Assert.AreEqual(ResultadoDeReemplazo.SinEspecieElegida, sinEspecie.Error);
            Assert.AreEqual(100, _nivel.Creditos.Agua);

            selector.Elegir(Especie.Citrico);
            var resultado = selector.Confirmar(_nivel.ReemplazoDePlantas);

            Assert.IsTrue(resultado.EsExito);
            Assert.IsFalse(selector.EstaAbierto);
            Assert.AreEqual(Especie.Citrico, _palto.Especie);
            Assert.AreEqual(80, _nivel.Creditos.Agua);
        }

        [Test]
        public void ConfirmarSelector_SinCreditosMantieneAbiertoElSelectorSinCambios()
        {
            var selector = new SelectorDeReemplazo();
            selector.Abrir(_palto);
            selector.Elegir(Especie.Citrico);
            _nivel.Creditos.Pagar(new Costo(90, 90));

            var resultado = selector.Confirmar(_nivel.ReemplazoDePlantas);

            Assert.IsFalse(resultado.EsExito);
            Assert.AreEqual(ResultadoDeReemplazo.CreditosInsuficientes, resultado.Error);
            Assert.IsTrue(selector.EstaAbierto);
            Assert.AreEqual(Especie.Palto, _palto.Especie);
            Assert.AreEqual(10, _nivel.Creditos.Agua);
            Assert.AreEqual(10, _nivel.Creditos.Energia);
        }

        [Test]
        public void EspecieNoDisponible_NoPermiteReemplazarNiCobrar()
        {
            var resultado = _nivel.ReemplazoDePlantas.IntentarReemplazar(
                _palto.Posicion,
                (Especie)99);

            Assert.IsFalse(resultado.EsExito);
            Assert.AreEqual(ResultadoDeReemplazo.EspecieNoDisponible, resultado.Error);
            Assert.AreEqual(Especie.Palto, _palto.Especie);
            Assert.AreEqual(100, _nivel.Creditos.Agua);
            Assert.AreEqual(100, _nivel.Creditos.Energia);
        }
    }
}
