using UnityEngine;
using UnityEngine.SceneManagement;

namespace T2D.Juego
{
    /// <summary>
    /// Full-screen styled main menu for Vivero de Olmué: starts the gameplay level, toggles a
    /// concise how-to-play overlay and exits the application cleanly.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ControladorMenuPrincipal : MonoBehaviour
    {
        private const float AnchoTarjetaMenu = 540f;
        private const float AltoTarjetaMenu = 496f;
        private const float AltoPanelAudio = 96f;
        private const float AnchoTarjetaInstrucciones = 660f;
        private const float AltoTarjetaInstrucciones = 524f;
        private const float Margen = 28f;
        private const float AnchoBotonMenu = 300f;
        private const float AltoBoton = 48f;
        private const float SeparacionBotones = 14f;
        private const float AltoSeccionInstrucciones = 76f;

        private static readonly (string Titulo, string Detalle)[] SeccionesInstrucciones =
        {
            (
                "Objetivo",
                "Protege el silo central de agua y mantén sanos los pasillos de paltos y cítricos hasta superar todos los eventos de estrés. Al vencer obtienes de 1 a 3 estrellas."
            ),
            (
                "Eventos de estrés",
                "Olas de calor, vientos fuertes y vectores de deshidratación recorren las rutas dañando el silo, las cámaras y la hidratación de los plantines."
            ),
            (
                "Cámaras SBC",
                "Selecciona una cámara en el panel inferior, elige una casilla edificable y confirma. Cada cámara detecta focos críticos y activa su microaspersor para neutralizar eventos."
            ),
            (
                "Controles",
                "Clic para seleccionar casillas, cámaras o pasillos · Esc para cancelar selección o pausar · Panel derecho para velocidad (Pausa, x1, x2, x3) y sonido."
            ),
        };

        private TemaBotanico _tema;
        private bool _mostrandoInstrucciones;

        private void Start()
        {
            ControlDeVelocidad.Restablecer();
            GestorDeAudio.AsegurarInstancia().AsegurarMusicaEnCurso();
        }

        private void OnDestroy()
        {
            _tema?.Dispose();
            _tema = null;
        }

        private void Update()
        {
            if (_mostrandoInstrucciones && LectorDePuntero.SePresionoEscapeEsteFrame())
            {
                _mostrandoInstrucciones = false;
            }
        }

        private void OnGUI()
        {
            EstiloInterfaz.AplicarEscala();
            _tema ??= new TemaBotanico();

            var pantalla = new Rect(0f, 0f, EstiloInterfaz.AnchoVirtual, EstiloInterfaz.AltoReferencia);
            _tema.DibujarFondoMenu(pantalla);

            if (_mostrandoInstrucciones)
            {
                DibujarPanelInstrucciones();
                return;
            }

            DibujarMenuPrincipal();
        }

        private void DibujarMenuPrincipal()
        {
            var tarjeta = new Rect(
                (EstiloInterfaz.AnchoVirtual - AnchoTarjetaMenu) / 2f,
                (EstiloInterfaz.AltoReferencia - AltoTarjetaMenu) / 2f,
                AnchoTarjetaMenu,
                AltoTarjetaMenu);
            _tema.DibujarTarjeta(tarjeta, _tema.AcentoVerde);

            var xContenido = tarjeta.x + Margen;
            var anchoContenido = AnchoTarjetaMenu - (2f * Margen);

            GUI.Label(new Rect(xContenido, tarjeta.y + 24f, anchoContenido, 20f), "T2D · DEFENSA AGRÍCOLA", _tema.SobreTitulo);
            GUI.Label(new Rect(xContenido, tarjeta.y + 46f, anchoContenido, 46f), "Vivero de Olmué", _tema.TituloGrande);
            GUI.Label(
                new Rect(xContenido, tarjeta.y + 96f, anchoContenido, 44f),
                "Defiende los plantines y protege el silo con cámaras SBC",
                _tema.Subtitulo);

            _tema.DibujarSeparador(xContenido, tarjeta.y + 154f, anchoContenido);

            var xBoton = tarjeta.x + ((AnchoTarjetaMenu - AnchoBotonMenu) / 2f);
            var y = tarjeta.y + 182f;
            if (GUI.Button(new Rect(xBoton, y, AnchoBotonMenu, AltoBoton), "Jugar", _tema.BotonPrimario))
            {
                ReproducirClic();
                IniciarJuego();
            }

            y += AltoBoton + SeparacionBotones;
            if (GUI.Button(new Rect(xBoton, y, AnchoBotonMenu, AltoBoton), "Cómo jugar", _tema.BotonSecundario))
            {
                ReproducirClic();
                _mostrandoInstrucciones = true;
            }

            y += AltoBoton + SeparacionBotones;
            if (GUI.Button(new Rect(xBoton, y, AnchoBotonMenu, AltoBoton), "Salir", _tema.BotonSecundario))
            {
                ReproducirClic();
                Salir();
            }

            DibujarBarraAudio(new Rect(xContenido, tarjeta.y + 374f, anchoContenido, AltoPanelAudio));
        }

        private void DibujarBarraAudio(Rect panel)
        {
            _tema.DibujarPanelInterno(panel);

            var gestor = GestorDeAudio.AsegurarInstancia();
            var configuracion = gestor.Configuracion;

            const float rellenoX = 14f;
            var x = panel.x + rellenoX;
            var ancho = panel.width - (2f * rellenoX);

            GUI.Label(new Rect(x, panel.y + 8f, 120f, 24f), "Audio", _tema.TituloSeccion);

            const float anchoBotonSilencio = 136f;
            var botonSilencio = new Rect(x + ancho - anchoBotonSilencio, panel.y + 8f, anchoBotonSilencio, 24f);
            var etiquetaSilencio = configuracion.Silenciado ? "Activar sonido" : "Silenciar";
            var estiloSilencio = configuracion.Silenciado ? _tema.BotonSilenciado : _tema.BotonCompacto;
            if (GUI.Button(botonSilencio, etiquetaSilencio, estiloSilencio))
            {
                gestor.AlternarSilencio();
                if (!gestor.Configuracion.Silenciado)
                {
                    gestor.ReproducirSfx(TipoSfx.ClicUi);
                }
            }

            var nuevaMusica = _tema.DibujarControlVolumen(
                new Rect(x, panel.y + 38f, ancho, 24f),
                "Música",
                configuracion.VolumenMusica,
                configuracion.Silenciado);
            gestor.EstablecerVolumenMusica(nuevaMusica);

            var nuevoSfx = _tema.DibujarControlVolumen(
                new Rect(x, panel.y + 66f, ancho, 24f),
                "Efectos",
                configuracion.VolumenSfx,
                configuracion.Silenciado);
            gestor.EstablecerVolumenSfx(nuevoSfx);
        }

        private void DibujarPanelInstrucciones()
        {
            var tarjeta = new Rect(
                (EstiloInterfaz.AnchoVirtual - AnchoTarjetaInstrucciones) / 2f,
                (EstiloInterfaz.AltoReferencia - AltoTarjetaInstrucciones) / 2f,
                AnchoTarjetaInstrucciones,
                AltoTarjetaInstrucciones);
            _tema.DibujarTarjeta(tarjeta, _tema.AcentoVerde);

            var xContenido = tarjeta.x + Margen;
            var anchoContenido = AnchoTarjetaInstrucciones - (2f * Margen);

            GUI.Label(new Rect(xContenido, tarjeta.y + 24f, anchoContenido, 36f), "Cómo jugar", _tema.TituloModal);
            GUI.Label(new Rect(xContenido, tarjeta.y + 62f, anchoContenido, 22f), "Guía rápida para defender el vivero", _tema.Subtitulo);

            var panelInterno = new Rect(xContenido, tarjeta.y + 98f, anchoContenido, 332f);
            _tema.DibujarPanelInterno(panelInterno);

            const float rellenoHorizontal = 18f;
            const float rellenoVertical = 14f;
            var xTexto = panelInterno.x + rellenoHorizontal;
            var anchoTexto = panelInterno.width - (2f * rellenoHorizontal);
            var y = panelInterno.y + rellenoVertical;

            for (var i = 0; i < SeccionesInstrucciones.Length; i++)
            {
                var (titulo, detalle) = SeccionesInstrucciones[i];
                GUI.Label(new Rect(xTexto, y, anchoTexto, 22f), titulo, _tema.TituloSeccion);
                GUI.Label(new Rect(xTexto, y + 22f, anchoTexto, AltoSeccionInstrucciones - 26f), detalle, _tema.TextoInstruccion);
                y += AltoSeccionInstrucciones;
                if (i < SeccionesInstrucciones.Length - 1)
                {
                    _tema.DibujarSeparador(xTexto, y - 4f, anchoTexto);
                }
            }

            const float anchoVolver = 220f;
            var botonVolver = new Rect(
                tarjeta.x + ((AnchoTarjetaInstrucciones - anchoVolver) / 2f),
                tarjeta.y + 448f,
                anchoVolver,
                46f);
            if (GUI.Button(botonVolver, "Volver", _tema.BotonPrimario))
            {
                ReproducirClic();
                _mostrandoInstrucciones = false;
            }
        }

        private static void ReproducirClic() =>
            GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);

        private static void IniciarJuego()
        {
            if (!Application.CanStreamedLevelBeLoaded(ControladorDeFlujo.NombreEscenaNivelOlmue))
            {
                Debug.LogError($"[T2D] No se encontró la escena \"{ControladorDeFlujo.NombreEscenaNivelOlmue}\" en Build Settings.");
                return;
            }

            ControlDeVelocidad.Restablecer();
            SceneManager.LoadScene(ControladorDeFlujo.NombreEscenaNivelOlmue);
        }

        private static void Salir()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
