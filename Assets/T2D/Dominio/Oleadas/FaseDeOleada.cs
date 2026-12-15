namespace T2D.Dominio
{
    /// <summary>Fase 7. Where the wave plan stands.</summary>
    public enum FaseDeOleada
    {
        /// <summary>The current wave is still spawning events.</summary>
        EnOleada,

        /// <summary>Every event of the current wave came; waiting for the active ones to end.</summary>
        Despejando,

        /// <summary>Preparation pause before the next wave.</summary>
        Preparacion,

        /// <summary>The last wave came and was cleared.</summary>
        Completada,
    }
}
