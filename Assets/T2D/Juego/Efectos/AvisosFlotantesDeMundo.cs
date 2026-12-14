using System.Collections.Generic;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Draws lightweight, color-coded, shadowed floating labels in world space that rise smoothly
    /// and fade out without cluttering the playfield.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida))]
    public sealed class AvisosFlotantesDeMundo : MonoBehaviour, IParteDePartida
    {
        /// <summary>Warm crimson tint used for silo water damage popups.</summary>
        public static readonly Color ColorDanioSilo = new Color(1f, 0.36f, 0.32f, 1f);

        /// <summary>Bright emerald-mint tint used when a stress event is neutralized.</summary>
        public static readonly Color ColorNeutralizado = new Color(0.46f, 0.96f, 0.64f, 1f);

        /// <summary>Warm gold tint used for credit rewards earned when neutralizing stress events.</summary>
        public static readonly Color ColorRecompensa = new Color(1f, 0.84f, 0.34f, 1f);

        /// <summary>Warm amber-coral tint used when spending credits to repair a station.</summary>
        public static readonly Color ColorReparacion = new Color(0.98f, 0.68f, 0.36f, 1f);

        private const int MaxAvisos = 24;
        private const int Profundidad = 5;
        private const float Duracion = 1.25f;
        private const float SubidaVirtual = 48f;
        private const float AnchoEtiqueta = 260f;
        private const float AltoEtiqueta = 26f;
        private const float InicioDesvanecimiento = 0.45f;
        private const float DesplazamientoSombra = 1.5f;
        private const float UmbralCercaniaCuadrada = 0.64f;
        private const float VentanaAgrupacion = 0.3f;

        private readonly List<AvisoActivo> _avisos = new List<AvisoActivo>(MaxAvisos);

        private Partida _partida;
        private ControladorDeFlujo _flujo;
        private GUIStyle _estiloTexto;

        private struct AvisoActivo
        {
            public string Texto;
            public Vector3 PosicionMundo;
            public Color Color;
            public float Edad;
            public float DesplazamientoXVirtual;
            public float DesplazamientoYVirtual;
            public bool UsarTiempoSinEscala;
        }

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            TryGetComponent(out _flujo);
        }

        /// <summary>Queues a floating notice over a world position.</summary>
        public void Mostrar(string texto, Vector3 posicionMundo, Color color, bool usarTiempoSinEscala = false)
        {
            if (string.IsNullOrEmpty(texto))
            {
                return;
            }

            if (_avisos.Count >= MaxAvisos)
            {
                _avisos.RemoveAt(0);
            }

            // Stagger simultaneous popups spawned near the same cell so text stays readable.
            var cercanos = 0;
            for (var i = 0; i < _avisos.Count; i++)
            {
                var aviso = _avisos[i];
                if (aviso.Edad < VentanaAgrupacion && (aviso.PosicionMundo - posicionMundo).sqrMagnitude < UmbralCercaniaCuadrada)
                {
                    cercanos++;
                }
            }

            var signo = cercanos % 2 == 0 ? 1f : -1f;
            var desfaseX = cercanos == 0 ? 0f : signo * Mathf.Min(18f * ((cercanos + 1) / 2), 36f);
            var desfaseY = cercanos * 14f;

            _avisos.Add(new AvisoActivo
            {
                Texto = texto,
                PosicionMundo = posicionMundo,
                Color = color,
                Edad = 0f,
                DesplazamientoXVirtual = desfaseX,
                DesplazamientoYVirtual = desfaseY,
                UsarTiempoSinEscala = usarTiempoSinEscala,
            });
        }

        private void Update()
        {
            for (var i = _avisos.Count - 1; i >= 0; i--)
            {
                var aviso = _avisos[i];
                var dt = aviso.UsarTiempoSinEscala ? Time.unscaledDeltaTime : Time.deltaTime;
                aviso.Edad += dt;
                if (aviso.Edad >= Duracion)
                {
                    _avisos.RemoveAt(i);
                    continue;
                }

                _avisos[i] = aviso;
            }
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint
                || _partida == null
                || _partida.Camara == null
                || _avisos.Count == 0
                || (_flujo != null && _flujo.EstaEnMenuDePausa))
            {
                return;
            }

            GUI.depth = Profundidad;
            EstiloInterfaz.AplicarEscala();
            _estiloTexto ??= CrearEstilo();

            var colorContenidoAnterior = GUI.contentColor;
            for (var i = 0; i < _avisos.Count; i++)
            {
                var aviso = _avisos[i];
                var avance = Mathf.Clamp01(aviso.Edad / Duracion);
                var elevacion = 1f - ((1f - avance) * (1f - avance));
                var alpha = avance <= InicioDesvanecimiento
                    ? 1f
                    : 1f - Mathf.InverseLerp(InicioDesvanecimiento, 1f, avance);

                var punto = EstiloInterfaz.MundoAVirtual(_partida.Camara, aviso.PosicionMundo);
                var x = punto.x + aviso.DesplazamientoXVirtual - (AnchoEtiqueta / 2f);
                var y = punto.y - AltoEtiqueta - aviso.DesplazamientoYVirtual - (SubidaVirtual * elevacion);
                var rect = new Rect(x, y, AnchoEtiqueta, AltoEtiqueta);

                GUI.contentColor = new Color(0.04f, 0.07f, 0.05f, alpha * 0.88f);
                GUI.Label(new Rect(rect.x + DesplazamientoSombra, rect.y + DesplazamientoSombra, rect.width, rect.height), aviso.Texto, _estiloTexto);

                GUI.contentColor = new Color(aviso.Color.r, aviso.Color.g, aviso.Color.b, alpha);
                GUI.Label(rect, aviso.Texto, _estiloTexto);
            }

            GUI.contentColor = colorContenidoAnterior;
        }

        private static GUIStyle CrearEstilo()
        {
            var estilo = new GUIStyle
            {
                font = GUI.skin.font,
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
            };
            estilo.normal.textColor = Color.white;
            return estilo;
        }
    }
}
