#nullable enable
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>Unit tests for pure domain audio mixing configuration and mute logic.</summary>
    public class AudioDominioTests
    {
        private const float Tolerancia = 0.0001f;

        [Test]
        public void Predeterminada_TieneVolumenesYEstadoEsperados()
        {
            var configuracion = new ConfiguracionDeAudio();

            Assert.AreEqual(0.35f, configuracion.VolumenMusica, Tolerancia);
            Assert.AreEqual(0.75f, configuracion.VolumenSfx, Tolerancia);
            Assert.IsFalse(configuracion.Silenciado);
            Assert.AreEqual(0.35f, configuracion.GananciaMusicaEfectiva, Tolerancia);
            Assert.AreEqual(0.75f, configuracion.GananciaSfxEfectiva, Tolerancia);
            Assert.AreEqual(configuracion, ConfiguracionDeAudio.Predeterminada);
        }

        [Test]
        public void Constructor_ClampeaValoresFueraDeRango()
        {
            var configuracion = new ConfiguracionDeAudio(-0.4f, 1.85f, false);

            Assert.AreEqual(0f, configuracion.VolumenMusica, Tolerancia);
            Assert.AreEqual(1f, configuracion.VolumenSfx, Tolerancia);
            Assert.AreEqual(0f, configuracion.GananciaMusicaEfectiva, Tolerancia);
            Assert.AreEqual(1f, configuracion.GananciaSfxEfectiva, Tolerancia);
        }

        [Test]
        public void Constructor_ConNaN_UsaValoresPredeterminadosValidos()
        {
            var configuracion = new ConfiguracionDeAudio(float.NaN, float.NaN, false);

            Assert.IsFalse(float.IsNaN(configuracion.VolumenMusica));
            Assert.IsFalse(float.IsNaN(configuracion.VolumenSfx));
            Assert.AreEqual(ConfiguracionDeAudio.VolumenMusicaPredeterminado, configuracion.VolumenMusica, Tolerancia);
            Assert.AreEqual(ConfiguracionDeAudio.VolumenSfxPredeterminado, configuracion.VolumenSfx, Tolerancia);
        }

        [Test]
        public void Constructor_ConInfinitos_ClampeaAExtremosValidos()
        {
            var configuracion = new ConfiguracionDeAudio(float.NegativeInfinity, float.PositiveInfinity, false);

            Assert.AreEqual(0f, configuracion.VolumenMusica, Tolerancia);
            Assert.AreEqual(1f, configuracion.VolumenSfx, Tolerancia);
        }

        [Test]
        public void ConVolumenMusica_ClampeaYResguardaValoresNoFinitos()
        {
            var baseConfig = new ConfiguracionDeAudio(0.45f, 0.8f, false);

            Assert.AreEqual(0f, baseConfig.ConVolumenMusica(-2f).VolumenMusica, Tolerancia);
            Assert.AreEqual(1f, baseConfig.ConVolumenMusica(2.5f).VolumenMusica, Tolerancia);
            Assert.AreEqual(0f, baseConfig.ConVolumenMusica(float.NegativeInfinity).VolumenMusica, Tolerancia);
            Assert.AreEqual(1f, baseConfig.ConVolumenMusica(float.PositiveInfinity).VolumenMusica, Tolerancia);
            Assert.AreEqual(0.45f, baseConfig.ConVolumenMusica(float.NaN).VolumenMusica, Tolerancia);
            Assert.AreEqual(0.8f, baseConfig.ConVolumenMusica(0.6f).VolumenSfx, Tolerancia);
        }

        [Test]
        public void ConVolumenSfx_ClampeaYResguardaValoresNoFinitos()
        {
            var baseConfig = new ConfiguracionDeAudio(0.4f, 0.65f, false);

            Assert.AreEqual(0f, baseConfig.ConVolumenSfx(-0.1f).VolumenSfx, Tolerancia);
            Assert.AreEqual(1f, baseConfig.ConVolumenSfx(3f).VolumenSfx, Tolerancia);
            Assert.AreEqual(0f, baseConfig.ConVolumenSfx(float.NegativeInfinity).VolumenSfx, Tolerancia);
            Assert.AreEqual(1f, baseConfig.ConVolumenSfx(float.PositiveInfinity).VolumenSfx, Tolerancia);
            Assert.AreEqual(0.65f, baseConfig.ConVolumenSfx(float.NaN).VolumenSfx, Tolerancia);
            Assert.AreEqual(0.4f, baseConfig.ConVolumenSfx(0.2f).VolumenMusica, Tolerancia);
        }

        [Test]
        public void ConSilenciado_AnulaGananciasEfectivasSinPerderVolumenesGuardados()
        {
            var activa = new ConfiguracionDeAudio(0.5f, 0.9f, false);

            var silenciada = activa.ConSilenciado(true);

            Assert.IsTrue(silenciada.Silenciado);
            Assert.AreEqual(0.5f, silenciada.VolumenMusica, Tolerancia);
            Assert.AreEqual(0.9f, silenciada.VolumenSfx, Tolerancia);
            Assert.AreEqual(0f, silenciada.GananciaMusicaEfectiva, Tolerancia);
            Assert.AreEqual(0f, silenciada.GananciaSfxEfectiva, Tolerancia);
            Assert.IsFalse(activa.Silenciado);
        }

        [Test]
        public void Desilenciar_RestauraGananciasEfectivasExactas()
        {
            var inicial = new ConfiguracionDeAudio(0.42f, 0.84f, false);
            var silenciada = inicial.ConSilenciado(true);

            var restaurada = silenciada.ConSilenciado(false);

            Assert.IsFalse(restaurada.Silenciado);
            Assert.AreEqual(0.42f, restaurada.GananciaMusicaEfectiva, Tolerancia);
            Assert.AreEqual(0.84f, restaurada.GananciaSfxEfectiva, Tolerancia);
            Assert.AreEqual(inicial, restaurada);
        }

        [Test]
        public void AjustarVolumenMientrasEstaSilenciado_MantieneGananciaCeroHastaDesilenciar()
        {
            var silenciada = new ConfiguracionDeAudio(0.35f, 0.75f, true)
                .ConVolumenMusica(0.6f)
                .ConVolumenSfx(0.25f);

            Assert.IsTrue(silenciada.Silenciado);
            Assert.AreEqual(0.6f, silenciada.VolumenMusica, Tolerancia);
            Assert.AreEqual(0.25f, silenciada.VolumenSfx, Tolerancia);
            Assert.AreEqual(0f, silenciada.GananciaMusicaEfectiva, Tolerancia);
            Assert.AreEqual(0f, silenciada.GananciaSfxEfectiva, Tolerancia);

            var reactivada = silenciada.AlternarSilencio();

            Assert.IsFalse(reactivada.Silenciado);
            Assert.AreEqual(0.6f, reactivada.GananciaMusicaEfectiva, Tolerancia);
            Assert.AreEqual(0.25f, reactivada.GananciaSfxEfectiva, Tolerancia);
        }

        [Test]
        public void IgualdadPorValor_ComparaVolumenesYSilencio()
        {
            var a = new ConfiguracionDeAudio(0.3f, 0.8f, false);
            var b = new ConfiguracionDeAudio(0.3f, 0.8f, false);
            var c = a.ConSilenciado(true);

            Assert.IsTrue(a == b);
            Assert.IsFalse(a != b);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.IsTrue(a != c);
            Assert.IsFalse(a.Equals(c));
        }
    }
}
