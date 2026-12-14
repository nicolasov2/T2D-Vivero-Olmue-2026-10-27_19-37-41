#nullable enable
using System;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>Unit tests verifying responsive orthographic framing keeps the 16x9 board clear of HUD panels.</summary>
    public class CalculadorDeEncuadreTests
    {
        private const float AnchoMapaOlmue = 16f;
        private const float AltoMapaOlmue = 9f;
        private const float AltoVirtual = 720f;
        private const float MargenIzquierdoVirtual = 204f;
        private const float MargenDerechoVirtual = 204f;
        private const float MargenSuperiorVirtual = 106f;
        private const float MargenInferiorVirtual = 114f;
        private const float Tolerancia = 0.0001f;

        [TestCase(16f / 9f, 1280f, TestName = "Mapa16x9_En16a9_NoSolapaNingunPanel")]
        [TestCase(16f / 10f, 1152f, TestName = "Mapa16x9_En16a10_NoSolapaNingunPanel")]
        [TestCase(4f / 3f, 960f, TestName = "Mapa16x9_En4a3_NoSolapaNingunPanel")]
        public void Mapa16x9_EnRelacionesDeAspectoComunes_QuedaDentroDeLaZonaSegura(float aspecto, float anchoVirtualEsperado)
        {
            var anchoVirtual = AltoVirtual * aspecto;
            Assert.AreEqual(anchoVirtualEsperado, anchoVirtual, 0.05f);

            var margenIzq = CalculadorDeEncuadre.FraccionDeMargen(MargenIzquierdoVirtual, anchoVirtual);
            var margenDer = CalculadorDeEncuadre.FraccionDeMargen(MargenDerechoVirtual, anchoVirtual);
            var margenSup = CalculadorDeEncuadre.FraccionDeMargen(MargenSuperiorVirtual, AltoVirtual);
            var margenInf = CalculadorDeEncuadre.FraccionDeMargen(MargenInferiorVirtual, AltoVirtual);

            var encuadre = CalculadorDeEncuadre.Calcular(
                AnchoMapaOlmue,
                AltoMapaOlmue,
                aspecto,
                margenIzq,
                margenDer,
                margenSup,
                margenInf);

            var bordes = CalculadorDeEncuadre.ProyectarBordes(AnchoMapaOlmue, AltoMapaOlmue, aspecto, encuadre);

            Assert.GreaterOrEqual(bordes.Izquierda, margenIzq - Tolerancia, "Left map edge crossed into the left panel.");
            Assert.LessOrEqual(bordes.Derecha, 1f - margenDer + Tolerancia, "Right map edge crossed into the right panel.");
            Assert.GreaterOrEqual(bordes.Superior, margenSup - Tolerancia, "Top map edge crossed into the top HUD / progress bar.");
            Assert.LessOrEqual(bordes.Inferior, 1f - margenInf + Tolerancia, "Bottom map edge crossed into the build panel.");

            // Also verify projected virtual pixel coordinates stay strictly clear of the actual panel rects.
            var izquierdaPx = bordes.Izquierda * anchoVirtual;
            var derechaPx = bordes.Derecha * anchoVirtual;
            var superiorPx = bordes.Superior * AltoVirtual;
            var inferiorPx = bordes.Inferior * AltoVirtual;

            Assert.GreaterOrEqual(izquierdaPx, MargenIzquierdoVirtual - 0.1f);
            Assert.LessOrEqual(derechaPx, anchoVirtual - MargenDerechoVirtual + 0.1f);
            Assert.GreaterOrEqual(superiorPx, MargenSuperiorVirtual - 0.1f);
            Assert.LessOrEqual(inferiorPx, AltoVirtual - MargenInferiorVirtual + 0.1f);
        }

        [Test]
        public void Mapa16x9_En16a10_EsMasPequenoEnPantallaQueEn16a9ParaEvitarSolapes()
        {
            var aspecto16a9 = 16f / 9f;
            var aspecto16a10 = 16f / 10f;

            var encuadre16a9 = CalcularParaAspecto(aspecto16a9);
            var encuadre16a10 = CalcularParaAspecto(aspecto16a10);

            // Narrower viewport requires a larger orthographic size so the 16-wide map fits between the side columns.
            Assert.Greater(encuadre16a10.TamanoOrtografico, encuadre16a9.TamanoOrtografico);
        }

        [Test]
        public void MargenesAsimetricos_CentranElMapaEnLaZonaSegura()
        {
            const float aspecto = 16f / 9f;
            const float margenIzq = 0.22f;
            const float margenDer = 0.10f;
            const float margenSup = 0.18f;
            const float margenInf = 0.08f;

            var encuadre = CalculadorDeEncuadre.Calcular(
                AnchoMapaOlmue,
                AltoMapaOlmue,
                aspecto,
                margenIzq,
                margenDer,
                margenSup,
                margenInf);

            var bordes = CalculadorDeEncuadre.ProyectarBordes(AnchoMapaOlmue, AltoMapaOlmue, aspecto, encuadre);

            var centroHorizontalMapa = (bordes.Izquierda + bordes.Derecha) * 0.5f;
            var centroHorizontalSeguro = (margenIzq + (1f - margenDer)) * 0.5f;
            var centroVerticalMapa = (bordes.Superior + bordes.Inferior) * 0.5f;
            var centroVerticalSeguro = (margenSup + (1f - margenInf)) * 0.5f;

            Assert.AreEqual(centroHorizontalSeguro, centroHorizontalMapa, Tolerancia);
            Assert.AreEqual(centroVerticalSeguro, centroVerticalMapa, Tolerancia);
            Assert.Greater(encuadre.DesplazamientoVertical, 0f, "Larger top margin should shift camera up so the map sits lower.");
            Assert.Less(encuadre.DesplazamientoHorizontal, 0f, "Larger left margin should shift camera left so the map sits right.");
        }

        [Test]
        public void SinMargenes_TocaExactamenteLosBordesDelViewport()
        {
            var encuadre = CalculadorDeEncuadre.Calcular(16f, 9f, 16f / 9f, 0f, 0f, 0f, 0f);
            var bordes = CalculadorDeEncuadre.ProyectarBordes(16f, 9f, 16f / 9f, encuadre);

            Assert.AreEqual(4.5f, encuadre.TamanoOrtografico, Tolerancia);
            Assert.AreEqual(0f, encuadre.DesplazamientoHorizontal, Tolerancia);
            Assert.AreEqual(0f, encuadre.DesplazamientoVertical, Tolerancia);
            Assert.AreEqual(0f, bordes.Izquierda, Tolerancia);
            Assert.AreEqual(1f, bordes.Derecha, Tolerancia);
            Assert.AreEqual(0f, bordes.Superior, Tolerancia);
            Assert.AreEqual(1f, bordes.Inferior, Tolerancia);
        }

        [Test]
        public void PantallaUltrawide_RestriccionVerticalDominaYMantieneBordesSeguros()
        {
            const float aspectoUltrawide = 21f / 9f;
            var anchoVirtual = AltoVirtual * aspectoUltrawide;
            var margenIzq = CalculadorDeEncuadre.FraccionDeMargen(MargenIzquierdoVirtual, anchoVirtual);
            var margenDer = CalculadorDeEncuadre.FraccionDeMargen(MargenDerechoVirtual, anchoVirtual);
            var margenSup = CalculadorDeEncuadre.FraccionDeMargen(MargenSuperiorVirtual, AltoVirtual);
            var margenInf = CalculadorDeEncuadre.FraccionDeMargen(MargenInferiorVirtual, AltoVirtual);

            var encuadre = CalculadorDeEncuadre.Calcular(
                AnchoMapaOlmue,
                AltoMapaOlmue,
                aspectoUltrawide,
                margenIzq,
                margenDer,
                margenSup,
                margenInf);

            var bordes = CalculadorDeEncuadre.ProyectarBordes(AnchoMapaOlmue, AltoMapaOlmue, aspectoUltrawide, encuadre);

            // Top and bottom touch the safe vertical bounds while left and right sit well inside.
            Assert.AreEqual(margenSup, bordes.Superior, Tolerancia);
            Assert.AreEqual(1f - margenInf, bordes.Inferior, Tolerancia);
            Assert.Greater(bordes.Izquierda, margenIzq);
            Assert.Less(bordes.Derecha, 1f - margenDer);
        }

        [Test]
        public void ParametrosInvalidos_LanzanArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculadorDeEncuadre.Calcular(0f, 9f, 1.6f, 0.1f, 0.1f, 0.1f, 0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculadorDeEncuadre.Calcular(16f, -1f, 1.6f, 0.1f, 0.1f, 0.1f, 0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculadorDeEncuadre.Calcular(16f, 9f, 0f, 0.1f, 0.1f, 0.1f, 0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculadorDeEncuadre.Calcular(16f, 9f, float.NaN, 0.1f, 0.1f, 0.1f, 0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculadorDeEncuadre.Calcular(16f, 9f, 1.6f, -0.05f, 0.1f, 0.1f, 0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculadorDeEncuadre.Calcular(16f, 9f, 1.6f, 0.5f, 0.5f, 0.1f, 0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculadorDeEncuadre.Calcular(16f, 9f, 1.6f, 0.1f, 0.1f, 0.6f, 0.45f));
        }

        [Test]
        public void FraccionDeMargen_ClampeaAlMaximoEnVentanasMuyEstrechas()
        {
            var fraccion = CalculadorDeEncuadre.FraccionDeMargen(204f, 360f);

            Assert.AreEqual(0.45f, fraccion, Tolerancia);
        }

        private static ResultadoEncuadre CalcularParaAspecto(float aspecto)
        {
            var anchoVirtual = AltoVirtual * aspecto;
            return CalculadorDeEncuadre.Calcular(
                AnchoMapaOlmue,
                AltoMapaOlmue,
                aspecto,
                CalculadorDeEncuadre.FraccionDeMargen(MargenIzquierdoVirtual, anchoVirtual),
                CalculadorDeEncuadre.FraccionDeMargen(MargenDerechoVirtual, anchoVirtual),
                CalculadorDeEncuadre.FraccionDeMargen(MargenSuperiorVirtual, AltoVirtual),
                CalculadorDeEncuadre.FraccionDeMargen(MargenInferiorVirtual, AltoVirtual));
        }
    }
}
