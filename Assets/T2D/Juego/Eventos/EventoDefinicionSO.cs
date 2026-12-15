#nullable enable
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1688. Editable data shared by every kind of stress event. Each kind (heat wave, wind,
    /// dehydration) is a subclass that adds its own effect, so each UT owns its own asset type.
    /// </summary>
    public abstract class EventoDefinicionSO : ScriptableObject
    {
        [SerializeField] private string nombre = "Evento de estrés";
        // UT 1811. No [Min]: a negative value must reach BuscarError so the console explains it.
        [Tooltip("Casillas por segundo. Debe ser mayor que 0; si no, la partida no parte.")]
        [SerializeField] private float velocidad = 2f;
        [Tooltip("Agua que pierde el silo. No puede ser negativo; si no, la partida no parte.")]
        [SerializeField] private int danioAlSilo = 10;
        [SerializeField, Min(1)] private int intensidad = 3;
        [SerializeField] private Color color = Color.white;
        [Tooltip("Créditos de agua que otorga al neutralizar el evento. No puede ser negativo; si no, la partida no parte.")]
        [SerializeField] private int recompensaAgua;
        [Tooltip("Créditos de energía que otorga al neutralizar el evento. No puede ser negativo; si no, la partida no parte.")]
        [SerializeField] private int recompensaEnergia;
        [Tooltip("Illustration on the map. Empty: T2DArte/Evento_* for this kind, and the prefab disc tinted with Color if that is missing too.")]
        [SerializeField] private Sprite? spriteVisual = null;

        /// <summary>Name shown to the player.</summary>
        public string Nombre => nombre;

        /// <summary>Tint of the event on the map.</summary>
        public Color Color => color;

        /// <summary>Fase 6. Illustration of the event; null keeps the prefab disc tinted with <see cref="Color"/>.</summary>
        public Sprite? SpriteVisual => spriteVisual != null ? spriteVisual : BibliotecaDeArte.SpriteDeEvento(BibliotecaDeArte.EstiloDe(this));

        /// <summary>Water credits awarded when this event is neutralized.</summary>
        public int RecompensaAgua => recompensaAgua;

        /// <summary>Energy credits awarded when this event is neutralized.</summary>
        public int RecompensaEnergia => recompensaEnergia;

        /// <summary>Reach of the effect in cells; 0 when the event has no area effect.</summary>
        protected virtual int Alcance => 0;

        /// <summary>Damage of the effect per cell entered; 0 when the event has no area effect.</summary>
        protected virtual int DanioDelEfecto => 0;

        /// <summary>UT 1811. First invalid value, explained for the console; empty when the event can be used.</summary>
        public string BuscarError() => DefinicionEvento.BuscarError(
            nombre,
            velocidad,
            danioAlSilo,
            Alcance,
            DanioDelEfecto,
            recompensaAgua,
            recompensaEnergia);

        /// <summary>Builds a fresh domain definition, so edits made during Play apply to the next event.</summary>
        public DefinicionEvento ADefinicion() =>
            new DefinicionEvento(
                nombre,
                velocidad,
                danioAlSilo,
                CrearEfecto(),
                Mathf.Max(1, intensidad),
                new Costo(Mathf.Max(0, recompensaAgua), Mathf.Max(0, recompensaEnergia)));

        /// <summary>What this kind of event does on every cell it enters.</summary>
        protected abstract IEfectoDeEvento CrearEfecto();
    }
}
