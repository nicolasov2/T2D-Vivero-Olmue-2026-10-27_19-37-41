using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Botanical next-event card in the left dock showing the upcoming stress event glyph, accent tint,
    /// countdown progress bar, seconds remaining, and threat/counterplay hover tooltip.
    /// Fase 7. Shows the preparation pause countdown between waves instead.
    /// </summary>
    public sealed class AvisoProximoEvento
    {
        private const float Margen = 10f;
        private const float AltoAcento = 3f;
        private const float AltoEncabezado = 18f;
        private const float AltoNombreMinimo = 20f;
        private const float TamanoIcono = 20f;
        private const float SeparacionIcono = 6f;
        private const float AltoBarraCuenta = 7f;
        private const float AltoCuenta = 18f;

        private readonly AvisoDePreparacion _preparacion = new AvisoDePreparacion();
        private GUIStyle _estiloNombre;
        private GUIStyle _estiloCuenta;

        /// <summary>Draws the panel with its top-left corner at <paramref name="origen"/> and returns its rectangle.</summary>
        public Rect Dibujar(Vector2 origen, float ancho, GeneradorDeEventos generador, bool interactivo = true)
        {
            if (generador.EstaEnPreparacion)
            {
                return _preparacion.Dibujar(origen, ancho, generador, interactivo);
            }

            AsegurarEstilos();
            var hayProximo = generador.TryObtenerProximo(out var proximo, out var segundos);
            var despejando = !hayProximo && generador.EstaDespejandoOleada;
            var nombre = hayProximo ? proximo.Nombre : despejando ? "Detén la oleada en curso" : "Sin próximos eventos";
            var anchoTexto = ancho - (2f * Margen) - (hayProximo ? TamanoIcono + SeparacionIcono : 0f);
            var altoNombre = Mathf.Max(AltoNombreMinimo, _estiloNombre.CalcHeight(new GUIContent(nombre), anchoTexto));

            var alto = AltoAcento + 7f + AltoEncabezado + 4f + altoNombre + (hayProximo ? 6f + AltoBarraCuenta + 4f + AltoCuenta : 0f) + 9f;
            var panel = new Rect(origen.x, origen.y, ancho, alto);

            GUI.Box(panel, GUIContent.none, EstiloInterfaz.Caja);
            var colorAcento = hayProximo ? ColorAcentoEvento(proximo.Color) : EstiloInterfaz.ColorBorde;
            EstiloInterfaz.DibujarRectSolido(new Rect(panel.x + 1f, panel.y + 1f, panel.width - 2f, AltoAcento), colorAcento);

            var x = panel.x + Margen;
            var y = panel.y + AltoAcento + 7f;
            GUI.Label(new Rect(x, y, ancho - (2f * Margen), AltoEncabezado), "PRÓXIMO EVENTO", EstiloInterfaz.EtiquetaAcento);
            y += AltoEncabezado + 4f;

            if (!hayProximo)
            {
                GUI.Label(new Rect(x, y, ancho - (2f * Margen), altoNombre), nombre, EstiloInterfaz.TextoSecundario);
                if (despejando)
                {
                    TooltipInterfaz.Mostrar(
                        panel,
                        generador.TituloDeOleada(),
                        "Ya aparecieron todos los eventos de esta oleada. La pausa de preparación empieza cuando terminen los que siguen en camino.");
                    return panel;
                }

                TooltipInterfaz.Mostrar(
                    panel,
                    "Sin eventos pendientes",
                    "Ya aparecieron todos los eventos del nivel. Neutraliza los eventos activos para completar la partida.");
                return panel;
            }

            var icono = IconosInterfaz.ParaEvento(proximo);
            var rectIcono = new Rect(x, y + ((Mathf.Max(AltoNombreMinimo, altoNombre) - TamanoIcono) * 0.5f), TamanoIcono, TamanoIcono);
            if (icono == IconosInterfaz.EventoGenerico)
            {
                var anterior = GUI.color;
                GUI.color = colorAcento;
                GUI.DrawTexture(rectIcono, icono, ScaleMode.ScaleToFit);
                GUI.color = anterior;
            }
            else
            {
                GUI.DrawTexture(rectIcono, icono, ScaleMode.ScaleToFit);
            }

            GUI.Label(new Rect(x + TamanoIcono + SeparacionIcono, y, anchoTexto, altoNombre), nombre, _estiloNombre);
            y += altoNombre + 6f;

            var intervalo = Mathf.Max(0.1f, generador.IntervaloActual);
            var progreso = 1f - Mathf.Clamp01(segundos / intervalo);
            var colorBarra = ControlDeVelocidad.EstaEnPausa ? EstiloInterfaz.ColorAlertaAmbar : colorAcento;
            EstiloInterfaz.DibujarBarraProgreso(new Rect(x, y, ancho - (2f * Margen), AltoBarraCuenta), progreso, colorBarra);
            y += AltoBarraCuenta + 4f;

            var cuenta = ControlDeVelocidad.EstaEnPausa ? "En pausa" : $"Aparece en {Mathf.CeilToInt(segundos)} s";
            GUI.Label(new Rect(x, y, ancho - (2f * Margen), AltoCuenta), cuenta, _estiloCuenta);

            TooltipInterfaz.Mostrar(panel, proximo.Nombre, DescripcionDeEvento(proximo));
            return panel;
        }

        private static Color ColorAcentoEvento(Color color) =>
            QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color;

        private static string DescripcionDeEvento(EventoDefinicionSO evento)
        {
            var baseTexto = evento switch
            {
                OlaDeCalorDefinicion => "Avanza hacia el silo de agua y reduce la reserva al llegar. Coloca cámaras SBC en su trayectoria para neutralizarla.",
                VientoDefinicion => "Daña la integridad de las cámaras SBC cercanas a la ruta. Neutralízalo pronto o repara tus estaciones.",
                DeshidratacionDefinicion => "Reduce la hidratación de los pasillos de plantines cercanos. Mantén cobertura de riego de precisión sobre los pasillos.",
                _ => "Evento climático de estrés que recorre el vivero hacia el silo. Detenlo con riego de precisión.",
            };

            if (evento.RecompensaAgua > 0 || evento.RecompensaEnergia > 0)
            {
                return $"{baseTexto}\nRecompensa al neutralizar: +{evento.RecompensaAgua} agua · +{evento.RecompensaEnergia} energía.";
            }

            return baseTexto;
        }

        private void AsegurarEstilos()
        {
            if (_estiloNombre != null)
            {
                return;
            }

            _estiloNombre = new GUIStyle(EstiloInterfaz.Texto)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = true,
            };

            _estiloCuenta = new GUIStyle(EstiloInterfaz.TextoSecundario)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft,
            };
        }
    }
}
