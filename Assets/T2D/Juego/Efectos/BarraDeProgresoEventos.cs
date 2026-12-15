using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Compact botanical-styled progress pill centered directly beneath the top bar showing how many
    /// level events have spawned, resolved and remain active without overlapping map cells or HUD labels.
    /// Fase 7. With waves the label reads "Oleada N de M".
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida), typeof(ZonasDeInterfaz))]
    public sealed class BarraDeProgresoEventos : MonoBehaviour, IParteDePartida
    {
        // Fits in the open band below the top bar and above the framed map top edge at 16:9, 16:10, and 4:3.
        private const float AnchoPanel = 380f;
        private const float MargenHorizontal = 12f;
        private const float AnchoEtiqueta = 132f;
        private const float AnchoPorcentaje = 42f;
        private const float SeparacionInterna = 8f;
        private const float AltoPista = 10f;
        private const int MaxDivisionesVisibles = 24;

        private Partida _partida;
        private ZonasDeInterfaz _zonas;
        private GeneradorDeEventos _generador;
        private TemaBotanico _tema;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _zonas = GetComponent<ZonasDeInterfaz>();
            TryGetComponent(out _generador);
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

            var anchoCentralDisponible = Mathf.Max(
                240f,
                EstiloInterfaz.AnchoVirtual - EstiloInterfaz.MargenIzquierdoSeguro - EstiloInterfaz.MargenDerechoSeguro);
            var anchoPanel = Mathf.Min(AnchoPanel, anchoCentralDisponible);
            var altoPanel = EstiloInterfaz.AltoBarraEventos;
            var panel = new Rect(
                (EstiloInterfaz.AnchoVirtual - anchoPanel) / 2f,
                EstiloInterfaz.PosicionYBarraEventos,
                anchoPanel,
                altoPanel);
            _zonas.Registrar(panel);
            _tema.DibujarPanelInterno(panel);

            var resueltos = Mathf.Max(0, estado.Aparecidos - estado.Activos);
            var pendientes = Mathf.Max(0, total - estado.Aparecidos);
            var fraccionResueltos = Mathf.Clamp01((float)resueltos / total);
            var fraccionActivos = Mathf.Clamp01((float)estado.Activos / total);

            var rectEtiqueta = new Rect(panel.x + MargenHorizontal, panel.y, AnchoEtiqueta, altoPanel);
            var oleadas = _generador != null ? _generador.Oleadas : null;
            var etiqueta = oleadas != null
                ? $"Oleada {oleadas.IndiceDeOleada + 1} de {oleadas.Plan.Oleadas.Count}"
                : $"Evento {estado.Aparecidos} de {total}";
            GUI.Label(rectEtiqueta, etiqueta, _tema.EtiquetaBarra);

            var xPista = rectEtiqueta.xMax + SeparacionInterna;
            var anchoPista = Mathf.Max(40f, anchoPanel - (2f * MargenHorizontal) - AnchoEtiqueta - AnchoPorcentaje - (2f * SeparacionInterna));
            var pista = new Rect(xPista, panel.y + ((altoPanel - AltoPista) / 2f), anchoPista, AltoPista);
            DibujarPista(pista, fraccionResueltos, fraccionActivos, total);

            var porcentaje = Mathf.RoundToInt(fraccionResueltos * 100f);
            var rectPorcentaje = new Rect(pista.xMax + SeparacionInterna, panel.y, AnchoPorcentaje, altoPanel);
            GUI.Label(rectPorcentaje, $"{porcentaje} %", _tema.ValorBarra);

            TooltipInterfaz.Mostrar(
                panel,
                oleadas != null ? _generador.TituloDeOleada() : "Progreso del nivel",
                $"Evento {estado.Aparecidos} de {total} · Resueltos: {resueltos} · Activos: {estado.Activos} · Por aparecer: {pendientes}\nDetén todos los eventos protegiendo el silo de agua.");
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
