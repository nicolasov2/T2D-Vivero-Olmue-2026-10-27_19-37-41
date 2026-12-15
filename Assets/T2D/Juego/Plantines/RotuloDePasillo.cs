using System;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1686 (species and seedlings), 1690 (hydration) and 1691 (wilted seedlings). A chip with the hydration of every row,
    /// red with "Seco" once the row is dry, and the full label of the touched row.
    /// UT 1708. The chip blinks in red while the row has a hydration alert.
    /// </summary>
    [RequireComponent(typeof(ControladorDeToques))]
    public sealed class RotuloDePasillo : MonoBehaviour, IParteDePartida
    {
        private const float Ancho = 290f;
        private const float Alto = 62f;
        private const float Separacion = 12f;

        // Bottom of the top bar plus a gap: a label that would go over it is drawn below its row.
        private const float LimiteSuperior = 56f;
        private const float AltoChip = 22f;
        private const float AnchoChip = 56f;
        private const float AnchoChipSeco = 112f;
        private const float SeparacionChip = 2f;

        private static readonly Color ColorSeco = new Color(0.85f, 0.3f, 0.2f);

        private static readonly Color ColorAlerta = new Color(0.95f, 0.15f, 0.15f);

        private Partida _partida;
        private ControladorDeToques _toques;
        private ZonasDeInterfaz _zonas;
        private AlertasSonoras _alertas;
        private bool _tieneAlertas;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _toques = GetComponent<ControladorDeToques>();
            _zonas = GetComponent<ZonasDeInterfaz>();
            _tieneAlertas = TryGetComponent(out _alertas);
        }

        /// <summary>Plural name shown in the label.</summary>
        public static string NombreDe(Especie especie) => especie switch
        {
            Especie.Palto => "Paltos",
            Especie.Citrico => "Cítricos",
            _ => throw new ArgumentOutOfRangeException(nameof(especie), especie, "Especie sin nombre."),
        };

        private void OnGUI()
        {
            if (_partida == null)
            {
                return;
            }

            EstiloInterfaz.AplicarEscala();
            var mapa = GetComponent<VistaMapa>();
            foreach (var cadaPasillo in _partida.Nivel.Pasillos.Pasillos)
            {
                DibujarChip(cadaPasillo, mapa);
            }

            var pasillo = _toques.PasilloSeleccionado;
            if (pasillo == null)
            {
                return;
            }

            var rect = RectDelRotulo(pasillo, mapa);
            _zonas.Registrar(rect);
            GUI.Box(rect, GUIContent.none, EstiloInterfaz.Caja);
            GUI.Label(new Rect(rect.x + 10f, rect.y + 6f, Ancho - 20f, 24f), $"{NombreDelPasillo(pasillo)} · {pasillo.CantidadDePlantines} plantines", EstiloInterfaz.Titulo);
            GUI.Label(new Rect(rect.x + 10f, rect.y + 32f, Ancho - 20f, 24f), $"Hidratación {pasillo.Hidratacion.Actual} % · {TextoDeMarchitos(pasillo.CantidadDeMarchitos)}", EstiloInterfaz.Texto);
        }

        private static string TextoDeMarchitos(int cantidad) => cantidad == 1 ? "1 marchito" : $"{cantidad} marchitos";

        private static string NombreDelPasillo(PasilloDePlantines pasillo)
        {
            var especie = pasillo.Plantines[0].Especie;
            foreach (var plantin in pasillo.Plantines)
            {
                if (plantin.Especie != especie)
                {
                    return "Cultivos mixtos";
                }
            }

            return NombreDe(especie);
        }

        // Above the row and inside the map sides, so it does not cover the side panels.
        private Rect RectDelRotulo(PasilloDePlantines pasillo, VistaMapa mapa)
        {
            var primera = EstiloInterfaz.MundoAVirtual(_partida.Camara, mapa.CentroDe(pasillo.Casillas[0]));
            var ultima = EstiloInterfaz.MundoAVirtual(_partida.Camara, mapa.CentroDe(pasillo.Casillas[pasillo.Casillas.Count - 1]));
            var izquierda = EstiloInterfaz.MundoAVirtual(_partida.Camara, mapa.CentroDe(new Posicion(0, 0))).x;
            var derecha = EstiloInterfaz.MundoAVirtual(_partida.Camara, mapa.CentroDe(new Posicion(_partida.Nivel.Cuadricula.Ancho - 1, 0))).x;
            var x = Mathf.Clamp(primera.x - (Ancho / 2f), izquierda, derecha - Ancho);
            var arriba = primera.y - Alto - Separacion;
            return new Rect(x, arriba < LimiteSuperior ? ultima.y + Separacion : arriba, Ancho, Alto);
        }

        private void DibujarChip(PasilloDePlantines pasillo, VistaMapa mapa)
        {
            var hidratacion = pasillo.Hidratacion;
            var ancho = hidratacion.EstaSeca ? AnchoChipSeco : AnchoChip;
            var ancla = AnclaSobre(pasillo, mapa);
            var rect = new Rect(ancla.x - (ancho / 2f), ancla.y - AltoChip - SeparacionChip, ancho, AltoChip);
            var texto = hidratacion.EstaSeca ? $"Seco · {hidratacion.Actual} %" : $"{hidratacion.Actual} %";
            var fondoAnterior = GUI.backgroundColor;
            GUI.backgroundColor = ColorDelChip(pasillo, fondoAnterior);
            GUI.Box(rect, texto, EstiloInterfaz.Chip);
            GUI.backgroundColor = fondoAnterior;
        }

        private Color ColorDelChip(PasilloDePlantines pasillo, Color normal)
        {
            if (_tieneAlertas && _alertas.EstaParpadeando(pasillo) && AlertasSonoras.FaseVisible())
            {
                return ColorAlerta;
            }

            return pasillo.Hidratacion.EstaSeca ? ColorSeco : normal;
        }

        // Middle of the row's top edge, in virtual GUI units.
        private Vector2 AnclaSobre(PasilloDePlantines pasillo, VistaMapa mapa)
        {
            var primera = mapa.CentroDe(pasillo.Casillas[0]);
            var ultima = mapa.CentroDe(pasillo.Casillas[pasillo.Casillas.Count - 1]);
            var borde = Mathf.Max(primera.y, ultima.y) + (_partida.Grid.cellSize.y / 2f);
            return EstiloInterfaz.MundoAVirtual(_partida.Camara, new Vector3((primera.x + ultima.x) / 2f, borde, primera.z));
        }
    }
}
