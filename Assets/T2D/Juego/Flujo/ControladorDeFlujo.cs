using T2D.Dominio;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace T2D.Juego
{
    /// <summary>
    /// Centralizes match flow during gameplay: single Escape key handling (close overlays, cancel
    /// placement, then toggle pause), opaque botanical-dark pause modal, speed restoration on resume,
    /// audio mute sync, level restart and return to the main menu.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida), typeof(ZonasDeInterfaz), typeof(ControladorDeToques))]
    public sealed class ControladorDeFlujo : MonoBehaviour, IParteDePartida
    {
        /// <summary>Scene name of the main menu.</summary>
        public const string NombreEscenaMenuPrincipal = "MenuPrincipal";

        /// <summary>Scene name of the Olmué gameplay level.</summary>
        public const string NombreEscenaNivelOlmue = "Nivel_Olmue";

        private const int ProfundidadModal = -20;
        private const float TamanoIconoMenu = 14f;

        private const float AnchoTarjeta = 404f;
        private const float MargenTarjeta = 28f;
        private const float AnchoBotonModal = 348f;
        private const float AltoBotonModal = 44f;
        private const float SeparacionBotones = 12f;
        private const float AltoPanelAudio = 118f;

        private Partida _partida;
        private ZonasDeInterfaz _zonas;
        private ControladorDeToques _toques;
        private AlertasSonoras _alertas;
        private TemaBotanico _tema;
        private float _velocidadPrevia = 1f;

        /// <summary>True while the pause menu modal is open.</summary>
        public bool EstaEnMenuDePausa { get; private set; }

        private bool SonidoActivo
        {
            get
            {
                var gestor = GestorDeAudio.InstanciaActual;
                if (gestor != null)
                {
                    return !gestor.Configuracion.Silenciado;
                }

                return _alertas != null ? _alertas.SonidoActivo : !AudioListener.pause;
            }
        }

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _zonas = GetComponent<ZonasDeInterfaz>();
            _toques = GetComponent<ControladorDeToques>();
            TryGetComponent(out _alertas);
            EstaEnMenuDePausa = false;
            partida.Nivel.Estado.Cambio += AlCambiarFase;
        }

        private void OnDestroy()
        {
            if (_partida != null && _partida.Nivel != null)
            {
                _partida.Nivel.Estado.Cambio -= AlCambiarFase;
            }

            if (EstaEnMenuDePausa)
            {
                EstaEnMenuDePausa = false;
                ControlDeVelocidad.Restablecer();
            }

            _tema?.Dispose();
            _tema = null;
        }

        /// <summary>Opens the pause modal and stores the current speed to restore on resume.</summary>
        public void AbrirPausa()
        {
            if (EstaEnMenuDePausa || !PartidaEnCurso())
            {
                return;
            }

            _velocidadPrevia = Time.timeScale;
            EstaEnMenuDePausa = true;
            _toques.LimpiarSeleccion();
            Time.timeScale = 0f;
        }

        /// <summary>Closes the pause modal and restores the speed active before pausing.</summary>
        public void Reanudar()
        {
            if (!EstaEnMenuDePausa)
            {
                return;
            }

            EstaEnMenuDePausa = false;
            Time.timeScale = _velocidadPrevia;
        }

        /// <summary>Resets time scale and reloads the current gameplay scene.</summary>
        public void ReiniciarNivel()
        {
            EstaEnMenuDePausa = false;
            ControlDeVelocidad.Restablecer();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>Resets time scale and loads the main menu scene when included in Build Settings.</summary>
        public void VolverAlMenuPrincipal()
        {
            if (!Application.CanStreamedLevelBeLoaded(NombreEscenaMenuPrincipal))
            {
                return;
            }

            EstaEnMenuDePausa = false;
            ControlDeVelocidad.Restablecer();
            SceneManager.LoadScene(NombreEscenaMenuPrincipal);
        }

        /// <summary>Toggles audio state in sync with <see cref="GestorDeAudio"/>, <see cref="AlertasSonoras"/>, and <see cref="AudioListener"/>.</summary>
        public void AlternarSonido()
        {
            var gestor = GestorDeAudio.AsegurarInstancia();
            var nuevoEstadoActivo = !SonidoActivo;
            gestor.EstablecerSilenciado(!nuevoEstadoActivo);
            if (_alertas != null && _alertas.SonidoActivo != nuevoEstadoActivo)
            {
                _alertas.EstablecerSonido(nuevoEstadoActivo);
            }
        }

        private void Update()
        {
            if (!PartidaEnCurso())
            {
                EstaEnMenuDePausa = false;
                return;
            }

            if (!LectorDePuntero.SePresionoEscapeEsteFrame())
            {
                return;
            }

            if (EstaEnMenuDePausa)
            {
                Reanudar();
                return;
            }

            if (TryGetComponent<PanelDeLogros>(out var panelDeLogros) && panelDeLogros.CerrarSiEstaAbierto())
            {
                return;
            }

            // Cancel active build/cell selection first without opening the pause modal on the same frame.
            if (_partida.Selector.Estado is not SinSeleccion)
            {
                _toques.LimpiarSeleccion();
                return;
            }

            AbrirPausa();
        }

        private void OnGUI()
        {
            if (!PartidaEnCurso())
            {
                return;
            }

            EstiloInterfaz.AplicarEscala();
            if (!EstaEnMenuDePausa)
            {
                DibujarBotonMenuEnHud();
                return;
            }

            _tema ??= new TemaBotanico();
            GUI.depth = ProfundidadModal;

            var pantalla = new Rect(0f, 0f, EstiloInterfaz.AnchoVirtual, EstiloInterfaz.AltoReferencia);
            _zonas.Registrar(pantalla);
            _tema.DibujarFondoAtenuado(pantalla);

            var tieneMenuPrincipal = Application.CanStreamedLevelBeLoaded(NombreEscenaMenuPrincipal);
            var altoContenidoBotones = (2f * AltoBotonModal) + SeparacionBotones + 14f + AltoPanelAudio
                + (tieneMenuPrincipal ? 14f + AltoBotonModal : 0f);
            var altoTarjeta = 122f + altoContenidoBotones + MargenTarjeta;
            var tarjeta = new Rect(
                (EstiloInterfaz.AnchoVirtual - AnchoTarjeta) / 2f,
                (EstiloInterfaz.AltoReferencia - altoTarjeta) / 2f,
                AnchoTarjeta,
                altoTarjeta);

            _tema.DibujarTarjeta(tarjeta, _tema.AcentoVerde);

            var xContenido = tarjeta.x + MargenTarjeta;
            var anchoContenido = AnchoTarjeta - (2f * MargenTarjeta);
            var y = tarjeta.y + 24f;

            GUI.Label(new Rect(xContenido, y, anchoContenido, 36f), "Pausa", _tema.TituloModal);
            y += 38f;
            GUI.Label(new Rect(xContenido, y, anchoContenido, 22f), "Presiona Esc para volver a la partida", _tema.Subtitulo);
            y += 34f;
            _tema.DibujarSeparador(xContenido, y, anchoContenido);
            y += 26f;

            var xBoton = tarjeta.x + ((AnchoTarjeta - AnchoBotonModal) / 2f);
            if (GUI.Button(new Rect(xBoton, y, AnchoBotonModal, AltoBotonModal), "Reanudar", _tema.BotonPrimario))
            {
                ReproducirClic();
                Reanudar();
            }

            y += AltoBotonModal + SeparacionBotones;
            if (GUI.Button(new Rect(xBoton, y, AnchoBotonModal, AltoBotonModal), "Reiniciar nivel", _tema.BotonSecundario))
            {
                ReproducirClic();
                ReiniciarNivel();
            }

            y += AltoBotonModal + 14f;
            DibujarPanelAudioEnPausa(new Rect(xBoton, y, AnchoBotonModal, AltoPanelAudio));

            if (tieneMenuPrincipal)
            {
                y += AltoPanelAudio + 14f;
                if (GUI.Button(new Rect(xBoton, y, AnchoBotonModal, AltoBotonModal), "Menú principal", _tema.BotonSecundario))
                {
                    ReproducirClic();
                    VolverAlMenuPrincipal();
                }
            }

            TemaBotanico.ConsumirEventosDeRaton();
        }

        private void DibujarPanelAudioEnPausa(Rect panel)
        {
            _tema.DibujarPanelInterno(panel);

            var gestor = GestorDeAudio.AsegurarInstancia();
            var configuracion = gestor.Configuracion;

            const float rellenoX = 14f;
            var x = panel.x + rellenoX;
            var ancho = panel.width - (2f * rellenoX);
            var y = panel.y + 10f;

            var nuevaMusica = _tema.DibujarControlVolumen(
                new Rect(x, y, ancho, 26f),
                "Música",
                configuracion.VolumenMusica,
                configuracion.Silenciado);
            gestor.EstablecerVolumenMusica(nuevaMusica);

            y += 32f;
            var nuevoSfx = _tema.DibujarControlVolumen(
                new Rect(x, y, ancho, 26f),
                "Efectos",
                configuracion.VolumenSfx,
                configuracion.Silenciado);
            gestor.EstablecerVolumenSfx(nuevoSfx);

            y += 34f;
            var etiquetaSonido = configuracion.Silenciado ? "Activar sonido" : "Silenciar";
            var estiloSonido = configuracion.Silenciado ? _tema.BotonSilenciado : _tema.BotonCompacto;
            if (GUI.Button(new Rect(x, y, ancho, 30f), etiquetaSonido, estiloSonido))
            {
                AlternarSonido();
                if (!gestor.Configuracion.Silenciado)
                {
                    gestor.ReproducirSfx(TipoSfx.ClicUi);
                }
            }
        }

        private void DibujarBotonMenuEnHud()
        {
            // Sits in the right column below the sound toggle, clear of the top bar and map seedlings.
            var separacion = EstiloInterfaz.SeparacionPaneles;
            var anchoColumna = EstiloInterfaz.AnchoColumnaLateral;
            var altoBoton = EstiloInterfaz.AltoBotonDock;
            var y = EstiloInterfaz.AltoBarraSuperior
                + separacion
                + ControlDeVelocidad.Alto
                + separacion
                + altoBoton
                + separacion;
            var boton = new Rect(
                EstiloInterfaz.AnchoVirtual - EstiloInterfaz.MargenLateral - anchoColumna,
                y,
                anchoColumna,
                altoBoton);
            _zonas.Registrar(boton);
            if (GUI.Button(boton, "Menú (Esc)", EstiloInterfaz.BotonCompacto))
            {
                ReproducirClic();
                AbrirPausa();
            }

            GUI.DrawTexture(
                new Rect(boton.x + 12f, boton.y + ((boton.height - TamanoIconoMenu) * 0.5f), TamanoIconoMenu, TamanoIconoMenu),
                IconosInterfaz.Pausa,
                ScaleMode.ScaleToFit);

            TooltipInterfaz.Mostrar(
                boton,
                "Menú de pausa",
                "Abre las opciones de pausa, control de volumen, reinicio y retorno al menú principal (Esc).");
        }

        private static void ReproducirClic() =>
            GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);

        private bool PartidaEnCurso() =>
            _partida != null && _partida.Nivel != null && _partida.Nivel.Estado.Fase == FasePartida.EnCurso;

        private void AlCambiarFase(FasePartida fase)
        {
            if (fase != FasePartida.EnCurso)
            {
                EstaEnMenuDePausa = false;
            }
        }
    }
}
