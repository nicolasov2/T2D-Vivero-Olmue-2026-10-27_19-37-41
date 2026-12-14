using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1708. Beeps when a seedling row loses a lot of hydration at once and makes its label blink
    /// in red. The sound button of the top bar silences the beep but not the blinking.
    /// </summary>
    [RequireComponent(typeof(Partida), typeof(ZonasDeInterfaz))]
    public sealed class AlertasSonoras : MonoBehaviour, IParteDePartida
    {
        private const float SegundosParpadeando = 2f;
        private const float ParpadeosPorSegundo = 4f;
        private const int Frecuencia = 44100;
        private const float SegundosDelPitido = 0.25f;
        private const float TonoHz = 880f;
        private const float Volumen = 0.4f;
        // The button sits under the speed panel of the right column, clear of the top bar and map.
        private const float TamanoIcono = 16f;

        private readonly Dictionary<PasilloDePlantines, float> _parpadeoHasta = new Dictionary<PasilloDePlantines, float>();
        private Partida _partida;
        private ZonasDeInterfaz _zonas;
        private DetectorDeCaidas _detector;
        private AudioSource _parlante;
        private AudioClip _pitido;
        private GestorDeAudio _gestorAudio;
        private bool _sincronizandoAudio;

        /// <summary>True until the player silences the alerts. Sound is on by default.</summary>
        public bool SonidoActivo { get; private set; } = true;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _zonas = GetComponent<ZonasDeInterfaz>();
            _detector = DetectorDeCaidas.ConValoresDelNivel(partida.Definicion.UmbralDeAlerta, partida.Definicion.VentanaDeAlertaSegundos);
            _parlante = gameObject.AddComponent<AudioSource>();
            _parlante.playOnAwake = false;
            _pitido = CrearPitido();

            _gestorAudio = GestorDeAudio.AsegurarInstancia();
            _gestorAudio.ConfiguracionCambiada += AlCambiarConfiguracionDeAudio;
            SonidoActivo = !_gestorAudio.Configuracion.Silenciado;
            AudioListener.pause = !SonidoActivo;
        }

        private void OnDestroy()
        {
            if (_gestorAudio != null)
            {
                _gestorAudio.ConfiguracionCambiada -= AlCambiarConfiguracionDeAudio;
            }

            if (_pitido != null)
            {
                Destroy(_pitido);
                _pitido = null;
            }
        }

        /// <summary>Updates alert audio state and synchronizes global audio playback.</summary>
        public void EstablecerSonido(bool activo)
        {
            SonidoActivo = activo;
            AudioListener.pause = !activo;
            if (_sincronizandoAudio || _gestorAudio == null)
            {
                return;
            }

            _sincronizandoAudio = true;
            try
            {
                _gestorAudio.EstablecerSilenciado(!activo);
            }
            finally
            {
                _sincronizandoAudio = false;
            }
        }

        private void AlCambiarConfiguracionDeAudio()
        {
            if (_sincronizandoAudio || _gestorAudio == null)
            {
                return;
            }

            _sincronizandoAudio = true;
            try
            {
                var activo = !_gestorAudio.Configuracion.Silenciado;
                SonidoActivo = activo;
                AudioListener.pause = !activo;
            }
            finally
            {
                _sincronizandoAudio = false;
            }
        }

        /// <summary>True while the label of the row must blink.</summary>
        public bool EstaParpadeando(PasilloDePlantines pasillo) =>
            _parpadeoHasta.TryGetValue(pasillo, out var hasta) && Time.time < hasta;

        /// <summary>True on the visible half of each blink.</summary>
        public static bool FaseVisible() => Mathf.FloorToInt(Time.time * ParpadeosPorSegundo * 2f) % 2 == 0;

        private void Update()
        {
            if (_partida == null
                || _partida.Nivel == null
                || _partida.Nivel.Estado.Fase != FasePartida.EnCurso
                || Time.timeScale <= 0f)
            {
                return;
            }

            foreach (var pasillo in _partida.Nivel.Pasillos.Pasillos)
            {
                if (_detector.Observar(pasillo, pasillo.Hidratacion.Actual, Time.time))
                {
                    Alertar(pasillo);
                }
            }
        }

        private void Alertar(PasilloDePlantines pasillo)
        {
            _parpadeoHasta[pasillo] = Time.time + SegundosParpadeando;
            if (!SonidoActivo)
            {
                return;
            }

            var gananciaSfx = _gestorAudio != null ? _gestorAudio.Configuracion.GananciaSfxEfectiva : 1f;
            if (gananciaSfx > 0f)
            {
                _parlante.PlayOneShot(_pitido, Volumen * gananciaSfx);
            }
        }

        private void OnGUI()
        {
            if (_partida == null)
            {
                return;
            }

            EstiloInterfaz.AplicarEscala();
            var anchoBoton = EstiloInterfaz.AnchoColumnaLateral;
            var altoBoton = EstiloInterfaz.AltoBotonDock;
            var boton = new Rect(
                EstiloInterfaz.AnchoVirtual - EstiloInterfaz.MargenLateral - anchoBoton,
                EstiloInterfaz.AltoBarraSuperior + EstiloInterfaz.SeparacionPaneles + ControlDeVelocidad.Alto + EstiloInterfaz.SeparacionPaneles,
                anchoBoton,
                altoBoton);
            _zonas.Registrar(boton);

            var estilo = SonidoActivo ? EstiloInterfaz.BotonCompacto : EstiloInterfaz.BotonCompactoAlerta;
            if (GUI.Button(boton, SonidoActivo ? "Sonido sí" : "Sonido no", estilo))
            {
                EstablecerSonido(!SonidoActivo);
                if (SonidoActivo)
                {
                    GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);
                }
            }

            var icono = SonidoActivo ? IconosInterfaz.SonidoOn : IconosInterfaz.SonidoOff;
            GUI.DrawTexture(
                new Rect(boton.x + 12f, boton.y + ((boton.height - TamanoIcono) * 0.5f), TamanoIcono, TamanoIcono),
                icono,
                ScaleMode.ScaleToFit);

            TooltipInterfaz.Mostrar(
                boton,
                SonidoActivo ? "Audio activado" : "Audio silenciado",
                "Activa o silencia las alertas sonoras de hidratación, los efectos y la música.");
        }

        // Generated in code so no audio file has to be committed (plan D13).
        private static AudioClip CrearPitido()
        {
            var muestras = Mathf.RoundToInt(Frecuencia * SegundosDelPitido);
            var datos = new float[muestras];
            for (var i = 0; i < muestras; i++)
            {
                var envolvente = 1f - ((float)i / muestras);
                datos[i] = Mathf.Sin(2f * Mathf.PI * TonoHz * i / Frecuencia) * envolvente;
            }

            var clip = AudioClip.Create("Alerta", muestras, 1, Frecuencia, false);
            clip.SetData(datos, 0);
            return clip;
        }
    }
}
