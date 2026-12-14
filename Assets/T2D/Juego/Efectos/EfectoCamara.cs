using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Adds tactile feedback when the main water silo takes damage: damped trauma camera shake,
    /// a non-blocking red screen-edge vignette flash and a floating water-loss popup above the silo.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida), typeof(VistaMapa))]
    public sealed class EfectoCamara : MonoBehaviour, IParteDePartida
    {
        private const float AmplitudMaxima = 0.22f;
        private const float FrecuenciaSacudida = 28f;
        private const float VelocidadDecaimientoTrauma = 2.4f;
        private const float DuracionFlash = 0.35f;
        private const float AlphaMaximoFlash = 0.28f;
        private const float ElevacionAvisoSilo = 0.55f;
        private const int LadoTexturaFlash = 64;
        private const int ProfundidadFlash = 10;
        private const float SemillaX = 11.37f;
        private const float SemillaY = 47.91f;

        private Partida _partida;
        private VistaMapa _mapa;
        private AvisosFlotantesDeMundo _avisos;
        private Vector3 _posicionBase;
        private float _trauma;
        private float _faseRuido;
        private bool _sacudidaActiva;
        private float _tiempoFlash;
        private Texture2D _texturaFlash;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _mapa = GetComponent<VistaMapa>();
            TryGetComponent(out _avisos);

            if (_partida.Camara != null)
            {
                _posicionBase = _partida.Camara.transform.position;
            }

            _partida.Nivel.Silo.DanioRecibido += AlRecibirDanioSilo;
        }

        /// <summary>Updates the resting camera position after responsive re-framing without breaking an active shake.</summary>
        public void ActualizarPosicionBase(Vector3 nuevaPosicionBase)
        {
            _posicionBase = nuevaPosicionBase;
            if (!_sacudidaActiva && _partida != null && _partida.Camara != null)
            {
                _partida.Camara.transform.position = _posicionBase;
            }
        }

        private void OnDestroy()
        {
            if (_partida != null && _partida.Nivel != null)
            {
                _partida.Nivel.Silo.DanioRecibido -= AlRecibirDanioSilo;
            }

            if (_sacudidaActiva && _partida != null && _partida.Camara != null)
            {
                _partida.Camara.transform.position = _posicionBase;
                _sacudidaActiva = false;
            }

            if (_texturaFlash != null)
            {
                Destroy(_texturaFlash);
                _texturaFlash = null;
            }
        }

        private void AlRecibirDanioSilo(int danio)
        {
            if (danio <= 0)
            {
                return;
            }

            var impacto = Mathf.Clamp(0.45f + (danio / 40f), 0.45f, 0.9f);
            _trauma = Mathf.Clamp01(_trauma + impacto);
            _sacudidaActiva = true;
            _tiempoFlash = DuracionFlash;

            if (_avisos != null && _mapa != null && _partida != null && _partida.Nivel != null)
            {
                var posicionSilo = _mapa.CentroDe(_partida.Nivel.Silo.Posicion) + new Vector3(0f, ElevacionAvisoSilo, 0f);
                _avisos.Mostrar($"-{danio} agua", posicionSilo, AvisosFlotantesDeMundo.ColorDanioSilo, usarTiempoSinEscala: true);
            }
        }

        private void LateUpdate()
        {
            var dt = Time.unscaledDeltaTime;
            if (_tiempoFlash > 0f)
            {
                _tiempoFlash = Mathf.Max(0f, _tiempoFlash - dt);
            }

            if (!_sacudidaActiva || _partida == null || _partida.Camara == null)
            {
                return;
            }

            _trauma = Mathf.Max(0f, _trauma - (VelocidadDecaimientoTrauma * dt));
            if (_trauma <= 0f)
            {
                _partida.Camara.transform.position = _posicionBase;
                _sacudidaActiva = false;
                return;
            }

            _faseRuido += dt * FrecuenciaSacudida;
            var intensidad = _trauma * _trauma;
            var dx = ((Mathf.PerlinNoise(_faseRuido, SemillaX) * 2f) - 1f) * AmplitudMaxima * intensidad;
            var dy = ((Mathf.PerlinNoise(SemillaY, _faseRuido) * 2f) - 1f) * AmplitudMaxima * intensidad;
            _partida.Camara.transform.position = _posicionBase + new Vector3(dx, dy, 0f);
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || _tiempoFlash <= 0f || _partida == null)
            {
                return;
            }

            _texturaFlash ??= CrearTexturaVinietaCarmesi();

            GUI.depth = ProfundidadFlash;
            EstiloInterfaz.AplicarEscala();

            var fraccion = Mathf.Clamp01(_tiempoFlash / DuracionFlash);
            var alpha = AlphaMaximoFlash * Mathf.Pow(fraccion, 1.3f);
            var colorAnterior = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(new Rect(0f, 0f, EstiloInterfaz.AnchoVirtual, EstiloInterfaz.AltoReferencia), _texturaFlash);
            GUI.color = colorAnterior;
        }

        // Builds a crimson edge-accented vignette with a light center wash so hits read immediately without obscuring the board.
        private static Texture2D CrearTexturaVinietaCarmesi()
        {
            var textura = new Texture2D(LadoTexturaFlash, LadoTexturaFlash, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };

            var pixeles = new Color[LadoTexturaFlash * LadoTexturaFlash];
            for (var y = 0; y < LadoTexturaFlash; y++)
            {
                var ny = (((y + 0.5f) / LadoTexturaFlash) * 2f) - 1f;
                for (var x = 0; x < LadoTexturaFlash; x++)
                {
                    var nx = (((x + 0.5f) / LadoTexturaFlash) * 2f) - 1f;
                    var distancia = Mathf.Clamp01(Mathf.Sqrt((nx * nx) + (ny * ny)) / 1.15f);
                    var borde = distancia * distancia;
                    var opacidad = Mathf.Lerp(0.32f, 1f, borde);
                    pixeles[(y * LadoTexturaFlash) + x] = new Color(0.84f, 0.1f, 0.12f, opacidad);
                }
            }

            textura.SetPixels(pixeles);
            textura.Apply();
            return textura;
        }
    }
}
