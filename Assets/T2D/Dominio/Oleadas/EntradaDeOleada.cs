namespace T2D.Dominio
{
    /// <summary>
    /// Fase 7. How many events of one kind a wave brings. The kind is an index into the event kinds
    /// the game layer configured, so the domain stays free of Unity assets.
    /// </summary>
    public readonly struct EntradaDeOleada
    {
        /// <summary>Creates an entry; <see cref="DefinicionDeOleada"/> validates the values.</summary>
        public EntradaDeOleada(int tipo, int cantidad)
        {
            Tipo = tipo;
            Cantidad = cantidad;
        }

        /// <summary>Index of the event kind.</summary>
        public int Tipo { get; }

        /// <summary>Events of this kind in the wave.</summary>
        public int Cantidad { get; }
    }
}
