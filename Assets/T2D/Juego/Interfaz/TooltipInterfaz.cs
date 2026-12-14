using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Non-blocking botanical hover tooltip rendered above HUD panels and below Pause/End modals.
    /// Panels call <see cref="Mostrar"/> during OnGUI; when hovered during Repaint, this component
    /// renders a clamped dark-botanical tooltip card near the cursor.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida))]
    public sealed class TooltipInterfaz : MonoBehaviour, IParteDePartida
    {
        // Lower GUI.depth renders on top: HUD is 0, Tooltip is -10, Pause/End modals are -20.
        private const int ProfundidadTooltip = -10;
        private const float AnchoMaximo = 264f;
        private const float AnchoMinimo = 160f;
        private const float RellenoX = 12f;
        private const float RellenoY = 9f;
        private const float AltoAcento = 3f;
        private const float SeparacionTitulo = 4f;
        private const float DesfaseCursorX = 16f;
        private const float DesfaseCursorY = 18f;
        private const float MargenPantalla = 10f;

        private static string _tituloPendiente = string.Empty;
        private static string _descripcionPendiente = string.Empty;
        private static Vector2 _posicionCursorVirtual;
        private static int _cuadroPendiente = -1;

        private Partida _partida;
        private ControladorDeFlujo _flujo;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            TryGetComponent(out _flujo);
            Limpiar();
        }

        private void OnDestroy() => Limpiar();

        /// <summary>
        /// Registers a tooltip when the cursor (in virtual 720p coordinates) hovers over
        /// <paramref name="zonaVirtual"/> during <see cref="EventType.Repaint"/>.
        /// </summary>
        public static void Mostrar(Rect zonaVirtual, string titulo, string descripcion)
        {
            if (Event.current == null || Event.current.type != EventType.Repaint)
            {
                return;
            }

            if (string.IsNullOrEmpty(titulo) && string.IsNullOrEmpty(descripcion))
            {
                return;
            }

            var cursor = Event.current.mousePosition;
            if (!zonaVirtual.Contains(cursor))
            {
                return;
            }

            _tituloPendiente = titulo ?? string.Empty;
            _descripcionPendiente = descripcion ?? string.Empty;
            _posicionCursorVirtual = cursor;
            _cuadroPendiente = Time.frameCount;
        }

        private void OnGUI()
        {
            // Set depth unconditionally so Unity consistently schedules TooltipInterfaz after depth-0 HUD panels.
            GUI.depth = ProfundidadTooltip;

            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            if (DebeOcultarse() || _cuadroPendiente != Time.frameCount)
            {
                return;
            }

            EstiloInterfaz.AplicarEscala();
            DibujarTarjeta(_tituloPendiente, _descripcionPendiente, _posicionCursorVirtual);
        }

        private bool DebeOcultarse() =>
            _partida == null
            || _partida.Nivel == null
            || _partida.Nivel.Estado.Fase != FasePartida.EnCurso
            || (_flujo != null && _flujo.EstaEnMenuDePausa);

        private static void DibujarTarjeta(string titulo, string descripcion, Vector2 cursor)
        {
            var estiloTitulo = EstiloInterfaz.TooltipTitulo;
            var estiloCuerpo = EstiloInterfaz.TooltipCuerpo;

            var contenidoTitulo = new GUIContent(titulo);
            var contenidoCuerpo = new GUIContent(descripcion);
            var anchoTextoMaximo = AnchoMaximo - (2f * RellenoX);

            var anchoDeseadoTitulo = string.IsNullOrEmpty(titulo) ? 0f : estiloTitulo.CalcSize(contenidoTitulo).x;
            var anchoDeseadoCuerpo = string.IsNullOrEmpty(descripcion) ? 0f : estiloCuerpo.CalcSize(contenidoCuerpo).x;
            var anchoTexto = Mathf.Clamp(Mathf.Max(anchoDeseadoTitulo, anchoDeseadoCuerpo), AnchoMinimo - (2f * RellenoX), anchoTextoMaximo);

            var altoTitulo = string.IsNullOrEmpty(titulo) ? 0f : estiloTitulo.CalcHeight(contenidoTitulo, anchoTexto);
            var altoCuerpo = string.IsNullOrEmpty(descripcion) ? 0f : estiloCuerpo.CalcHeight(contenidoCuerpo, anchoTexto);
            var separacion = altoTitulo > 0f && altoCuerpo > 0f ? SeparacionTitulo : 0f;

            var anchoTarjeta = anchoTexto + (2f * RellenoX);
            var altoTarjeta = AltoAcento + RellenoY + altoTitulo + separacion + altoCuerpo + RellenoY;

            var x = cursor.x + DesfaseCursorX;
            var y = cursor.y + DesfaseCursorY;
            var anchoVirtual = EstiloInterfaz.AnchoVirtual;

            // Flip left/above cursor when approaching screen edges before clamping strictly inside viewport.
            if (x + anchoTarjeta > anchoVirtual - MargenPantalla)
            {
                x = cursor.x - DesfaseCursorX - anchoTarjeta;
            }

            if (y + altoTarjeta > EstiloInterfaz.AltoReferencia - MargenPantalla)
            {
                y = cursor.y - DesfaseCursorY - altoTarjeta;
            }

            x = Mathf.Clamp(x, MargenPantalla, Mathf.Max(MargenPantalla, anchoVirtual - MargenPantalla - anchoTarjeta));
            y = Mathf.Clamp(y, MargenPantalla, Mathf.Max(MargenPantalla, EstiloInterfaz.AltoReferencia - MargenPantalla - altoTarjeta));

            var tarjeta = new Rect(x, y, anchoTarjeta, altoTarjeta);
            EstiloInterfaz.DibujarMarco(tarjeta, EstiloInterfaz.ColorTooltipFondo, EstiloInterfaz.ColorBordeEsmeralda, 1f);
            EstiloInterfaz.DibujarRectSolido(new Rect(tarjeta.x + 1f, tarjeta.y + 1f, tarjeta.width - 2f, AltoAcento), EstiloInterfaz.ColorEsmeralda);

            var yTexto = tarjeta.y + AltoAcento + RellenoY;
            if (altoTitulo > 0f)
            {
                GUI.Label(new Rect(tarjeta.x + RellenoX, yTexto, anchoTexto, altoTitulo), contenidoTitulo, estiloTitulo);
                yTexto += altoTitulo + separacion;
            }

            if (altoCuerpo > 0f)
            {
                GUI.Label(new Rect(tarjeta.x + RellenoX, yTexto, anchoTexto, altoCuerpo), contenidoCuerpo, estiloCuerpo);
            }
        }

        private static void Limpiar()
        {
            _tituloPendiente = string.Empty;
            _descripcionPendiente = string.Empty;
            _cuadroPendiente = -1;
        }
    }
}
