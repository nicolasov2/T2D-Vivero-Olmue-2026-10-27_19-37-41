using System;
using System.Collections.Generic;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Cached solid textures and IMGUI styles for the opaque botanical-dark modals and menus.
    /// Must be constructed inside OnGUI and disposed in OnDestroy to avoid leaking Texture2D instances.
    /// </summary>
    internal sealed class TemaBotanico : IDisposable
    {
        /// <summary>Solid dark green-slate color used for the main menu background and camera.</summary>
        public static readonly Color ColorFondoMenu = new Color(16f / 255f, 26f / 255f, 21f / 255f, 1f);

        private static readonly Color ColorFondoAtenuado = new Color(10f / 255f, 18f / 255f, 14f / 255f, 0.85f);
        private static readonly Color ColorTarjeta = new Color(23f / 255f, 38f / 255f, 30f / 255f, 1f);
        private static readonly Color ColorBordeTarjeta = new Color(46f / 255f, 74f / 255f, 59f / 255f, 1f);
        private static readonly Color ColorPanelInterno = new Color(17f / 255f, 30f / 255f, 23f / 255f, 1f);
        private static readonly Color ColorBordeInterno = new Color(37f / 255f, 59f / 255f, 47f / 255f, 1f);
        private static readonly Color ColorSeparador = new Color(42f / 255f, 66f / 255f, 53f / 255f, 1f);
        private static readonly Color ColorAcentoVerde = new Color(46f / 255f, 125f / 255f, 79f / 255f, 1f);
        private static readonly Color ColorAcentoVerdeHover = new Color(57f / 255f, 153f / 255f, 97f / 255f, 1f);
        private static readonly Color ColorAcentoVerdeActivo = new Color(35f / 255f, 97f / 255f, 61f / 255f, 1f);
        private static readonly Color ColorAcentoTerracota = new Color(184f / 255f, 74f / 255f, 57f / 255f, 1f);
        private static readonly Color ColorAcentoTerracotaHover = new Color(204f / 255f, 92f / 255f, 74f / 255f, 1f);
        private static readonly Color ColorAcentoTerracotaActivo = new Color(150f / 255f, 58f / 255f, 44f / 255f, 1f);
        private static readonly Color ColorSecundario = new Color(36f / 255f, 56f / 255f, 45f / 255f, 1f);
        private static readonly Color ColorSecundarioHover = new Color(47f / 255f, 74f / 255f, 60f / 255f, 1f);
        private static readonly Color ColorSecundarioActivo = new Color(27f / 255f, 43f / 255f, 34f / 255f, 1f);
        private static readonly Color ColorTextoPrimario = new Color(240f / 255f, 244f / 255f, 241f / 255f, 1f);
        private static readonly Color ColorTextoSecundario = new Color(169f / 255f, 190f / 255f, 177f / 255f, 1f);
        private static readonly Color ColorTextoSobreTitulo = new Color(104f / 255f, 168f / 255f, 130f / 255f, 1f);
        private static readonly Color ColorTextoSeccion = new Color(128f / 255f, 196f / 255f, 155f / 255f, 1f);
        private static readonly Color ColorTextoCuerpo = new Color(220f / 255f, 230f / 255f, 223f / 255f, 1f);
        private static readonly Color ColorEstrellaDorada = new Color(242f / 255f, 193f / 255f, 78f / 255f, 1f);
        private static readonly Color ColorEstrellaVacia = new Color(74f / 255f, 93f / 255f, 82f / 255f, 1f);
        private static readonly Color ColorFondoBarraProgreso = new Color(11f / 255f, 20f / 255f, 15f / 255f, 1f);
        private static readonly Color ColorProgresoResuelto = new Color(58f / 255f, 166f / 255f, 103f / 255f, 1f);
        private static readonly Color ColorProgresoActivo = new Color(224f / 255f, 166f / 255f, 62f / 255f, 1f);
        private static readonly Color ColorBarraSilenciada = new Color(72f / 255f, 94f / 255f, 82f / 255f, 1f);

        private readonly List<Texture2D> _texturas = new List<Texture2D>();
        private readonly Texture2D _fondoAtenuado;
        private readonly Texture2D _fondoMenu;
        private readonly Texture2D _tarjeta;
        private readonly Texture2D _bordeTarjeta;
        private readonly Texture2D _panelInterno;
        private readonly Texture2D _bordeInterno;
        private readonly Texture2D _separador;
        private readonly Texture2D _rellenoSilenciado;
        private readonly GUIStyle _estiloPistaSlider;
        private readonly GUIStyle _estiloTiradorSlider;
        private readonly GUIStyle _estiloTiradorSilenciado;

        private bool _desechado;

        public TemaBotanico()
        {
            _fondoAtenuado = CrearTextura(ColorFondoAtenuado);
            _fondoMenu = CrearTextura(ColorFondoMenu);
            _tarjeta = CrearTextura(ColorTarjeta);
            _bordeTarjeta = CrearTextura(ColorBordeTarjeta);
            _panelInterno = CrearTextura(ColorPanelInterno);
            _bordeInterno = CrearTextura(ColorBordeInterno);
            _separador = CrearTextura(ColorSeparador);
            AcentoVerde = CrearTextura(ColorAcentoVerde);
            AcentoTerracota = CrearTextura(ColorAcentoTerracota);
            FondoBarraProgreso = CrearTextura(ColorFondoBarraProgreso);
            RellenoProgresoResuelto = CrearTextura(ColorProgresoResuelto);
            RellenoProgresoActivo = CrearTextura(ColorProgresoActivo);
            _rellenoSilenciado = CrearTextura(ColorBarraSilenciada);

            var transparente = CrearTextura(Color.clear);
            var tiradorNormal = CrearTextura(ColorTextoPrimario);
            var tiradorSilenciado = CrearTextura(ColorTextoSecundario);
            var botonPrimarioHover = CrearTextura(ColorAcentoVerdeHover);
            var botonPrimarioActivo = CrearTextura(ColorAcentoVerdeActivo);
            var botonSecundario = CrearTextura(ColorSecundario);
            var botonSecundarioHover = CrearTextura(ColorSecundarioHover);
            var botonSecundarioActivo = CrearTextura(ColorSecundarioActivo);
            var botonTerracotaHover = CrearTextura(ColorAcentoTerracotaHover);
            var botonTerracotaActivo = CrearTextura(ColorAcentoTerracotaActivo);

            TituloGrande = CrearTexto(36, FontStyle.Bold, TextAnchor.MiddleCenter, ColorTextoPrimario);
            TituloModal = CrearTexto(28, FontStyle.Bold, TextAnchor.MiddleCenter, ColorTextoPrimario);
            SobreTitulo = CrearTexto(12, FontStyle.Bold, TextAnchor.MiddleCenter, ColorTextoSobreTitulo);
            Subtitulo = CrearTexto(15, FontStyle.Normal, TextAnchor.MiddleCenter, ColorTextoSecundario, ajustarLinea: true);
            EtiquetaFila = CrearTexto(15, FontStyle.Normal, TextAnchor.MiddleLeft, ColorTextoSecundario);
            ValorFila = CrearTexto(15, FontStyle.Bold, TextAnchor.MiddleRight, ColorTextoPrimario);
            TituloSeccion = CrearTexto(15, FontStyle.Bold, TextAnchor.MiddleLeft, ColorTextoSeccion);
            TextoInstruccion = CrearTexto(14, FontStyle.Normal, TextAnchor.UpperLeft, ColorTextoCuerpo, ajustarLinea: true);
            EstrellaDorada = CrearTexto(38, FontStyle.Bold, TextAnchor.MiddleCenter, ColorEstrellaDorada);
            EstrellaVacia = CrearTexto(38, FontStyle.Bold, TextAnchor.MiddleCenter, ColorEstrellaVacia);
            EtiquetaBarra = CrearTexto(13, FontStyle.Bold, TextAnchor.MiddleLeft, ColorTextoPrimario);
            ValorBarra = CrearTexto(12, FontStyle.Bold, TextAnchor.MiddleRight, ColorTextoSecundario);

            BotonPrimario = CrearBoton(AcentoVerde, botonPrimarioHover, botonPrimarioActivo, ColorTextoPrimario, 17);
            BotonSecundario = CrearBoton(botonSecundario, botonSecundarioHover, botonSecundarioActivo, ColorTextoPrimario, 16);
            BotonCompacto = CrearBotonCompacto(botonSecundario, botonSecundarioHover, botonSecundarioActivo, ColorTextoPrimario, 13);
            BotonSilenciado = CrearBotonCompacto(AcentoTerracota, botonTerracotaHover, botonTerracotaActivo, ColorTextoPrimario, 13);

            _estiloPistaSlider = new GUIStyle
            {
                fixedHeight = 18f,
                margin = new RectOffset(0, 0, 0, 0),
                padding = new RectOffset(0, 0, 0, 0),
            };
            _estiloPistaSlider.normal.background = transparente;

            _estiloTiradorSlider = CrearTiradorSlider(tiradorNormal, botonPrimarioHover, AcentoVerde);
            _estiloTiradorSilenciado = CrearTiradorSlider(tiradorSilenciado, tiradorNormal, tiradorNormal);
        }

        public Texture2D AcentoVerde { get; }

        public Texture2D AcentoTerracota { get; }

        public Texture2D FondoBarraProgreso { get; }

        public Texture2D RellenoProgresoResuelto { get; }

        public Texture2D RellenoProgresoActivo { get; }

        public GUIStyle TituloGrande { get; }

        public GUIStyle TituloModal { get; }

        public GUIStyle SobreTitulo { get; }

        public GUIStyle Subtitulo { get; }

        public GUIStyle EtiquetaFila { get; }

        public GUIStyle ValorFila { get; }

        public GUIStyle TituloSeccion { get; }

        public GUIStyle TextoInstruccion { get; }

        public GUIStyle EstrellaDorada { get; }

        public GUIStyle EstrellaVacia { get; }

        public GUIStyle EtiquetaBarra { get; }

        public GUIStyle ValorBarra { get; }

        public GUIStyle BotonPrimario { get; }

        public GUIStyle BotonSecundario { get; }

        public GUIStyle BotonCompacto { get; }

        public GUIStyle BotonSilenciado { get; }

        /// <summary>Draws a dimmed full-screen backdrop for modals.</summary>
        public void DibujarFondoAtenuado(Rect pantalla) => GUI.DrawTexture(pantalla, _fondoAtenuado);

        /// <summary>Draws the solid botanical background for the main menu.</summary>
        public void DibujarFondoMenu(Rect pantalla) => GUI.DrawTexture(pantalla, _fondoMenu);

        /// <summary>Draws an opaque framed card with a top accent bar.</summary>
        public void DibujarTarjeta(Rect tarjeta, Texture2D texturaAcento)
        {
            const float grosorBorde = 2f;
            const float altoAcento = 6f;
            GUI.DrawTexture(tarjeta, _bordeTarjeta);
            GUI.DrawTexture(
                new Rect(tarjeta.x + grosorBorde, tarjeta.y + grosorBorde, tarjeta.width - (2f * grosorBorde), tarjeta.height - (2f * grosorBorde)),
                _tarjeta);
            GUI.DrawTexture(
                new Rect(tarjeta.x + grosorBorde, tarjeta.y + grosorBorde, tarjeta.width - (2f * grosorBorde), altoAcento),
                texturaAcento);
        }

        /// <summary>Draws a recessed inner box for summary metrics or instructions.</summary>
        public void DibujarPanelInterno(Rect panel)
        {
            const float grosorBorde = 1f;
            GUI.DrawTexture(panel, _bordeInterno);
            GUI.DrawTexture(
                new Rect(panel.x + grosorBorde, panel.y + grosorBorde, panel.width - (2f * grosorBorde), panel.height - (2f * grosorBorde)),
                _panelInterno);
        }

        /// <summary>Draws a subtle horizontal divider line.</summary>
        public void DibujarSeparador(float x, float y, float ancho) =>
            GUI.DrawTexture(new Rect(x, y, ancho, 1f), _separador);

        /// <summary>
        /// Draws a labeled botanical volume slider row (label, filled track, and percentage)
        /// and returns the updated normalized value in [0, 1].
        /// </summary>
        public float DibujarControlVolumen(Rect fila, string etiqueta, float valorActual, bool silenciado)
        {
            const float anchoEtiqueta = 66f;
            const float anchoPorcentaje = 44f;
            const float separacion = 8f;
            const float altoPista = 8f;
            const float altoSlider = 18f;

            var valor = Mathf.Clamp01(valorActual);
            GUI.Label(new Rect(fila.x, fila.y, anchoEtiqueta, fila.height), etiqueta, EtiquetaBarra);

            var xSlider = fila.x + anchoEtiqueta + separacion;
            var anchoSlider = Mathf.Max(40f, fila.width - anchoEtiqueta - anchoPorcentaje - (2f * separacion));
            var yPista = fila.y + ((fila.height - altoPista) / 2f);
            GUI.DrawTexture(new Rect(xSlider, yPista, anchoSlider, altoPista), FondoBarraProgreso);
            if (valor > 0.001f)
            {
                GUI.DrawTexture(
                    new Rect(xSlider, yPista, anchoSlider * valor, altoPista),
                    silenciado ? _rellenoSilenciado : RellenoProgresoResuelto);
            }

            var ySlider = fila.y + ((fila.height - altoSlider) / 2f);
            var nuevoValor = GUI.HorizontalSlider(
                new Rect(xSlider, ySlider, anchoSlider, altoSlider),
                valor,
                0f,
                1f,
                _estiloPistaSlider,
                silenciado ? _estiloTiradorSilenciado : _estiloTiradorSlider);

            GUI.Label(
                new Rect(fila.xMax - anchoPorcentaje, fila.y, anchoPorcentaje, fila.height),
                $"{Mathf.RoundToInt(Mathf.Clamp01(nuevoValor) * 100f)}%",
                ValorBarra);

            return Mathf.Clamp01(nuevoValor);
        }

        /// <summary>
        /// Swallows remaining mouse events so clicks on a modal backdrop never pass through to
        /// lower-depth IMGUI panels behind it.
        /// </summary>
        public static void ConsumirEventosDeRaton()
        {
            var tipo = Event.current.type;
            if (tipo == EventType.MouseDown
                || tipo == EventType.MouseUp
                || tipo == EventType.MouseDrag
                || tipo == EventType.ScrollWheel)
            {
                Event.current.Use();
            }
        }

        /// <inheritdoc />
        public void Dispose()
        {
            if (_desechado)
            {
                return;
            }

            _desechado = true;
            foreach (var textura in _texturas)
            {
                if (textura != null)
                {
                    UnityEngine.Object.Destroy(textura);
                }
            }

            _texturas.Clear();
        }

        private Texture2D CrearTextura(Color color)
        {
            var textura = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
            };
            textura.SetPixel(0, 0, color);
            textura.Apply();
            _texturas.Add(textura);
            return textura;
        }

        // Constructing GUIStyle from scratch avoids Unity skin scaledBackgrounds overriding custom textures on HiDPI displays.
        private static GUIStyle CrearTexto(int tamano, FontStyle estiloFuente, TextAnchor alineacion, Color color, bool ajustarLinea = false)
        {
            var estilo = new GUIStyle
            {
                font = GUI.skin.font,
                fontSize = tamano,
                fontStyle = estiloFuente,
                alignment = alineacion,
                wordWrap = ajustarLinea,
            };
            estilo.normal.textColor = color;
            return estilo;
        }

        private static GUIStyle CrearBoton(Texture2D normal, Texture2D hover, Texture2D activo, Color texto, int tamanoFuente)
        {
            var estilo = new GUIStyle
            {
                font = GUI.skin.font,
                fontSize = tamanoFuente,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(16, 16, 8, 8),
            };
            estilo.normal.background = normal;
            estilo.normal.textColor = texto;
            estilo.hover.background = hover;
            estilo.hover.textColor = texto;
            estilo.active.background = activo;
            estilo.active.textColor = texto;
            estilo.focused.background = hover;
            estilo.focused.textColor = texto;
            return estilo;
        }

        private static GUIStyle CrearBotonCompacto(Texture2D normal, Texture2D hover, Texture2D activo, Color texto, int tamanoFuente)
        {
            var estilo = CrearBoton(normal, hover, activo, texto, tamanoFuente);
            estilo.padding = new RectOffset(10, 10, 4, 4);
            return estilo;
        }

        private static GUIStyle CrearTiradorSlider(Texture2D normal, Texture2D hover, Texture2D activo)
        {
            var estilo = new GUIStyle
            {
                fixedWidth = 14f,
                fixedHeight = 18f,
                margin = new RectOffset(0, 0, 0, 0),
                padding = new RectOffset(0, 0, 0, 0),
            };
            estilo.normal.background = normal;
            estilo.hover.background = hover;
            estilo.active.background = activo;
            estilo.focused.background = hover;
            return estilo;
        }
    }
}
