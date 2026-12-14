#nullable enable
using System;
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Persistent audio manager (DontDestroyOnLoad) handling background music looping, throttled
    /// one-shot SFX playback, PlayerPrefs persistence, and optional asset overrides over procedural clips.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GestorDeAudio : MonoBehaviour
    {
        /// <summary>PlayerPrefs key storing normalized music volume.</summary>
        public const string ClaveVolumenMusica = "T2D_VolumenMusica";

        /// <summary>PlayerPrefs key storing normalized SFX volume.</summary>
        public const string ClaveVolumenSfx = "T2D_VolumenSfx";

        /// <summary>PlayerPrefs key storing mute state (1 muted, 0 active).</summary>
        public const string ClaveSilenciado = "T2D_AudioSilenciado";

        private const string RutaBibliotecaRecursos = "T2D/Audio/Biblioteca_Audio";
        private const float IntervaloMinimoRiego = 0.15f;
        private const float TonoRiegoMinimo = 0.94f;
        private const float TonoRiegoMaximo = 1.06f;
        private const float ToleranciaVolumen = 0.0005f;

        private static GestorDeAudio? _instancia;

        private readonly Dictionary<TipoSfx, AudioClip> _clipsSfx = new Dictionary<TipoSfx, AudioClip>();
        private readonly HashSet<AudioClip> _clipsProcedurales = new HashSet<AudioClip>();

        private AudioSource? _canalMusica;
        private AudioSource? _canalSfx;
        private AudioClip? _clipMusica;
        private BibliotecaDeAudioSO? _biblioteca;
        private float _ultimoRiegoEn = float.NegativeInfinity;
        private bool _inicializado;

        /// <summary>Raised whenever music volume, SFX volume, or mute state changes.</summary>
        public event Action? ConfiguracionCambiada;

        /// <summary>Current active singleton instance, or null if not yet created.</summary>
        public static GestorDeAudio? InstanciaActual => _instancia;

        /// <summary>Active immutable audio volume and mute settings.</summary>
        public ConfiguracionDeAudio Configuracion { get; private set; } = ConfiguracionDeAudio.Predeterminada;

        /// <summary>Returns the persistent audio manager, creating it lazily when needed.</summary>
        public static GestorDeAudio AsegurarInstancia()
        {
            if (_instancia != null)
            {
                _instancia.AsegurarInicializacion();
                return _instancia;
            }

            var objeto = new GameObject(nameof(GestorDeAudio));
            DontDestroyOnLoad(objeto);
            var gestor = objeto.AddComponent<GestorDeAudio>();
            gestor.AsegurarInicializacion();
            return gestor;
        }

        /// <summary>Starts the looping ambient track if it is not already playing.</summary>
        public void AsegurarMusicaEnCurso()
        {
            AsegurarInicializacion();
            if (_canalMusica == null || _clipMusica == null)
            {
                return;
            }

            if (_canalMusica.clip != _clipMusica)
            {
                _canalMusica.clip = _clipMusica;
            }

            if (!_canalMusica.isPlaying)
            {
                _canalMusica.Play();
            }
        }

        /// <summary>Updates music volume (clamped to [0, 1]), persists it, and applies effective gain.</summary>
        public void EstablecerVolumenMusica(float volumen)
        {
            AsegurarInicializacion();
            var nueva = Configuracion.ConVolumenMusica(volumen);
            if (Mathf.Abs(nueva.VolumenMusica - Configuracion.VolumenMusica) < ToleranciaVolumen)
            {
                return;
            }

            AplicarYGuardar(nueva);
        }

        /// <summary>Updates SFX volume (clamped to [0, 1]), persists it, and applies effective gain.</summary>
        public void EstablecerVolumenSfx(float volumen)
        {
            AsegurarInicializacion();
            var nueva = Configuracion.ConVolumenSfx(volumen);
            if (Mathf.Abs(nueva.VolumenSfx - Configuracion.VolumenSfx) < ToleranciaVolumen)
            {
                return;
            }

            AplicarYGuardar(nueva);
        }

        /// <summary>Updates global mute state, persists it, and synchronizes AudioListener.</summary>
        public void EstablecerSilenciado(bool silenciado)
        {
            AsegurarInicializacion();
            if (Configuracion.Silenciado == silenciado)
            {
                return;
            }

            AplicarYGuardar(Configuracion.ConSilenciado(silenciado));
            if (!silenciado)
            {
                AsegurarMusicaEnCurso();
            }
        }

        /// <summary>Toggles global mute state.</summary>
        public void AlternarSilencio() => EstablecerSilenciado(!Configuracion.Silenciado);

        /// <summary>Plays a one-shot sound effect, throttling rapid irrigation bursts automatically.</summary>
        public void ReproducirSfx(TipoSfx tipo)
        {
            AsegurarInicializacion();
            if (_canalSfx == null || Configuracion.GananciaSfxEfectiva <= 0f)
            {
                return;
            }

            if (tipo == TipoSfx.Riego)
            {
                var ahora = Time.unscaledTime;
                if (ahora - _ultimoRiegoEn < IntervaloMinimoRiego)
                {
                    return;
                }

                _ultimoRiegoEn = ahora;
                _canalSfx.pitch = UnityEngine.Random.Range(TonoRiegoMinimo, TonoRiegoMaximo);
            }
            else
            {
                _canalSfx.pitch = 1f;
            }

            var clip = ObtenerOCrearClipSfx(tipo);
            _canalSfx.PlayOneShot(clip, 1f);
        }

        /// <summary>Assigns an optional ScriptableObject library to override synthesized clips at runtime.</summary>
        public void ConfigurarBiblioteca(BibliotecaDeAudioSO? biblioteca)
        {
            AsegurarInicializacion();
            _biblioteca = biblioteca;
            RecargarClips();
        }

        private void Awake()
        {
            if (_instancia != null && _instancia != this)
            {
                Destroy(gameObject);
                return;
            }

            _instancia = this;
            DontDestroyOnLoad(gameObject);
            AsegurarInicializacion();
        }

        private void OnApplicationQuit()
        {
            PlayerPrefs.Save();
        }

        private void OnDestroy()
        {
            if (_canalMusica != null)
            {
                _canalMusica.Stop();
                _canalMusica.clip = null;
            }

            LiberarClipsProcedurales();
            _clipsSfx.Clear();
            _clipMusica = null;

            if (_instancia == this)
            {
                _instancia = null;
            }
        }

        private void AsegurarInicializacion()
        {
            if (_inicializado)
            {
                return;
            }

            _inicializado = true;
            _biblioteca ??= Resources.Load<BibliotecaDeAudioSO>(RutaBibliotecaRecursos);

            _canalMusica = gameObject.AddComponent<AudioSource>();
            _canalMusica.playOnAwake = false;
            _canalMusica.loop = true;
            _canalMusica.spatialBlend = 0f;

            _canalSfx = gameObject.AddComponent<AudioSource>();
            _canalSfx.playOnAwake = false;
            _canalSfx.loop = false;
            _canalSfx.spatialBlend = 0f;

            CargarPreferencias();
            RecargarClips();
            AplicarConfiguracion();
        }

        private void CargarPreferencias()
        {
            var volumenMusica = PlayerPrefs.GetFloat(ClaveVolumenMusica, ConfiguracionDeAudio.VolumenMusicaPredeterminado);
            var volumenSfx = PlayerPrefs.GetFloat(ClaveVolumenSfx, ConfiguracionDeAudio.VolumenSfxPredeterminado);
            var silenciado = PlayerPrefs.GetInt(ClaveSilenciado, 0) != 0;
            Configuracion = new ConfiguracionDeAudio(volumenMusica, volumenSfx, silenciado);
        }

        private void GuardarPreferencias()
        {
            PlayerPrefs.SetFloat(ClaveVolumenMusica, Configuracion.VolumenMusica);
            PlayerPrefs.SetFloat(ClaveVolumenSfx, Configuracion.VolumenSfx);
            PlayerPrefs.SetInt(ClaveSilenciado, Configuracion.Silenciado ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void AplicarYGuardar(ConfiguracionDeAudio nueva)
        {
            Configuracion = nueva;
            AplicarConfiguracion();
            GuardarPreferencias();
            ConfiguracionCambiada?.Invoke();
        }

        private void AplicarConfiguracion()
        {
            if (_canalMusica != null)
            {
                _canalMusica.volume = Configuracion.GananciaMusicaEfectiva;
            }

            if (_canalSfx != null)
            {
                _canalSfx.volume = Configuracion.GananciaSfxEfectiva;
            }

            AudioListener.pause = Configuracion.Silenciado;
        }

        private void RecargarClips()
        {
            var estabaSonandoMusica = _canalMusica != null && _canalMusica.isPlaying;
            if (_canalMusica != null)
            {
                _canalMusica.Stop();
                _canalMusica.clip = null;
            }

            LiberarClipsProcedurales();
            _clipsSfx.Clear();

            _clipMusica = ResolverMusica();
            if (_canalMusica != null)
            {
                _canalMusica.clip = _clipMusica;
                if (estabaSonandoMusica && _clipMusica != null)
                {
                    _canalMusica.Play();
                }
            }

            foreach (TipoSfx tipo in Enum.GetValues(typeof(TipoSfx)))
            {
                _clipsSfx[tipo] = ResolverSfx(tipo);
            }
        }

        private AudioClip ObtenerOCrearClipSfx(TipoSfx tipo)
        {
            if (_clipsSfx.TryGetValue(tipo, out var existente) && existente != null)
            {
                return existente;
            }

            var resuelto = ResolverSfx(tipo);
            _clipsSfx[tipo] = resuelto;
            return resuelto;
        }

        private AudioClip ResolverMusica()
        {
            var desdeBiblioteca = _biblioteca != null ? _biblioteca.MusicaVivero : null;
            if (desdeBiblioteca != null)
            {
                return desdeBiblioteca;
            }

            var desdeRecursos = Resources.Load<AudioClip>(SintetizadorDeAudio.RutaRecursosAudio + SintetizadorDeAudio.NombreRecursoMusica);
            if (desdeRecursos != null)
            {
                return desdeRecursos;
            }

            var procedural = SintetizadorDeAudio.CrearMusicaVivero();
            _clipsProcedurales.Add(procedural);
            return procedural;
        }

        private AudioClip ResolverSfx(TipoSfx tipo)
        {
            var desdeBiblioteca = _biblioteca != null ? _biblioteca.ObtenerSfx(tipo) : null;
            if (desdeBiblioteca != null)
            {
                return desdeBiblioteca;
            }

            var desdeRecursos = Resources.Load<AudioClip>(SintetizadorDeAudio.RutaRecursosAudio + SintetizadorDeAudio.NombreRecurso(tipo));
            if (desdeRecursos != null)
            {
                return desdeRecursos;
            }

            var procedural = SintetizadorDeAudio.CrearSfx(tipo);
            _clipsProcedurales.Add(procedural);
            return procedural;
        }

        private void LiberarClipsProcedurales()
        {
            foreach (var clip in _clipsProcedurales)
            {
                if (clip != null)
                {
                    Destroy(clip);
                }
            }

            _clipsProcedurales.Clear();
        }
    }
}
