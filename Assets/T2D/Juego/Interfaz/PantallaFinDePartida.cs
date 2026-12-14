using System;
using T2D.Dominio;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1755 (victory) and 1756 (defeat). When the match ends, pauses the game and displays a full
    /// opaque summary card with star rating, match metrics and replay/main-menu actions.
    /// </summary>
    [RequireComponent(typeof(Partida), typeof(ZonasDeInterfaz))]
    public sealed class PantallaFinDePartida : MonoBehaviour, IParteDePartida
    {
        private const float AnchoTarjeta = 480f;
        private const float AltoTarjeta = 430f;
        private const float Margen = 28f;
        private const float AltoResumen = 172f;
        private const float RellenoVerticalResumen = 10f;
        private const float RellenoHorizontalResumen = 16f;
        private const float AltoFilaResumen = 38f;
        private const float AltoBoton = 48f;
        private const float SeparacionBotones = 16f;
        private const float AnchoEstrella = 56f;
        private const int TotalEstrellas = 3;
        private const int DelanteDeTodo = -20;

        private Partida _partida;
        private ZonasDeInterfaz _zonas;
        private TemaBotanico _tema;
        private FasePartida _fase = FasePartida.EnCurso;
        private ResumenDePartida _resumen;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _zonas = GetComponent<ZonasDeInterfaz>();
            partida.Nivel.Estado.Cambio += AlTerminar;
        }

        private void OnDestroy()
        {
            if (_partida != null && _partida.Nivel != null)
            {
                _partida.Nivel.Estado.Cambio -= AlTerminar;
            }

            _tema?.Dispose();
            _tema = null;
        }

        private void AlTerminar(FasePartida fase)
        {
            _fase = fase;
            _resumen = ResumenDePartida.Desde(_partida.Nivel);
            Time.timeScale = 0f;
        }

        private void OnGUI()
        {
            if (_partida == null || _fase == FasePartida.EnCurso)
            {
                return;
            }

            _resumen ??= ResumenDePartida.Desde(_partida.Nivel);
            _tema ??= new TemaBotanico();

            // Lower depth draws on top of the other IMGUI panels and intercepts events first.
            GUI.depth = DelanteDeTodo;
            EstiloInterfaz.AplicarEscala();

            var pantalla = new Rect(0f, 0f, EstiloInterfaz.AnchoVirtual, EstiloInterfaz.AltoReferencia);
            _zonas.Registrar(pantalla);
            _tema.DibujarFondoAtenuado(pantalla);

            var tarjeta = new Rect(
                (EstiloInterfaz.AnchoVirtual - AnchoTarjeta) / 2f,
                (EstiloInterfaz.AltoReferencia - AltoTarjeta) / 2f,
                AnchoTarjeta,
                AltoTarjeta);
            var texturaAcento = _fase == FasePartida.Victoria ? _tema.AcentoVerde : _tema.AcentoTerracota;
            _tema.DibujarTarjeta(tarjeta, texturaAcento);

            var xContenido = tarjeta.x + Margen;
            var anchoContenido = AnchoTarjeta - (2f * Margen);

            GUI.Label(new Rect(xContenido, tarjeta.y + 22f, anchoContenido, 38f), Titulo(_fase), _tema.TituloModal);
            DibujarEstrellas(tarjeta, _resumen.Estrellas);
            GUI.Label(new Rect(xContenido, tarjeta.y + 114f, anchoContenido, 24f), EtiquetaCalificacion(_resumen.Estrellas), _tema.Subtitulo);

            DibujarResumen(new Rect(xContenido, tarjeta.y + 152f, anchoContenido, AltoResumen), _resumen);
            DibujarBotones(xContenido, tarjeta.y + 354f, anchoContenido);

            TemaBotanico.ConsumirEventosDeRaton();
        }

        /// <summary>Title of the panel for a final phase.</summary>
        public static string Titulo(FasePartida fase) => fase switch
        {
            FasePartida.Victoria => "¡Vivero a salvo!",
            FasePartida.Derrota => "El silo se agotó",
            _ => throw new ArgumentOutOfRangeException(nameof(fase), fase, "La partida no terminó en esa fase."),
        };

        /// <summary>Text of the replay button for a final phase.</summary>
        public static string TextoBoton(FasePartida fase) => fase switch
        {
            FasePartida.Victoria => "Jugar de nuevo",
            FasePartida.Derrota => "Jugar de nuevo",
            _ => throw new ArgumentOutOfRangeException(nameof(fase), fase, "La partida no terminó en esa fase."),
        };

        private void DibujarEstrellas(Rect tarjeta, int estrellas)
        {
            var anchoTotal = AnchoEstrella * TotalEstrellas;
            var xInicial = tarjeta.x + ((tarjeta.width - anchoTotal) / 2f);
            var y = tarjeta.y + 66f;
            for (var i = 0; i < TotalEstrellas; i++)
            {
                var ganada = i < estrellas;
                var simbolo = ganada ? "★" : "☆";
                var estilo = ganada ? _tema.EstrellaDorada : _tema.EstrellaVacia;
                GUI.Label(new Rect(xInicial + (i * AnchoEstrella), y, AnchoEstrella, 46f), simbolo, estilo);
            }
        }

        private void DibujarResumen(Rect panel, ResumenDePartida resumen)
        {
            _tema.DibujarPanelInterno(panel);
            var x = panel.x + RellenoHorizontalResumen;
            var ancho = panel.width - (2f * RellenoHorizontalResumen);
            var y = panel.y + RellenoVerticalResumen;

            DibujarFila(x, y, ancho, "Eventos neutralizados", $"{resumen.EventosNeutralizados} / {resumen.TotalDeEventos}");
            y += AltoFilaResumen;
            _tema.DibujarSeparador(x, y, ancho);

            DibujarFila(x, y, ancho, "Agua del silo", $"{resumen.AguaSilo} / {resumen.CapacidadSilo} ({resumen.PorcentajeSilo} %)");
            y += AltoFilaResumen;
            _tema.DibujarSeparador(x, y, ancho);

            DibujarFila(x, y, ancho, "Plantines sanos", TextoPlantines(resumen));
            y += AltoFilaResumen;
            _tema.DibujarSeparador(x, y, ancho);

            DibujarFila(x, y, ancho, "Cámaras operativas", $"{resumen.EstacionesOperativas} / {resumen.EstacionesInstaladas}");
        }

        private void DibujarFila(float x, float y, float ancho, string etiqueta, string valor)
        {
            var anchoEtiqueta = ancho * 0.52f;
            var anchoValor = ancho - anchoEtiqueta;
            GUI.Label(new Rect(x, y, anchoEtiqueta, AltoFilaResumen), etiqueta, _tema.EtiquetaFila);
            GUI.Label(new Rect(x + anchoEtiqueta, y, anchoValor, AltoFilaResumen), valor, _tema.ValorFila);
        }

        private void DibujarBotones(float x, float y, float ancho)
        {
            var tieneMenuPrincipal = Application.CanStreamedLevelBeLoaded(ControladorDeFlujo.NombreEscenaMenuPrincipal);
            if (!tieneMenuPrincipal)
            {
                const float anchoUnico = 240f;
                var botonUnico = new Rect(x + ((ancho - anchoUnico) / 2f), y, anchoUnico, AltoBoton);
                if (GUI.Button(botonUnico, TextoBoton(_fase), _tema.BotonPrimario))
                {
                    VolverAEmpezar();
                }

                return;
            }

            var anchoBoton = (ancho - SeparacionBotones) / 2f;
            var botonReintentar = new Rect(x, y, anchoBoton, AltoBoton);
            if (GUI.Button(botonReintentar, TextoBoton(_fase), _tema.BotonPrimario))
            {
                VolverAEmpezar();
            }

            var botonMenu = new Rect(x + anchoBoton + SeparacionBotones, y, anchoBoton, AltoBoton);
            if (GUI.Button(botonMenu, "Menú principal", _tema.BotonSecundario))
            {
                IrAlMenuPrincipal();
            }
        }

        private static string EtiquetaCalificacion(int estrellas) => estrellas switch
        {
            3 => "¡Cosecha impecable!",
            2 => "Buena defensa del vivero",
            1 => "Vivero rescatado al límite",
            _ => "Refuerza las cámaras e inténtalo otra vez",
        };

        private static string TextoPlantines(ResumenDePartida resumen)
        {
            if (resumen.PlantinesMarchitos <= 0)
            {
                return $"{resumen.PlantinesVivos} / {resumen.TotalPlantines}";
            }

            var sufijo = resumen.PlantinesMarchitos == 1 ? "marchito" : "marchitos";
            return $"{resumen.PlantinesVivos} / {resumen.TotalPlantines} ({resumen.PlantinesMarchitos} {sufijo})";
        }

        // Reloading the scene builds a new level: full silo, starting credits, no stations, speed x1.
        private static void VolverAEmpezar()
        {
            GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);
            ControlDeVelocidad.Restablecer();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private static void IrAlMenuPrincipal()
        {
            GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);
            ControlDeVelocidad.Restablecer();
            SceneManager.LoadScene(ControladorDeFlujo.NombreEscenaMenuPrincipal);
        }
    }
}
