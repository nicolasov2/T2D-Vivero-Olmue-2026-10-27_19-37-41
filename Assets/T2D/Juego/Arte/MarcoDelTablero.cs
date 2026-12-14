#nullable enable
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 6. Wooden garden border around the map: a dark outer beam, a lighter lath hugging the cells and
    /// a post on each corner. Built once from plain squares, outside the cells so gameplay stays untouched.
    /// </summary>
    internal static class MarcoDelTablero
    {
        private const float GrosorViga = 0.2f;
        private const float GrosorListon = 0.06f;
        private const float LadoPoste = 0.3f;

        private static readonly Color MaderaOscura = new Color(0.33f, 0.22f, 0.13f, 1f);
        private static readonly Color MaderaClara = new Color(0.6f, 0.43f, 0.26f, 1f);
        private static readonly Color MaderaPoste = new Color(0.26f, 0.17f, 0.1f, 1f);

        /// <summary>Frames <paramref name="mapa"/> (world rectangle of the cells).</summary>
        public static void Crear(Partida partida, Rect mapa)
        {
            Rodear(partida, mapa, GrosorViga, MaderaOscura, OrdenDeDibujo.MarcoTablero, "Viga del vivero");
            Rodear(partida, mapa, GrosorListon, MaderaClara, OrdenDeDibujo.MarcoTablero + 1, "Listón del vivero");
            var mitad = GrosorViga / 2f;
            var esquinas = new[]
            {
                new Vector2(mapa.xMin - mitad, mapa.yMin - mitad),
                new Vector2(mapa.xMax + mitad, mapa.yMin - mitad),
                new Vector2(mapa.xMin - mitad, mapa.yMax + mitad),
                new Vector2(mapa.xMax + mitad, mapa.yMax + mitad),
            };
            foreach (var esquina in esquinas)
            {
                var poste = new Rect(esquina.x - (LadoPoste / 2f), esquina.y - (LadoPoste / 2f), LadoPoste, LadoPoste);
                Pieza(partida, "Poste del vivero", poste, MaderaPoste, OrdenDeDibujo.MarcoTablero + 2);
            }
        }

        private static void Rodear(Partida partida, Rect mapa, float grosor, Color color, int orden, string nombre)
        {
            var ancho = mapa.width + (2f * grosor);
            Pieza(partida, nombre, new Rect(mapa.xMin - grosor, mapa.yMax, ancho, grosor), color, orden);
            Pieza(partida, nombre, new Rect(mapa.xMin - grosor, mapa.yMin - grosor, ancho, grosor), color, orden);
            Pieza(partida, nombre, new Rect(mapa.xMin - grosor, mapa.yMin, grosor, mapa.height), color, orden);
            Pieza(partida, nombre, new Rect(mapa.xMax, mapa.yMin, grosor, mapa.height), color, orden);
        }

        // The square sprite is one world unit wide, so its scale is the piece size.
        private static void Pieza(Partida partida, string nombre, Rect rect, Color color, int orden)
        {
            var pieza = FabricaDeSprites.Crear(partida, nombre, partida.SpriteCuadrado, orden);
            pieza.transform.position = new Vector3(rect.center.x, rect.center.y, 0f);
            pieza.transform.localScale = new Vector3(rect.width, rect.height, 1f);
            pieza.color = color;
            pieza.gameObject.SetActive(true);
        }
    }
}
