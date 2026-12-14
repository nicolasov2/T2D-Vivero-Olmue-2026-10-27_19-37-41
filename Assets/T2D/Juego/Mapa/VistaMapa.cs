using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Paints the tilemap from the level, marks the entrance and direction of each route (1680) and
    /// converts between screen, world and cells.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VistaMapa : MonoBehaviour, IParteDePartida
    {
        private const float EscalaFlecha = 0.55f;

        private static readonly Color ColorFlecha = new Color(0.33f, 0.22f, 0.11f, 0.55f);
        // Fase 6. The illustrated chevron already carries its cream and gold colors.
        private static readonly Color ColorFlechaIlustrada = new Color(1f, 1f, 1f, 0.9f);
        private static readonly Color ColorEntrada = new Color(0.75f, 0.2f, 0.1f);

        private Partida _partida;

        private int Alto => _partida.Nivel.Cuadricula.Alto;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            Pintar();
            MarcarRutas();
        }

        /// <summary>Tilemap cell of a domain cell.</summary>
        public Vector3Int ACelda(Posicion posicion) => Coordenadas.ACelda(posicion, Alto);

        /// <summary>World center of a cell.</summary>
        public Vector3 CentroDe(Posicion posicion) => _partida.Grid.GetCellCenterWorld(ACelda(posicion));

        /// <summary>World point of a position between cells, in cell units (used to move events smoothly).</summary>
        public Vector3 CentroDe(float x, float y)
        {
            var local = new Vector3(x + 0.5f, Alto - 1 - y + 0.5f, 0f);
            return _partida.Grid.LocalToWorld(Vector3.Scale(local, _partida.Grid.cellSize));
        }

        /// <summary>Cell under a screen point; false when the point is outside the map.</summary>
        public bool IntentarObtenerPosicion(Vector2 posicionEnPantalla, out Posicion posicion)
        {
            var camara = _partida.Camara;
            var mundo = camara.ScreenToWorldPoint(new Vector3(posicionEnPantalla.x, posicionEnPantalla.y, -camara.transform.position.z));
            posicion = Coordenadas.APosicion(_partida.Grid.WorldToCell(mundo), Alto);
            return _partida.Nivel.Cuadricula.Contiene(posicion);
        }

        private void MarcarRutas()
        {
            foreach (var ruta in _partida.Nivel.Rutas)
            {
                var entrada = FabricaDeSprites.Crear(_partida, "Entrada de la ruta", _partida.SpriteMarco, OrdenDeDibujo.Entrada);
                entrada.transform.position = CentroDe(ruta.Entrada);
                entrada.color = ColorEntrada;
                entrada.gameObject.SetActive(true);
                for (var i = 0; i < ruta.Puntos.Count - 1; i++)
                {
                    CrearFlecha(ruta.Puntos[i], ruta.Puntos[i + 1]);
                }
            }
        }

        private void CrearFlecha(Posicion desde, Posicion hacia)
        {
            var origen = CentroDe(desde);
            var direccion = CentroDe(hacia) - origen;
            var flecha = FabricaDeSprites.Crear(_partida, "Flecha de la ruta", SpritesProcedurales.Flecha(), OrdenDeDibujo.Flecha);
            flecha.transform.position = origen;
            flecha.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg);
            flecha.transform.localScale = new Vector3(EscalaFlecha, EscalaFlecha, 1f);
            flecha.color = BibliotecaDeArte.Existe(BibliotecaDeArte.FlechaRuta) ? ColorFlechaIlustrada : ColorFlecha;
            flecha.gameObject.SetActive(true);
        }

        private void Pintar()
        {
            var nivel = _partida.Nivel;
            _partida.Tilemap.ClearAllTiles();
            foreach (var casilla in nivel.Cuadricula.Casillas())
            {
                var pasillo = nivel.Pasillos.PasilloEn(casilla.Posicion);
                var especie = pasillo == null ? Especie.Palto : pasillo.Especie;
                _partida.Tilemap.SetTile(ACelda(casilla.Posicion), _partida.Paleta.TileDe(casilla.Tipo, especie));
            }
        }
    }
}
