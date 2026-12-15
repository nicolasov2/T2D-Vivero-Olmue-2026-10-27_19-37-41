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
        private readonly List<(Plantin plantin, Action<Plantin> alCambiar)> _suscripcionesEspecie = new List<(Plantin, Action<Plantin>)>();
        private readonly Dictionary<Plantin, SpriteRenderer> _dibujos = new Dictionary<Plantin, SpriteRenderer>();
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
                    _dibujos.Add(plantin, dibujo);
                    Action alCambiar = () => Actualizar(plantin);
                    plantin.Hidratacion.Cambio += alCambiar;
                    _suscripciones.Add((plantin.Hidratacion, alCambiar));
                    Action<Plantin> alCambiarEspecie = _ => Actualizar(plantin);
                    plantin.EspecieCambiada += alCambiarEspecie;
                    _suscripcionesEspecie.Add((plantin, alCambiarEspecie));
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

        private void Actualizar(Plantin plantin)
        {
            var fraccion = plantin.Hidratacion.Fraccion;
            var celda = GetComponent<VistaMapa>().ACelda(plantin.Posicion);
            _partida.Tilemap.SetTileFlags(celda, TileFlags.None);
            _partida.Tilemap.SetColor(celda, Color.Lerp(colorSeco, ColorDeEspecie(plantin.Especie), fraccion));

            RestaurarColorNatural(plantin);
        }

        /// <summary>UT 1752. Applies the camera heatmap colour to a seedling sprite.</summary>
        public void AplicarColorEstres(Plantin plantin, Color color)
        {
            var dibujo = _dibujos[plantin];
            // Keep the wilted shape while allowing the stress map to tint it red.
            dibujo.sprite = plantin.EstaMarchito ? SpritesProcedurales.PlantinMarchito() : SpritesProcedurales.Plantin(plantin.Especie);
            dibujo.color = color;
        }

        /// <summary>Restores the hydration tint when a seedling is outside every camera's coverage.</summary>
        public void RestaurarColorNatural(Plantin plantin)
        {
            var dibujo = _dibujos[plantin];
            var fraccion = plantin.Hidratacion.Fraccion;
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

            foreach (var (plantin, alCambiar) in _suscripcionesEspecie)
            {
                plantin.EspecieCambiada -= alCambiar;
            }
        }
    }
}
