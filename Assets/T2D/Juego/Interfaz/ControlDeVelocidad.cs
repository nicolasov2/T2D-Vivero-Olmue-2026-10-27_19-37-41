using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Botanical speed control dock: Pause, x1, x2, and x3 buttons that control <see cref="Time.timeScale"/>,
    /// with emerald active highlight, clean disable outside active play, and hover tooltips.
    /// </summary>
    public sealed class ControlDeVelocidad
    {
        /// <summary>Height the panel needs.</summary>
        public const float Alto = 100f;

        private const float Margen = 10f;
        private const float MargenSuperior = 7f;
        private const float AltoTitulo = 20f;
        private const float EspacioBajoTitulo = 6f;
        private const float AltoBoton = 27f;
        private const float Separacion = 6f;
        private const int Columnas = 2;
        private const float VelocidadNormal = 1f;
        private const float TamanoIcono = 14f;

        private static readonly float[] Velocidades = { 0f, 1f, 2f, 3f };
        private static readonly string[] Etiquetas = { "Pausa", "x1", "x2", "x3" };
        private static readonly string[] TitulosTooltip = { "Pausar reloj", "Velocidad normal (x1)", "Velocidad rápida (x2)", "Velocidad máxima (x3)" };
        private static readonly string[] DescripcionesTooltip =
        {
            "Detiene el tiempo para planificar cámaras y revisar el vivero.",
            "Ritmo estándar de aparición de eventos y riego.",
            "Duplica la velocidad del reloj de la partida.",
            "Triplica la velocidad del reloj de la partida.",
        };

        /// <summary>True while the match clock is stopped.</summary>
        public static bool EstaEnPausa => Time.timeScale <= 0f;

        /// <summary>Back to normal speed, so the editor never keeps a stopped clock after Play.</summary>
        public static void Restablecer() => Time.timeScale = VelocidadNormal;

        /// <summary>Draws the panel inside <paramref name="panel"/> (virtual units).</summary>
        public void Dibujar(Rect panel, bool habilitado = true)
        {
            GUI.Box(panel, GUIContent.none, EstiloInterfaz.Caja);

            var yTitulo = panel.y + MargenSuperior;
            GUI.DrawTexture(
                new Rect(panel.x + Margen, yTitulo + ((AltoTitulo - TamanoIcono) * 0.5f), TamanoIcono, TamanoIcono),
                IconosInterfaz.Velocidad,
                ScaleMode.ScaleToFit);
            GUI.Label(
                new Rect(panel.x + Margen + TamanoIcono + 6f, yTitulo, panel.width - (2f * Margen) - TamanoIcono - 6f, AltoTitulo),
                "VELOCIDAD",
                EstiloInterfaz.EtiquetaAcento);

            var ancho = (panel.width - (2f * Margen) - ((Columnas - 1) * Separacion)) / Columnas;
            var primeraFila = yTitulo + AltoTitulo + EspacioBajoTitulo;
            var habilitadoAnterior = GUI.enabled;
            GUI.enabled = habilitadoAnterior && habilitado;

            for (var i = 0; i < Velocidades.Length; i++)
            {
                var columna = i % Columnas;
                var fila = i / Columnas;
                var boton = new Rect(
                    panel.x + Margen + (columna * (ancho + Separacion)),
                    primeraFila + (fila * (AltoBoton + Separacion)),
                    ancho,
                    AltoBoton);
                DibujarBoton(boton, i, habilitado);
            }

            GUI.enabled = habilitadoAnterior;
        }

        private static void DibujarBoton(Rect boton, int indice, bool habilitado)
        {
            var velocidad = Velocidades[indice];
            var activa = Mathf.Approximately(Time.timeScale, velocidad);
            var estilo = activa ? EstiloInterfaz.BotonCompactoActivo : EstiloInterfaz.BotonCompacto;

            if (GUI.Button(boton, Etiquetas[indice], estilo) && habilitado && !activa)
            {
                Time.timeScale = velocidad;
                GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);
            }

            TooltipInterfaz.Mostrar(boton, TitulosTooltip[indice], DescripcionesTooltip[indice]);
        }
    }
}
