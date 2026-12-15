#nullable enable
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 6. Dresses the board at runtime with the illustrated nursery art: swaps the painted tiles for
    /// T2DArte sprites (the palette, tile and scene assets stay untouched), frames the map with a wooden
    /// border, lets warm sunlight motes drift over it and pulses the silo when its water runs low.
    /// Runs after <see cref="VistaMapa"/> because <see cref="Partida"/> adds it after the scene parts.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida), typeof(VistaMapa))]
    public sealed class DecoradorVisualDelVivero : MonoBehaviour, IParteDePartida
    {
        private static readonly (TipoCasilla tipo, string arte)[] ArteDeCasillas =
        {
            (TipoCasilla.SueloEdificable, BibliotecaDeArte.SueloEdificable),
            (TipoCasilla.Ruta, BibliotecaDeArte.RutaTierra),
            (TipoCasilla.Plantines, BibliotecaDeArte.PasilloSustrato),
            (TipoCasilla.Bloqueada, BibliotecaDeArte.CasillaBloqueada),
            (TipoCasilla.Silo, BibliotecaDeArte.SiloAgua),
        };

        private readonly Dictionary<TipoCasilla, Tile> _tiles = new Dictionary<TipoCasilla, Tile>();
        private SustratoDePasillos? _sustrato;
        private MotasDeAmbiente? _motas;
        private IndicadorDeSilo? _indicadorSilo;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            var mapa = GetComponent<VistaMapa>();
            CambiarTiles(partida, mapa);
            if (_tiles.ContainsKey(TipoCasilla.Plantines))
            {
                _sustrato = new SustratoDePasillos(partida, mapa);
            }

            var limites = LimitesDelTablero(partida);
            MarcoDelTablero.Crear(partida, limites);
            _motas = new MotasDeAmbiente(partida, limites);
            _indicadorSilo = new IndicadorDeSilo(partida, mapa.CentroDe(partida.Nivel.Silo.Posicion));
        }

        private void Update()
        {
            // Time.deltaTime is 0 while paused, so every effect freezes with the match.
            var dt = Time.deltaTime;
            _motas?.Actualizar(dt);
            _indicadorSilo?.Actualizar(dt);
        }

        private void CambiarTiles(Partida partida, VistaMapa mapa)
        {
            foreach (var (tipo, arte) in ArteDeCasillas)
            {
                var sprite = BibliotecaDeArte.ObtenerSprite(arte);
                if (sprite == null)
                {
                    continue;
                }

                var tile = ScriptableObject.CreateInstance<Tile>();
                tile.name = $"Tile_{arte}";
                tile.sprite = sprite;
                tile.color = Color.white;
                tile.colliderType = Tile.ColliderType.None;
                _tiles[tipo] = tile;
            }

            if (_tiles.Count == 0)
            {
                return;
            }

            foreach (var casilla in partida.Nivel.Cuadricula.Casillas())
            {
                if (_tiles.TryGetValue(casilla.Tipo, out var tile))
                {
                    partida.Tilemap.SetTile(mapa.ACelda(casilla.Posicion), tile);
                }
            }
        }

        // World rectangle covered by the level cells.
        private static Rect LimitesDelTablero(Partida partida)
        {
            var cuadricula = partida.Nivel.Cuadricula;
            var celda = partida.Grid.cellSize;
            var a = partida.Grid.LocalToWorld(Vector3.zero);
            var b = partida.Grid.LocalToWorld(new Vector3(cuadricula.Ancho * celda.x, cuadricula.Alto * celda.y, 0f));
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        private void OnDestroy()
        {
            _sustrato?.Liberar();
            foreach (var tile in _tiles.Values)
            {
                if (tile != null)
                {
                    Destroy(tile);
                }
            }

            _tiles.Clear();
        }
    }
}
