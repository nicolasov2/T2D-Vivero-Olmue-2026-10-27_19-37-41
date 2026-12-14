#nullable enable
using System;
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 6. Keeps the planter-bed art readable as seedlings dry out (1690). <see cref="VistaPasillos"/>
    /// tints each seedling cell with a flat species color; over the soil illustration that turns muddy, so
    /// this replaces it with a light warm cast and fades in a pale dust crust over the soil instead.
    /// </summary>
    internal sealed class SustratoDePasillos
    {
        // Soil area inside the wooden frame of Pasillo_Sustrato, in cells.
        private const float LadoCostra = 0.8f;
        private const float OpacidadCostra = 0.4f;

        private static readonly Color ColorCostra = new Color(0.86f, 0.74f, 0.55f, 1f);
        private static readonly Color TinteSeco = new Color(1f, 0.9f, 0.76f, 1f);

        private readonly List<(Hidratacion hidratacion, Action alCambiar)> _suscripciones =
            new List<(Hidratacion, Action)>();

        /// <summary>Creates one crust per seedling and follows its hydration.</summary>
        public SustratoDePasillos(Partida partida, VistaMapa mapa)
        {
            var tilemap = partida.Tilemap;
            foreach (var pasillo in partida.Nivel.Pasillos.Pasillos)
            {
                foreach (var plantin in pasillo.Plantines)
                {
                    var celda = mapa.ACelda(plantin.Posicion);
                    var costra = FabricaDeSprites.Crear(partida, $"Costra {plantin.Posicion}", partida.SpriteCuadrado, OrdenDeDibujo.CostraSustrato);
                    costra.transform.position = mapa.CentroDe(plantin.Posicion);
                    costra.transform.localScale = new Vector3(LadoCostra, LadoCostra, 1f);
                    var hidratacion = plantin.Hidratacion;

                    // Subscribed after VistaPasillos (it starts earlier), so this tint is the one that stays.
                    Action alCambiar = () => Actualizar(tilemap, celda, hidratacion, costra);
                    hidratacion.Cambio += alCambiar;
                    _suscripciones.Add((hidratacion, alCambiar));
                    Actualizar(tilemap, celda, hidratacion, costra);
                }
            }
        }

        /// <summary>Stops following the seedlings.</summary>
        public void Liberar()
        {
            foreach (var (hidratacion, alCambiar) in _suscripciones)
            {
                hidratacion.Cambio -= alCambiar;
            }

            _suscripciones.Clear();
        }

        private static void Actualizar(Tilemap tilemap, Vector3Int celda, Hidratacion hidratacion, SpriteRenderer costra)
        {
            if (tilemap == null || costra == null)
            {
                return;
            }

            var seco = 1f - hidratacion.Fraccion;
            tilemap.SetTileFlags(celda, TileFlags.None);
            tilemap.SetColor(celda, Color.Lerp(Color.white, TinteSeco, seco));
            costra.color = new Color(ColorCostra.r, ColorCostra.g, ColorCostra.b, OpacidadCostra * seco);
            costra.gameObject.SetActive(seco > 0.01f);
        }
    }
}
