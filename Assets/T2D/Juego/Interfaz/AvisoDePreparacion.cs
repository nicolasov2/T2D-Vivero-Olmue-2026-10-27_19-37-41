using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 7. Variant of the next-event card during the preparation pause between waves: the next
    /// wave's title, the pause countdown and a "Lanzar oleada ahora" button that grants the plan's bonus.
    /// </summary>
    public sealed class AvisoDePreparacion
    {
        private const float Margen = 10f;
        private const float AltoAcento = 3f;
        private const float AltoEncabezado = 18f;
        private const float AltoNombreMinimo = 20f;
        private const float AltoBarraCuenta = 7f;
        private const float AltoCuenta = 18f;
        private const float AltoBoton = 28f;
        private const float AltoBono = 16f;

        private GUIStyle _estiloNombre;
        private GUIStyle _estiloCuenta;
        private GUIStyle _estiloBono;

        /// <summary>Draws the card with its top-left corner at <paramref name="origen"/> and returns its rectangle.</summary>
        public Rect Dibujar(Vector2 origen, float ancho, GeneradorDeEventos generador, bool interactivo)
        {
            AsegurarEstilos();
            var oleadas = generador.Oleadas;
            var titulo = generador.TituloDeOleada();
            var bono = oleadas.Plan.BonificacionPorAdelantar;
            var textoBono = TextoBonificacion(bono);
            var anchoTexto = ancho - (2f * Margen);
            var altoNombre = Mathf.Max(AltoNombreMinimo, _estiloNombre.CalcHeight(new GUIContent(titulo), anchoTexto));

            var alto = AltoAcento + 7f + AltoEncabezado + 4f + altoNombre + 6f + AltoBarraCuenta + 4f + AltoCuenta + 6f + AltoBoton
                + (textoBono.Length > 0 ? 2f + AltoBono : 0f) + 9f;
            var panel = new Rect(origen.x, origen.y, ancho, alto);
            GUI.Box(panel, GUIContent.none, EstiloInterfaz.Caja);
            EstiloInterfaz.DibujarRectSolido(new Rect(panel.x + 1f, panel.y + 1f, panel.width - 2f, AltoAcento), EstiloInterfaz.ColorAlertaAmbar);

            var x = panel.x + Margen;
            var y = panel.y + AltoAcento + 7f;
            GUI.Label(new Rect(x, y, anchoTexto, AltoEncabezado), "PAUSA DE PREPARACIÓN", EstiloInterfaz.EtiquetaAcento);
            y += AltoEncabezado + 4f;

            GUI.Label(new Rect(x, y, anchoTexto, altoNombre), titulo, _estiloNombre);
            y += altoNombre + 6f;

            var restante = oleadas.SegundosDePreparacionRestantes;
            var progreso = 1f - Mathf.Clamp01(restante / Mathf.Max(0.1f, oleadas.DuracionDePreparacion));
            EstiloInterfaz.DibujarBarraProgreso(new Rect(x, y, anchoTexto, AltoBarraCuenta), progreso, EstiloInterfaz.ColorAlertaAmbar);
            y += AltoBarraCuenta + 4f;

            var cuenta = ControlDeVelocidad.EstaEnPausa ? "En pausa" : $"Comienza en {Mathf.CeilToInt(restante)} s";
            GUI.Label(new Rect(x, y, anchoTexto, AltoCuenta), cuenta, _estiloCuenta);
            y += AltoCuenta + 6f;

            var boton = new Rect(x, y, anchoTexto, AltoBoton);
            DibujarBoton(boton, generador, interactivo, textoBono);
            if (textoBono.Length > 0)
            {
                EstiloInterfaz.DibujarEtiquetaConColor(
                    new Rect(x, boton.yMax + 2f, anchoTexto, AltoBono),
                    $"{textoBono} al adelantar",
                    _estiloBono,
                    bono.Agua > 0 ? EstiloInterfaz.ColorAgua : EstiloInterfaz.ColorEnergia);
            }

            TooltipInterfaz.Mostrar(
                new Rect(panel.x, panel.y, panel.width, boton.y - panel.y),
                "Pausa de preparación",
                "Construye, repara o desmantela cámaras antes de la próxima oleada. La cuenta se detiene en pausa y acelera con x2 y x3.");
            return panel;
        }

        private static void DibujarBoton(Rect boton, GeneradorDeEventos generador, bool interactivo, string textoBono)
        {
            var habilitadoAnterior = GUI.enabled;
            GUI.enabled = habilitadoAnterior && interactivo;
            if (GUI.Button(boton, "Lanzar oleada ahora", EstiloInterfaz.BotonCompactoActivo) && interactivo && generador.LanzarOleadaAhora())
            {
                GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);
            }

            GUI.enabled = habilitadoAnterior;
            var detalle = textoBono.Length > 0 ? $"Termina la pausa ahora y recibe {textoBono}." : "Termina la pausa ahora.";
            TooltipInterfaz.Mostrar(boton, "Lanzar oleada ahora", detalle);
        }

        private static string TextoBonificacion(Costo bono)
        {
            if (bono.Agua > 0 && bono.Energia > 0) return $"+{bono.Agua} agua · +{bono.Energia} energía";
            if (bono.Agua > 0) return $"+{bono.Agua} agua";
            return bono.Energia > 0 ? $"+{bono.Energia} energía" : string.Empty;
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
            _estiloCuenta = new GUIStyle(EstiloInterfaz.TextoSecundario) { fontSize = 12, alignment = TextAnchor.MiddleLeft };
            _estiloBono = new GUIStyle(EstiloInterfaz.TextoSecundario) { fontSize = 11, alignment = TextAnchor.MiddleCenter };
        }
    }
}
