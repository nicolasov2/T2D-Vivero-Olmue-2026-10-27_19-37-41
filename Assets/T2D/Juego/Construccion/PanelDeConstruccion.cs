using System;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1687. Botanical bottom build bar: styled station cards with camera icon, Water/Energy icon
    /// costs (coral/dimmed when unaffordable), selection highlight, and detailed hover tooltips.
    /// </summary>
    [RequireComponent(typeof(ControladorDeToques))]
    public sealed class PanelDeConstruccion : MonoBehaviour, IParteDePartida
    {
        private const float AnchoTarjeta = 256f;
        private const float AltoTarjeta = 62f;
        private const float MargenX = 16f;
        private const float SeparacionTarjetas = 12f;
        private const float LadoCajaIcono = 44f;
        private const float LadoIconoCamara = 30f;
        private const float LadoIconoRecurso = 14f;

        [SerializeField] private EstacionDefinicionSO[] estaciones = Array.Empty<EstacionDefinicionSO>();
        [SerializeField] private Color colorElegida = new Color(0.28f, 0.75f, 0.46f);

        private Partida _partida;
        private ControladorDeToques _toques;
        private ZonasDeInterfaz _zonas;
        private GUIStyle _estiloNombre;
        private GUIStyle _estiloCosto;
        private GUIStyle _estiloAyuda;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _toques = GetComponent<ControladorDeToques>();
            _zonas = GetComponent<ZonasDeInterfaz>();
        }

        /// <summary>Fase 6. Station asset whose domain definition is <paramref name="definicion"/>, or null.</summary>
        public EstacionDefinicionSO BuscarDefinicion(DefinicionEstacion definicion)
        {
            foreach (var estacion in estaciones)
            {
                if (estacion != null && estacion.Definicion == definicion)
                {
                    return estacion;
                }
            }

            return null;
        }

        private void OnGUI()
        {
            if (_partida == null || _partida.Nivel == null)
            {
                return;
            }

            AsegurarEstilos();
            EstiloInterfaz.AplicarEscala();

            var altoPanel = EstiloInterfaz.AltoPanelConstruccion;
            var anchoVirtual = EstiloInterfaz.AnchoVirtual;
            var panel = new Rect(0f, EstiloInterfaz.AltoReferencia - altoPanel, anchoVirtual, altoPanel);
            _zonas.Registrar(panel);

            GUI.Box(panel, GUIContent.none, EstiloInterfaz.Barra);
            EstiloInterfaz.DibujarRectSolido(new Rect(0f, panel.y, anchoVirtual, 1f), EstiloInterfaz.ColorBorde);

            GUI.Label(new Rect(MargenX, panel.y + 7f, 160f, 18f), "CONSTRUCCIÓN", EstiloInterfaz.EtiquetaAcento);
            var mensajeAyuda = _partida.Selector.Estado is SinSeleccion
                ? "Elige una estación y toca una casilla edificable del vivero"
                : "Toca una casilla para previsualizar · Esc cancela la selección";
            GUI.Label(new Rect(MargenX + 140f, panel.y + 7f, Mathf.Max(120f, anchoVirtual - (2f * MargenX) - 140f), 18f), mensajeAyuda, _estiloAyuda);

            for (var i = 0; i < estaciones.Length; i++)
            {
                var tarjeta = new Rect(MargenX + (i * (AnchoTarjeta + SeparacionTarjetas)), panel.y + 30f, AnchoTarjeta, AltoTarjeta);
                DibujarTarjeta(estaciones[i], tarjeta);
            }
        }

        private void DibujarTarjeta(EstacionDefinicionSO estacion, Rect tarjeta)
        {
            var definicion = estacion.Definicion;
            var creditos = _partida.Nivel.Creditos;
            var alcanzaAgua = creditos.Agua >= definicion.Costo.Agua;
            var alcanzaEnergia = creditos.Energia >= definicion.Costo.Energia;
            var puedePagar = alcanzaAgua && alcanzaEnergia;
            var elegida = EstaElegida(estacion);

            var estiloFondo = elegida ? EstiloInterfaz.PildoraDestacada : EstiloInterfaz.Boton;
            if (GUI.Button(tarjeta, GUIContent.none, estiloFondo))
            {
                GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);
                _toques.OlvidarEstacionSeleccionada();
                _partida.Selector.ElegirEstacion(definicion);
            }

            if (elegida)
            {
                EstiloInterfaz.DibujarRectSolido(new Rect(tarjeta.x + 1f, tarjeta.y + 1f, 4f, tarjeta.height - 2f), colorElegida);
            }

            var colorPrevio = GUI.color;
            if (!puedePagar)
            {
                GUI.color = new Color(1f, 1f, 1f, 0.72f);
            }

            // Camera icon badge on the left of the build card.
            var cajaIcono = new Rect(tarjeta.x + 10f, tarjeta.y + ((tarjeta.height - LadoCajaIcono) * 0.5f), LadoCajaIcono, LadoCajaIcono);
            EstiloInterfaz.DibujarMarco(cajaIcono, EstiloInterfaz.ColorPanelInterno, elegida ? EstiloInterfaz.ColorBordeEsmeralda : EstiloInterfaz.ColorBordeSuave, 1f);
            GUI.DrawTexture(
                new Rect(
                    cajaIcono.x + ((LadoCajaIcono - LadoIconoCamara) * 0.5f),
                    cajaIcono.y + ((LadoCajaIcono - LadoIconoCamara) * 0.5f),
                    LadoIconoCamara,
                    LadoIconoCamara),
                IconosInterfaz.Camara,
                ScaleMode.ScaleToFit);

            var xTexto = cajaIcono.xMax + 10f;
            var anchoTexto = tarjeta.xMax - 10f - xTexto;
            GUI.Label(new Rect(xTexto, tarjeta.y + 9f, anchoTexto, 22f), definicion.Nombre, _estiloNombre);

            // Water and Energy icon costs row.
            var yCostos = tarjeta.y + 34f;
            var yIcono = yCostos + ((20f - LadoIconoRecurso) * 0.5f);

            GUI.DrawTexture(new Rect(xTexto, yIcono, LadoIconoRecurso, LadoIconoRecurso), IconosInterfaz.Agua, ScaleMode.ScaleToFit);
            var colorAgua = alcanzaAgua ? EstiloInterfaz.ColorAgua : EstiloInterfaz.ColorCoral;
            EstiloInterfaz.DibujarEtiquetaConColor(new Rect(xTexto + LadoIconoRecurso + 4f, yCostos, 68f, 20f), $"{definicion.Costo.Agua} agua", _estiloCosto, colorAgua);

            var xEnergia = xTexto + 94f;
            GUI.DrawTexture(new Rect(xEnergia, yIcono, LadoIconoRecurso, LadoIconoRecurso), IconosInterfaz.Energia, ScaleMode.ScaleToFit);
            var colorEnergia = alcanzaEnergia ? EstiloInterfaz.ColorEnergia : EstiloInterfaz.ColorCoral;
            EstiloInterfaz.DibujarEtiquetaConColor(new Rect(xEnergia + LadoIconoRecurso + 4f, yCostos, 82f, 20f), $"{definicion.Costo.Energia} energía", _estiloCosto, colorEnergia);

            GUI.color = colorPrevio;

            var reembolso = CalculadoraDeReembolso.Reembolso(definicion.Costo);
            var descripcion =
                $"Radio: {definicion.RadioCobertura} casillas · Integridad: {definicion.IntegridadMaxima}\n"
                + $"Riego cada {definicion.RecargaRiegoSegundos:0.#} s · {definicion.AguaPorRafaga} agua/ráfaga\n"
                + $"Reembolso al desmantelar: 50% ({reembolso})";
            if (!puedePagar)
            {
                descripcion += "\nCréditos insuficientes actualmente.";
            }

            TooltipInterfaz.Mostrar(tarjeta, definicion.Nombre, descripcion);
        }

        private bool EstaElegida(EstacionDefinicionSO estacion) => _partida.Selector.Estado switch
        {
            EstacionElegida elegida => elegida.Definicion == estacion.Definicion,
            Previsualizando previa => previa.Definicion == estacion.Definicion,
            _ => false,
        };

        private void AsegurarEstilos()
        {
            if (_estiloNombre != null)
            {
                return;
            }

            _estiloNombre = new GUIStyle(EstiloInterfaz.Titulo)
            {
                fontSize = 15,
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Clip,
            };

            _estiloCosto = new GUIStyle(EstiloInterfaz.TextoChico)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = false,
            };

            _estiloAyuda = new GUIStyle(EstiloInterfaz.TextoSecundario)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleRight,
                clipping = TextClipping.Clip,
            };
        }
    }
}
