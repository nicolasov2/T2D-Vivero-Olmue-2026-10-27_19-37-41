using System;
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1686, 1690 and 1691. Draws a seedling on every cell of each row and tints the seedling and
    /// its cell from healthy to dry brown as its hydration drops. At 0 it is drawn grey and wilted.
    /// </summary>
    [RequireComponent(typeof(Partida))]
    public sealed class VistaPasillos : MonoBehaviour, IParteDePartida
    {
        private const float EscalaPlantin = 0.9f;

        [SerializeField] private Color colorSeco = new Color(0.78f, 0.62f, 0.36f);
        [SerializeField] private Color colorPlantinSeco = new Color(0.55f, 0.4f, 0.22f);

        private readonly List<(Hidratacion hidratacion, Action alCambiar)> _suscripciones = new List<(Hidratacion, Action)>();
        private Partida _partida;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            foreach (var pasillo in partida.Nivel.Pasillos.Pasillos)
            {
                foreach (var plantin in pasillo.Plantines)
                {
                    var dibujo = CrearDibujo(plantin);
                    Action alCambiar = () => Actualizar(plantin, dibujo);
                    plantin.Hidratacion.Cambio += alCambiar;
                    _suscripciones.Add((plantin.Hidratacion, alCambiar));
                }
            }
        }

        private SpriteRenderer CrearDibujo(Plantin plantin)
        {
            // Built from the grid directly: VistaMapa may start after this component.
            var alto = _partida.Nivel.Cuadricula.Alto;
            var sprite = SpritesProcedurales.Plantin(plantin.Especie);
            var dibujo = FabricaDeSprites.Crear(_partida, $"Plantín {plantin.Posicion}", sprite, OrdenDeDibujo.Plantin);
            dibujo.transform.position = _partida.Grid.GetCellCenterWorld(Coordenadas.ACelda(plantin.Posicion, alto));
            dibujo.transform.localScale = new Vector3(EscalaPlantin, EscalaPlantin, 1f);
            dibujo.gameObject.SetActive(true);
            return dibujo;
        }

        private void Actualizar(Plantin plantin, SpriteRenderer dibujo)
        {
            var fraccion = plantin.Hidratacion.Fraccion;
            var celda = GetComponent<VistaMapa>().ACelda(plantin.Posicion);
            _partida.Tilemap.SetTileFlags(celda, TileFlags.None);
            _partida.Tilemap.SetColor(celda, Color.Lerp(colorSeco, ColorDeEspecie(plantin.Especie), fraccion));

            // The wilted sprite is already grey: tinting the green one would only make it darker.
            dibujo.sprite = plantin.EstaMarchito ? SpritesProcedurales.PlantinMarchito() : SpritesProcedurales.Plantin(plantin.Especie);
            dibujo.color = plantin.EstaMarchito ? Color.white : Color.Lerp(colorPlantinSeco, Color.white, fraccion);
        }

        // Tilemap.SetColor replaces the tile tint instead of multiplying it, so the healthy end of
        // the gradient is the species tile color, not white.
        private Color ColorDeEspecie(Especie especie) =>
            _partida.Paleta.TileDe(TipoCasilla.Plantines, especie) is Tile tile ? tile.color : Color.white;

        private void OnDestroy()
        {
            foreach (var (hidratacion, alCambiar) in _suscripciones)
            {
                hidratacion.Cambio -= alCambiar;
            }
        }
    }
}
