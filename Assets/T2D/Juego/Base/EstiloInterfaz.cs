using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Shared IMGUI scale, Olmué botanical palette, layout metrics, and bordered styles.
    /// Panels draw in a virtual 720-pixel-high space so the interface keeps its size on any screen.
    /// Styles can only be built inside OnGUI.
    /// </summary>
    public static class EstiloInterfaz
    {
        /// <summary>Virtual height of the interface.</summary>
        public const float AltoReferencia = 720f;

        /// <summary>Height of the responsive top HUD bar in virtual units.</summary>
        public const float AltoBarraSuperior = 48f;

        /// <summary>Height of the bottom build bar in virtual units.</summary>
        public const float AltoPanelConstruccion = 104f;

        /// <summary>Outer horizontal gap between side docks and viewport edges.</summary>
        public const float MargenLateral = 8f;

        /// <summary>Shared width of the left and right HUD columns.</summary>
        public const float AnchoColumnaLateral = 184f;

        /// <summary>Vertical spacing between stacked dock panels.</summary>
        public const float SeparacionPaneles = 8f;

        /// <summary>Top Y position of the event progress pill beneath the top bar.</summary>
        public const float PosicionYBarraEventos = 52f;

        /// <summary>Height of the event progress pill.</summary>
        public const float AltoBarraEventos = 26f;

        /// <summary>Standard height for compact dock action buttons (Sound, Menu).</summary>
        public const float AltoBotonDock = 32f;

        /// <summary>Safe horizontal clearance reserved on the left side for camera framing.</summary>
        public const float MargenIzquierdoSeguro = MargenLateral + AnchoColumnaLateral + 12f;

        /// <summary>Safe horizontal clearance reserved on the right side for camera framing.</summary>
        public const float MargenDerechoSeguro = MargenLateral + AnchoColumnaLateral + 12f;

        /// <summary>Safe top clearance reserved for the top bar, event progress pill, and row hydration chips.</summary>
        public const float MargenSuperiorSeguro = 106f;

        /// <summary>Safe bottom clearance reserved for the build bar and breathing margin.</summary>
        public const float MargenInferiorSeguro = AltoPanelConstruccion + 10f;

        // Cohesive Olmué dark botanical palette (aligned with TemaBotanico modals).
        public static readonly Color ColorBarra = new Color(16f / 255f, 27f / 255f, 21f / 255f, 0.97f);
        public static readonly Color ColorPanel = new Color(22f / 255f, 37f / 255f, 29f / 255f, 0.96f);
        public static readonly Color ColorPanelInterno = new Color(14f / 255f, 24f / 255f, 19f / 255f, 0.96f);
        public static readonly Color ColorBorde = new Color(46f / 255f, 75f / 255f, 59f / 255f, 1f);
        public static readonly Color ColorBordeSuave = new Color(36f / 255f, 58f / 255f, 46f / 255f, 1f);
        public static readonly Color ColorBordeEsmeralda = new Color(72f / 255f, 168f / 255f, 110f / 255f, 1f);
        public static readonly Color ColorTooltipFondo = new Color(12f / 255f, 21f / 255f, 16f / 255f, 0.98f);
        public static readonly Color ColorTextoPrimario = new Color(238f / 255f, 244f / 255f, 240f / 255f, 1f);
        public static readonly Color ColorTextoSecundario = new Color(168f / 255f, 191f / 255f, 177f / 255f, 1f);
        public static readonly Color ColorTextoAcento = new Color(126f / 255f, 204f / 255f, 156f / 255f, 1f);
        public static readonly Color ColorAgua = new Color(84f / 255f, 192f / 255f, 247f / 255f, 1f);
        public static readonly Color ColorEnergia = new Color(244f / 255f, 190f / 255f, 70f / 255f, 1f);
        public static readonly Color ColorEsmeralda = new Color(66f / 255f, 191f / 255f, 118f / 255f, 1f);
        public static readonly Color ColorAlertaAmbar = new Color(230f / 255f, 168f / 255f, 58f / 255f, 1f);
        public static readonly Color ColorCoral = new Color(227f / 255f, 95f / 255f, 77f / 255f, 1f);
        public static readonly Color ColorFondoBarraProgreso = new Color(10f / 255f, 18f / 255f, 14f / 255f, 1f);

        private static readonly Color ColorChipRelleno = new Color(80f / 255f, 96f / 255f, 88f / 255f, 0.94f);
        private static readonly Color ColorChipBorde = new Color(138f / 255f, 166f / 255f, 150f / 255f, 1f);
        private static readonly Color ColorBotonNormal = new Color(33f / 255f, 54f / 255f, 43f / 255f, 1f);
        private static readonly Color ColorBotonHover = new Color(44f / 255f, 73f / 255f, 58f / 255f, 1f);
        private static readonly Color ColorBotonActivo = new Color(24f / 255f, 41f / 255f, 32f / 255f, 1f);
        private static readonly Color ColorBotonBorde = new Color(56f / 255f, 90f / 255f, 71f / 255f, 1f);
        private static readonly Color ColorPrimarioNormal = new Color(43f / 255f, 122f / 255f, 75f / 255f, 1f);
        private static readonly Color ColorPrimarioHover = new Color(55f / 255f, 148f / 255f, 92f / 255f, 1f);
        private static readonly Color ColorPrimarioActivo = new Color(32f / 255f, 94f / 255f, 57f / 255f, 1f);
        private static readonly Color ColorTerracotaNormal = new Color(142f / 255f, 58f / 255f, 46f / 255f, 1f);
        private static readonly Color ColorTerracotaHover = new Color(168f / 255f, 71f / 255f, 57f / 255f, 1f);
        private static readonly Color ColorTerracotaActivo = new Color(110f / 255f, 44f / 255f, 35f / 255f, 1f);
        private static readonly Color ColorTerracotaBorde = new Color(192f / 255f, 92f / 255f, 76f / 255f, 1f);
        private static readonly Color ColorToastFondo = new Color(52f / 255f, 18f / 255f, 18f / 255f, 0.96f);
        private static readonly Color ColorToastBorde = new Color(196f / 255f, 68f / 255f, 62f / 255f, 1f);

        private const int TamanoTexto = 15;
        private const int TamanoTextoChico = 13;
        private const int TamanoChip = 13;
        private const int TamanoTitulo = 16;

        private static Texture2D _texturaBlanca;
        private static Texture2D _texturaCaja;
        private static Texture2D _texturaBarra;
        private static Texture2D _texturaPildora;
        private static Texture2D _texturaPildoraDestacada;
        private static Texture2D _texturaChip;
        private static Texture2D _texturaToastRechazo;
        private static Texture2D _texturaBotonNormal;
        private static Texture2D _texturaBotonHover;
        private static Texture2D _texturaBotonActivo;
        private static Texture2D _texturaPrimarioNormal;
        private static Texture2D _texturaPrimarioHover;
        private static Texture2D _texturaPrimarioActivo;
        private static Texture2D _texturaTerracotaNormal;
        private static Texture2D _texturaTerracotaHover;
        private static Texture2D _texturaTerracotaActivo;

        private static GUIStyle _caja;
        private static GUIStyle _barra;
        private static GUIStyle _pildora;
        private static GUIStyle _pildoraDestacada;
        private static GUIStyle _texto;
        private static GUIStyle _textoChico;
        private static GUIStyle _textoSecundario;
        private static GUIStyle _etiquetaAcento;
        private static GUIStyle _chip;
        private static GUIStyle _titulo;
        private static GUIStyle _boton;
        private static GUIStyle _botonPrimario;
        private static GUIStyle _botonTerracota;
        private static GUIStyle _botonCompacto;
        private static GUIStyle _botonCompactoActivo;
        private static GUIStyle _botonCompactoAlerta;
        private static GUIStyle _toastRechazo;
        private static GUIStyle _tooltipTitulo;
        private static GUIStyle _tooltipCuerpo;

        /// <summary>Real pixels per virtual unit.</summary>
        public static float Escala => Screen.height / AltoReferencia;

        /// <summary>Screen width in virtual units.</summary>
        public static float AnchoVirtual => Screen.width / Escala;

        /// <summary>Botanical dark-slate bordered panel background (backward-compatible API).</summary>
        public static GUIStyle Caja
        {
            get
            {
                AsegurarEstilos();
                return _caja;
            }
        }

        /// <summary>Deep botanical bar surface for top HUD and bottom build bar.</summary>
        public static GUIStyle Barra
        {
            get
            {
                AsegurarEstilos();
                return _barra;
            }
        }

        /// <summary>Recessed dark-botanical pill container for HUD metrics.</summary>
        public static GUIStyle Pildora
        {
            get
            {
                AsegurarEstilos();
                return _pildora;
            }
        }

        /// <summary>Highlighted emerald-bordered card container.</summary>
        public static GUIStyle PildoraDestacada
        {
            get
            {
                AsegurarEstilos();
                return _pildoraDestacada;
            }
        }

        /// <summary>Body text (backward-compatible API).</summary>
        public static GUIStyle Texto
        {
            get
            {
                AsegurarEstilos();
                return _texto;
            }
        }

        /// <summary>Smaller text for dense panels such as the legend (backward-compatible API).</summary>
        public static GUIStyle TextoChico
        {
            get
            {
                AsegurarEstilos();
                return _textoChico;
            }
        }

        /// <summary>Muted botanical secondary label.</summary>
        public static GUIStyle TextoSecundario
        {
            get
            {
                AsegurarEstilos();
                return _textoSecundario;
            }
        }

        /// <summary>Mint-sage accent section heading.</summary>
        public static GUIStyle EtiquetaAcento
        {
            get
            {
                AsegurarEstilos();
                return _etiquetaAcento;
            }
        }

        /// <summary>Small centred label on a tintable bordered chip, for world badges (backward-compatible API).</summary>
        public static GUIStyle Chip
        {
            get
            {
                AsegurarEstilos();
                return _chip;
            }
        }

        /// <summary>Bold title (backward-compatible API).</summary>
        public static GUIStyle Titulo
        {
            get
            {
                AsegurarEstilos();
                return _titulo;
            }
        }

        /// <summary>Botanical bordered button (backward-compatible API).</summary>
        public static GUIStyle Boton
        {
            get
            {
                AsegurarEstilos();
                return _boton;
            }
        }

        /// <summary>Emerald primary action button (Confirm, active speed).</summary>
        public static GUIStyle BotonPrimario
        {
            get
            {
                AsegurarEstilos();
                return _botonPrimario;
            }
        }

        /// <summary>Muted terracotta cancel/destructive action button.</summary>
        public static GUIStyle BotonTerracota
        {
            get
            {
                AsegurarEstilos();
                return _botonTerracota;
            }
        }

        /// <summary>Compact botanical dock button.</summary>
        public static GUIStyle BotonCompacto
        {
            get
            {
                AsegurarEstilos();
                return _botonCompacto;
            }
        }

        /// <summary>Compact emerald highlighted toggle button.</summary>
        public static GUIStyle BotonCompactoActivo
        {
            get
            {
                AsegurarEstilos();
                return _botonCompactoActivo;
            }
        }

        /// <summary>Compact muted terracotta alert/muted toggle button.</summary>
        public static GUIStyle BotonCompactoAlerta
        {
            get
            {
                AsegurarEstilos();
                return _botonCompactoAlerta;
            }
        }

        /// <summary>Dark crimson-bordered rejection toast pill style.</summary>
        public static GUIStyle ToastRechazo
        {
            get
            {
                AsegurarEstilos();
                return _toastRechazo;
            }
        }

        /// <summary>Tooltip bold title style.</summary>
        public static GUIStyle TooltipTitulo
        {
            get
            {
                AsegurarEstilos();
                return _tooltipTitulo;
            }
        }

        /// <summary>Tooltip body description style.</summary>
        public static GUIStyle TooltipCuerpo
        {
            get
            {
                AsegurarEstilos();
                return _tooltipCuerpo;
            }
        }

        /// <summary>Call at the start of OnGUI.</summary>
        public static void AplicarEscala() => GUI.matrix = Matrix4x4.Scale(new Vector3(Escala, Escala, 1f));

        /// <summary>Virtual rectangle to real GUI pixels (origin top-left).</summary>
        public static Rect APantalla(Rect rectVirtual) =>
            new Rect(rectVirtual.x * Escala, rectVirtual.y * Escala, rectVirtual.width * Escala, rectVirtual.height * Escala);

        /// <summary>World point to virtual GUI coordinates (origin top-left).</summary>
        public static Vector2 MundoAVirtual(Camera camara, Vector3 mundo)
        {
            var pantalla = camara.WorldToScreenPoint(mundo);
            return new Vector2(pantalla.x, Screen.height - pantalla.y) / Escala;
        }

        /// <summary>Draws a solid colored rectangle using a cached white texture.</summary>
        public static void DibujarRectSolido(Rect rect, Color color)
        {
            AsegurarEstilos();
            var anterior = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, _texturaBlanca);
            GUI.color = anterior;
        }

        /// <summary>Draws a crisp bordered flat rectangle.</summary>
        public static void DibujarMarco(Rect rect, Color relleno, Color borde, float grosor = 1f)
        {
            DibujarRectSolido(rect, borde);
            var interior = new Rect(
                rect.x + grosor,
                rect.y + grosor,
                Mathf.Max(0f, rect.width - (2f * grosor)),
                Mathf.Max(0f, rect.height - (2f * grosor)));
            DibujarRectSolido(interior, relleno);
        }

        /// <summary>Draws a dark-track progress bar with a crisp border and colored fill.</summary>
        public static void DibujarBarraProgreso(Rect rect, float fraccion, Color colorRelleno)
        {
            DibujarMarco(rect, ColorFondoBarraProgreso, ColorBordeSuave, 1f);
            var anchoInterno = Mathf.Max(0f, rect.width - 2f) * Mathf.Clamp01(fraccion);
            if (anchoInterno > 0.5f)
            {
                DibujarRectSolido(new Rect(rect.x + 1f, rect.y + 1f, anchoInterno, Mathf.Max(0f, rect.height - 2f)), colorRelleno);
            }
        }

        /// <summary>Draws a colored text label without permanently altering GUI.contentColor.</summary>
        public static void DibujarEtiquetaConColor(Rect rect, string texto, GUIStyle estilo, Color color)
        {
            var anterior = GUI.contentColor;
            GUI.contentColor = color;
            GUI.Label(rect, texto, estilo);
            GUI.contentColor = anterior;
        }

        private static void AsegurarEstilos()
        {
            // Rebuild all styles if textures were cleared after a domain reload.
            if (_texturaBlanca != null && _caja != null)
            {
                return;
            }

            _texturaBlanca = CrearTexturaSolida(Color.white);
            _texturaCaja = CrearTexturaConBorde(ColorPanel, ColorBorde);
            _texturaBarra = CrearTexturaConBorde(ColorBarra, ColorBordeSuave);
            _texturaPildora = CrearTexturaConBorde(ColorPanelInterno, ColorBordeSuave);
            _texturaPildoraDestacada = CrearTexturaConBorde(new Color(26f / 255f, 54f / 255f, 39f / 255f, 0.98f), ColorBordeEsmeralda);
            _texturaChip = CrearTexturaConBorde(ColorChipRelleno, ColorChipBorde);
            _texturaToastRechazo = CrearTexturaConBorde(ColorToastFondo, ColorToastBorde);

            _texturaBotonNormal = CrearTexturaConBorde(ColorBotonNormal, ColorBotonBorde);
            _texturaBotonHover = CrearTexturaConBorde(ColorBotonHover, ColorBordeEsmeralda);
            _texturaBotonActivo = CrearTexturaConBorde(ColorBotonActivo, ColorBorde);

            _texturaPrimarioNormal = CrearTexturaConBorde(ColorPrimarioNormal, ColorBordeEsmeralda);
            _texturaPrimarioHover = CrearTexturaConBorde(ColorPrimarioHover, ColorEsmeralda);
            _texturaPrimarioActivo = CrearTexturaConBorde(ColorPrimarioActivo, ColorBordeEsmeralda);

            _texturaTerracotaNormal = CrearTexturaConBorde(ColorTerracotaNormal, ColorTerracotaBorde);
            _texturaTerracotaHover = CrearTexturaConBorde(ColorTerracotaHover, ColorCoral);
            _texturaTerracotaActivo = CrearTexturaConBorde(ColorTerracotaActivo, ColorTerracotaBorde);

            var fuente = GUI.skin.font;

            // Construct GUIStyles from scratch so Unity's built-in skin scaledBackgrounds never override textures on HiDPI displays.
            _caja = CrearContenedor(_texturaCaja, new RectOffset(10, 10, 8, 8));
            _barra = CrearContenedor(_texturaBarra, new RectOffset(0, 0, 0, 0));
            _pildora = CrearContenedor(_texturaPildora, new RectOffset(8, 8, 4, 4));
            _pildoraDestacada = CrearContenedor(_texturaPildoraDestacada, new RectOffset(8, 8, 4, 4));

            _texto = CrearTexto(fuente, TamanoTexto, FontStyle.Normal, TextAnchor.UpperLeft, ColorTextoPrimario, true);
            _textoChico = CrearTexto(fuente, TamanoTextoChico, FontStyle.Normal, TextAnchor.UpperLeft, ColorTextoPrimario, true);
            _textoSecundario = CrearTexto(fuente, TamanoTextoChico, FontStyle.Normal, TextAnchor.MiddleLeft, ColorTextoSecundario, false);
            _etiquetaAcento = CrearTexto(fuente, 12, FontStyle.Bold, TextAnchor.MiddleLeft, ColorTextoAcento, false);
            _titulo = CrearTexto(fuente, TamanoTitulo, FontStyle.Bold, TextAnchor.MiddleLeft, ColorTextoPrimario, false);

            _chip = new GUIStyle
            {
                font = fuente,
                fontSize = TamanoChip,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                border = new RectOffset(2, 2, 2, 2),
                padding = new RectOffset(4, 4, 2, 2),
                clipping = TextClipping.Clip,
            };
            _chip.normal.background = _texturaChip;
            _chip.normal.textColor = ColorTextoPrimario;

            _boton = CrearBoton(fuente, _texturaBotonNormal, _texturaBotonHover, _texturaBotonActivo, ColorTextoPrimario, 14, new RectOffset(10, 10, 5, 5));
            _botonPrimario = CrearBoton(fuente, _texturaPrimarioNormal, _texturaPrimarioHover, _texturaPrimarioActivo, ColorTextoPrimario, 14, new RectOffset(10, 10, 5, 5));
            _botonTerracota = CrearBoton(fuente, _texturaTerracotaNormal, _texturaTerracotaHover, _texturaTerracotaActivo, ColorTextoPrimario, 14, new RectOffset(10, 10, 5, 5));
            _botonCompacto = CrearBoton(fuente, _texturaBotonNormal, _texturaBotonHover, _texturaBotonActivo, ColorTextoPrimario, 13, new RectOffset(8, 8, 4, 4));
            _botonCompactoActivo = CrearBoton(fuente, _texturaPrimarioNormal, _texturaPrimarioHover, _texturaPrimarioActivo, ColorTextoPrimario, 13, new RectOffset(8, 8, 4, 4));
            _botonCompactoAlerta = CrearBoton(fuente, _texturaTerracotaNormal, _texturaTerracotaHover, _texturaTerracotaActivo, ColorTextoPrimario, 13, new RectOffset(8, 8, 4, 4));

            _toastRechazo = new GUIStyle
            {
                font = fuente,
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                border = new RectOffset(2, 2, 2, 2),
                padding = new RectOffset(14, 14, 6, 6),
            };
            _toastRechazo.normal.background = _texturaToastRechazo;
            _toastRechazo.normal.textColor = new Color(252f / 255f, 232f / 255f, 229f / 255f, 1f);

            _tooltipTitulo = CrearTexto(fuente, 14, FontStyle.Bold, TextAnchor.UpperLeft, ColorTextoAcento, true);
            _tooltipCuerpo = CrearTexto(fuente, 12, FontStyle.Normal, TextAnchor.UpperLeft, ColorTextoPrimario, true);
        }

        private static Texture2D CrearTexturaSolida(Color color)
        {
            var textura = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            textura.SetPixel(0, 0, color);
            textura.Apply();
            return textura;
        }

        // 6x6 texture with a crisp 1px border so 9-slice GUIStyle borders stay razor sharp at any size.
        private static Texture2D CrearTexturaConBorde(Color relleno, Color borde)
        {
            const int lado = 6;
            var textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            var pixeles = new Color[lado * lado];
            for (var y = 0; y < lado; y++)
            {
                for (var x = 0; x < lado; x++)
                {
                    var esBorde = x == 0 || y == 0 || x == lado - 1 || y == lado - 1;
                    pixeles[(y * lado) + x] = esBorde ? borde : relleno;
                }
            }

            textura.SetPixels(pixeles);
            textura.Apply();
            return textura;
        }

        private static GUIStyle CrearContenedor(Texture2D textura, RectOffset relleno)
        {
            var estilo = new GUIStyle
            {
                border = new RectOffset(2, 2, 2, 2),
                padding = relleno,
            };
            estilo.normal.background = textura;
            estilo.normal.textColor = ColorTextoPrimario;
            return estilo;
        }

        private static GUIStyle CrearTexto(Font fuente, int tamano, FontStyle estiloFuente, TextAnchor alineacion, Color color, bool ajustarLinea)
        {
            var estilo = new GUIStyle
            {
                font = fuente,
                fontSize = tamano,
                fontStyle = estiloFuente,
                alignment = alineacion,
                wordWrap = ajustarLinea,
            };
            estilo.normal.textColor = color;
            return estilo;
        }

        private static GUIStyle CrearBoton(Font fuente, Texture2D normal, Texture2D hover, Texture2D activo, Color texto, int tamano, RectOffset relleno)
        {
            var estilo = new GUIStyle
            {
                font = fuente,
                fontSize = tamano,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                border = new RectOffset(2, 2, 2, 2),
                padding = relleno,
                wordWrap = false,
            };
            estilo.normal.background = normal;
            estilo.normal.textColor = texto;
            estilo.hover.background = hover;
            estilo.hover.textColor = texto;
            estilo.active.background = activo;
            estilo.active.textColor = texto;
            estilo.focused.background = hover;
            estilo.focused.textColor = texto;
            estilo.onNormal.background = normal;
            estilo.onNormal.textColor = texto;
            estilo.onHover.background = hover;
            estilo.onHover.textColor = texto;
            estilo.onActive.background = activo;
            estilo.onActive.textColor = texto;
            return estilo;
        }
    }
}
