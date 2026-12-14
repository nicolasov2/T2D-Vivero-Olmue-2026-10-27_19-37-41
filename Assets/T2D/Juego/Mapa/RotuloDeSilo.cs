using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1750. A chip over the silo with the water it has left, red with "Agotado" once it is empty.
    /// </summary>
    [RequireComponent(typeof(Partida), typeof(VistaMapa))]
    public sealed class RotuloDeSilo : MonoBehaviour, IParteDePartida
    {
        private const float AnchoChip = 64f;
        private const float AnchoChipAgotado = 120f;
        private const float AltoChip = 22f;
        private const float SeparacionChip = 2f;

        private static readonly Color ColorAgotado = new Color(0.85f, 0.3f, 0.2f);

        private Partida _partida;
        private VistaMapa _mapa;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _mapa = GetComponent<VistaMapa>();
        }

        /// <summary>Text of the chip for the given silo.</summary>
        public static string TextoDe(Silo silo) => silo.EstaAgotado ? "Agotado · 0" : silo.Agua.ToString();

        private void OnGUI()
        {
            if (_partida == null)
            {
                return;
            }

            EstiloInterfaz.AplicarEscala();
            var silo = _partida.Nivel.Silo;
            var ancho = silo.EstaAgotado ? AnchoChipAgotado : AnchoChip;
            var ancla = AnclaSobre(silo.Posicion);
            var rect = new Rect(ancla.x - (ancho / 2f), ancla.y - AltoChip - SeparacionChip, ancho, AltoChip);
            var fondoAnterior = GUI.backgroundColor;
            GUI.backgroundColor = silo.EstaAgotado ? ColorAgotado : fondoAnterior;
            GUI.Box(rect, TextoDe(silo), EstiloInterfaz.Chip);
            GUI.backgroundColor = fondoAnterior;
        }

        // Middle of the silo cell's top edge, in virtual GUI units.
        private Vector2 AnclaSobre(Posicion posicion)
        {
            var centro = _mapa.CentroDe(posicion);
            var borde = centro.y + (_partida.Grid.cellSize.y / 2f);
            return EstiloInterfaz.MundoAVirtual(_partida.Camara, new Vector3(centro.x, borde, centro.z));
        }
    }
}
