#nullable enable
using NUnit.Framework;
using T2D.Dominio;
using T2D.Juego;
using UnityEditor;
using UnityEngine;

namespace T2D.Tests
{
    /// <summary>Fase 6 · Illustrated nursery art: import contract of every sprite and the optional lookups.</summary>
    public class ArteDelViveroTests
    {
        private const string Carpeta = "Assets/T2D/Arte/Resources/T2DArte";
        private const float PixelesPorUnidad = 128f;

        [Test]
        public void CadaSpriteDelArte_SeCargaDesdeResources_ConUnaCasillaDeTamano()
        {
            foreach (var nombre in BibliotecaDeArte.Todos)
            {
                var sprite = BibliotecaDeArte.ObtenerSprite(nombre);

                Assert.That(sprite, Is.Not.Null, nombre);
                Assert.That(sprite!.pixelsPerUnit, Is.EqualTo(PixelesPorUnidad), nombre);
                Assert.That(sprite.rect.width, Is.EqualTo(PixelesPorUnidad), nombre);
                Assert.That(sprite.rect.height, Is.EqualTo(PixelesPorUnidad), nombre);
            }
        }

        [Test]
        public void CadaPng_SeImportaComoSpriteUnicoBilinealSinMipmaps()
        {
            foreach (var nombre in BibliotecaDeArte.Todos)
            {
                var importador = AssetImporter.GetAtPath($"{Carpeta}/{nombre}.png") as TextureImporter;

                Assert.That(importador, Is.Not.Null, nombre);
                Assert.That(importador!.textureType, Is.EqualTo(TextureImporterType.Sprite), nombre);
                Assert.That(importador.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), nombre);
                Assert.That(importador.spritePixelsPerUnit, Is.EqualTo(PixelesPorUnidad), nombre);
                Assert.That(importador.filterMode, Is.EqualTo(FilterMode.Bilinear), nombre);
                Assert.That(importador.mipmapEnabled, Is.False, nombre);
                Assert.That(importador.alphaIsTransparency, Is.True, nombre);
            }
        }

        [Test]
        public void UnNombreSinArte_DevuelveNull_ParaConservarElDibujoDeRespaldo()
        {
            Assert.That(BibliotecaDeArte.ObtenerSprite("Arte_que_no_existe"), Is.Null);
            Assert.That(BibliotecaDeArte.Existe("Arte_que_no_existe"), Is.False);
        }

        [Test]
        public void CadaEfecto_TieneSuEstiloEIlustracion()
        {
            Assert.That(BibliotecaDeArte.EstiloDe(new EfectoOlaDeCalor()), Is.EqualTo(EstiloDeEvento.OlaDeCalor));
            Assert.That(BibliotecaDeArte.EstiloDe(new EfectoViento(1, 1)), Is.EqualTo(EstiloDeEvento.Viento));
            Assert.That(BibliotecaDeArte.EstiloDe(new EfectoDeshidratacion(1, 10)), Is.EqualTo(EstiloDeEvento.Deshidratacion));
            Assert.That(BibliotecaDeArte.SpriteDeEvento(EstiloDeEvento.OlaDeCalor), Is.Not.Null);
            Assert.That(BibliotecaDeArte.SpriteDeEvento(EstiloDeEvento.Viento), Is.Not.Null);
            Assert.That(BibliotecaDeArte.SpriteDeEvento(EstiloDeEvento.Deshidratacion), Is.Not.Null);
            Assert.That(BibliotecaDeArte.SpriteDeEvento(EstiloDeEvento.Generico), Is.Null);
        }

        [Test]
        public void UnaDefinicionSinSpriteAsignado_UsaElArteDeSuTipo()
        {
            var viento = ScriptableObject.CreateInstance<VientoDefinicion>();
            var deshidratacion = ScriptableObject.CreateInstance<DeshidratacionDefinicion>();
            var camara = ScriptableObject.CreateInstance<EstacionDefinicionSO>();
            try
            {
                Assert.That(viento.SpriteVisual, Is.SameAs(BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.EventoViento)));
                Assert.That(deshidratacion.SpriteVisual, Is.SameAs(BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.EventoDeshidratacion)));
                Assert.That(camara.SpriteBase, Is.SameAs(BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.CamaraBase)));
                Assert.That(camara.SpriteCabeza, Is.SameAs(BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.CamaraCabeza)));
            }
            finally
            {
                Object.DestroyImmediate(viento);
                Object.DestroyImmediate(deshidratacion);
                Object.DestroyImmediate(camara);
            }
        }

        [Test]
        public void LosPlantinesYSimbolosProcedurales_PreferenElArteIlustrado()
        {
            Assert.That(SpritesProcedurales.Plantin(Especie.Palto), Is.SameAs(BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.PlantinPalto)));
            Assert.That(SpritesProcedurales.Plantin(Especie.Citrico), Is.SameAs(BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.PlantinCitrico)));
            Assert.That(SpritesProcedurales.PlantinMarchito(), Is.SameAs(BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.PlantinMarchito)));
            Assert.That(SpritesProcedurales.Flecha(), Is.SameAs(BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.FlechaRuta)));
            Assert.That(SpritesProcedurales.Gota(), Is.SameAs(BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.GotaRiego)));
        }
    }
}
