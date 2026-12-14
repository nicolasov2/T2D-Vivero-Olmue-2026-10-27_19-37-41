using T2D.Dominio;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1755 (victory) and 1756 (defeat). When the match ends, stops the game and shows a centred
    /// panel with the result and a button that loads the level again from scratch.
    /// </summary>
    [RequireComponent(typeof(Partida), typeof(ZonasDeInterfaz))]
    public sealed class PantallaFinDePartida : MonoBehaviour, IParteDePartida
    {
        private const float Ancho = 360f;
        private const float Alto = 190f;
        private const float Margen = 16f;
        private const float AltoTitulo = 32f;
        private const float AltoLinea = 26f;
        private const float AltoBoton = 40f;
        private const float AnchoBoton = 180f;
        private const int DelanteDeTodo = -10;

        private Partida _partida;
        private ZonasDeInterfaz _zonas;
        private FasePartida _fase = FasePartida.EnCurso;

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
        }

        private void AlTerminar(FasePartida fase)
        {
            _fase = fase;
            Time.timeScale = 0f;
        }

        private void OnGUI()
        {
            if (_partida == null || _fase == FasePartida.EnCurso)
            {
                return;
            }

            // Lower depth draws on top of the other IMGUI panels.
            GUI.depth = DelanteDeTodo;
            EstiloInterfaz.AplicarEscala();
            var panel = new Rect((EstiloInterfaz.AnchoVirtual - Ancho) / 2f, (EstiloInterfaz.AltoReferencia - Alto) / 2f, Ancho, Alto);
            _zonas.Registrar(panel);
            GUI.Box(panel, GUIContent.none, EstiloInterfaz.Caja);
            var estado = _partida.Nivel.Estado;
            var y = panel.y + Margen;
            GUI.Label(new Rect(panel.x + Margen, y, Ancho - (2f * Margen), AltoTitulo), Titulo(_fase), EstiloInterfaz.Titulo);
            y += AltoTitulo;
            GUI.Label(new Rect(panel.x + Margen, y, Ancho - (2f * Margen), AltoLinea), $"Eventos neutralizados: {estado.Neutralizados}", EstiloInterfaz.Texto);
            y += AltoLinea;
            if (_fase == FasePartida.Victoria)
            {
                GUI.Label(new Rect(panel.x + Margen, y, Ancho - (2f * Margen), AltoLinea), $"Agua del silo: {_partida.Nivel.Silo.Agua}", EstiloInterfaz.Texto);
            }

            var boton = new Rect(panel.x + ((Ancho - AnchoBoton) / 2f), panel.yMax - Margen - AltoBoton, AnchoBoton, AltoBoton);
            if (GUI.Button(boton, TextoBoton(_fase), EstiloInterfaz.Boton))
            {
                VolverAEmpezar();
            }
        }

        /// <summary>Title of the panel for a final phase.</summary>
        public static string Titulo(FasePartida fase) => fase switch
        {
            FasePartida.Victoria => "¡Vivero a salvo!",
            FasePartida.Derrota => "El silo se agotó",
            _ => throw new System.ArgumentOutOfRangeException(nameof(fase), fase, "La partida no terminó en esa fase."),
        };

        /// <summary>Text of the button for a final phase.</summary>
        public static string TextoBoton(FasePartida fase) => fase switch
        {
            FasePartida.Victoria => "Jugar de nuevo",
            FasePartida.Derrota => "Reintentar",
            _ => throw new System.ArgumentOutOfRangeException(nameof(fase), fase, "La partida no terminó en esa fase."),
        };

        // Reloading the scene builds a new level: full silo, starting credits, no stations, speed x1.
        private static void VolverAEmpezar()
        {
            ControlDeVelocidad.Restablecer();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
