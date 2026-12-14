using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Compact botanical-styled progress pill centered directly beneath the top bar showing how many
    /// level events have spawned, resolved and remain active without overlapping map cells or HUD labels.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida), typeof(ZonasDeInterfaz))]
    public sealed class BarraDeProgresoEventos : MonoBehaviour, IParteDePartida
    {
        // Fits in the open band below the 48px top bar and above the map top edge (~77.5px) at both 16:9 and 16:10.
        private const float PosicionY = 50f;
        private const float AnchoPanel = 380f;
        private const float AltoPanel = 26f;
        private const float MargenHorizontal = 12f;
        private const float AnchoEtiqueta = 132f;
        private const float AnchoPorcentaje = 42f;
        private const float SeparacionInterna = 8f;
        private const float AltoPista = 10f;
        private const int MaxDivisionesVisibles = 24;

        private Partida _partida;
        private ZonasDeInterfaz _zonas;
        private TemaBotanico _tema;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _zonas = GetComponent<ZonasDeInterfaz>();
        }

        private void OnDestroy()
        {
            _tema?.Dispose();
            _tema = null;
        }

        private void OnGUI()
        {
            if (_partida == null || _partida.Nivel == null)
            {
                return;
            }

            var estado = _partida.Nivel.Estado;
            var total = estado.TotalDeEventos;
            if (total <= 0)
            {
                return;
            }

            _tema ??= new TemaBotanico();
            EstiloInterfaz.AplicarEscala();

            var panel = new Rect(
                (EstiloInterfaz.AnchoVirtual - AnchoPanel) / 2f,
                PosicionY,
                AnchoPanel,
                AltoPanel);
            _zonas.Registrar(panel);
            _tema.DibujarPanelInterno(panel);

            var resueltos = Mathf.Max(0, estado.Aparecidos - estado.Activos);
            var fraccionResueltos = Mathf.Clamp01((float)resueltos / total);
            var fraccionActivos = Mathf.Clamp01((float)estado.Activos / total);

            var rectEtiqueta = new Rect(panel.x + MargenHorizontal, panel.y, AnchoEtiqueta, AltoPanel);
            GUI.Label(rectEtiqueta, $"Evento {estado.Aparecidos} de {total}", _tema.EtiquetaBarra);

            var xPista = rectEtiqueta.xMax + SeparacionInterna;
            var anchoPista = AnchoPanel - (2f * MargenHorizontal) - AnchoEtiqueta - AnchoPorcentaje - (2f * SeparacionInterna);
            var pista = new Rect(xPista, panel.y + ((AltoPanel - AltoPista) / 2f), anchoPista, AltoPista);
            DibujarPista(pista, fraccionResueltos, fraccionActivos, total);

            var porcentaje = Mathf.RoundToInt(fraccionResueltos * 100f);
            var rectPorcentaje = new Rect(pista.xMax + SeparacionInterna, panel.y, AnchoPorcentaje, AltoPanel);
            GUI.Label(rectPorcentaje, $"{porcentaje} %", _tema.ValorBarra);
        }

        private void DibujarPista(Rect pista, float fraccionResueltos, float fraccionActivos, int total)
        {
            GUI.DrawTexture(pista, _tema.FondoBarraProgreso);

            var anchoResueltos = pista.width * fraccionResueltos;
            if (anchoResueltos > 0f)
            {
                GUI.DrawTexture(
                    new Rect(pista.x, pista.y, anchoResueltos, pista.height),
                    _tema.RellenoProgresoResuelto);
            }

            var anchoActivos = Mathf.Min(pista.width - anchoResueltos, pista.width * fraccionActivos);
            if (anchoActivos > 0f)
            {
                var pulso = 0.78f + (0.22f * Mathf.Sin(Time.unscaledTime * 4f));
                var colorAnterior = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, pulso);
                GUI.DrawTexture(
                    new Rect(pista.x + anchoResueltos, pista.y, anchoActivos, pista.height),
                    _tema.RellenoProgresoActivo);
                GUI.color = colorAnterior;
            }

            if (total > 1 && total <= MaxDivisionesVisibles)
            {
                var paso = pista.width / total;
                for (var i = 1; i < total; i++)
                {
                    var xMarca = Mathf.Round(pista.x + (i * paso));
                    GUI.DrawTexture(new Rect(xMarca, pista.y, 1f, pista.height), _tema.FondoBarraProgreso);
                }
            }
        }
    }
}
