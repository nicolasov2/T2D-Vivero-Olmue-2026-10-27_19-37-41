#nullable enable
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>Identifier for each gameplay and UI sound effect.</summary>
    public enum TipoSfx
    {
        /// <summary>Warm wooden pop and rising fifth when placing an SBC station.</summary>
        ColocarEstacion,
        /// <summary>Soft descending two-tone chime when dismantling a station.</summary>
        DesmantelarEstacion,
        /// <summary>Bright ascending arpeggio when repairing a damaged station.</summary>
        RepararEstacion,
        /// <summary>Gentle mist burst and water droplet ping during precision irrigation.</summary>
        Riego,
        /// <summary>Sparkling major triad chime when a stress event is neutralized.</summary>
        EventoNeutralizado,
        /// <summary>Deep resonant water-tank thump when the silo takes damage.</summary>
        DanioAlSilo,
        /// <summary>Uplifting warm botanical chord progression on match victory.</summary>
        Victoria,
        /// <summary>Gentle somber minor descent on match defeat.</summary>
        Derrota,
        /// <summary>Subtle soft tick for UI button interactions.</summary>
        ClicUi,
    }

    /// <summary>
    /// Optional ScriptableObject asset allowing authored audio clips (for example from
    /// Assets/T2D/Arte/Audio/) to override any procedurally synthesized clip without code changes.
    /// </summary>
    [CreateAssetMenu(menuName = "T2D/Biblioteca de audio", fileName = "Biblioteca_Audio")]
    public sealed class BibliotecaDeAudioSO : ScriptableObject
    {
        [Header("Música de fondo")]
        [SerializeField] private AudioClip? musicaVivero;

        [Header("Efectos de sonido (opcionales; si están vacíos se sintetizan)")]
        [SerializeField] private AudioClip? colocarEstacion;
        [SerializeField] private AudioClip? desmantelarEstacion;
        [SerializeField] private AudioClip? repararEstacion;
        [SerializeField] private AudioClip? riego;
        [SerializeField] private AudioClip? eventoNeutralizado;
        [SerializeField] private AudioClip? danioAlSilo;
        [SerializeField] private AudioClip? victoria;
        [SerializeField] private AudioClip? derrota;
        [SerializeField] private AudioClip? clicUi;

        /// <summary>Optional custom background loop overriding the procedural botanical music.</summary>
        public AudioClip? MusicaVivero => musicaVivero;

        /// <summary>Returns the optional override clip for a given SFX type, or null to synthesize it.</summary>
        public AudioClip? ObtenerSfx(TipoSfx tipo) => tipo switch
        {
            TipoSfx.ColocarEstacion => colocarEstacion,
            TipoSfx.DesmantelarEstacion => desmantelarEstacion,
            TipoSfx.RepararEstacion => repararEstacion,
            TipoSfx.Riego => riego,
            TipoSfx.EventoNeutralizado => eventoNeutralizado,
            TipoSfx.DanioAlSilo => danioAlSilo,
            TipoSfx.Victoria => victoria,
            TipoSfx.Derrota => derrota,
            TipoSfx.ClicUi => clicUi,
            _ => null,
        };
    }
}
