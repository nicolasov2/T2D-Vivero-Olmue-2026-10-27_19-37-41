namespace T2D.Dominio
{
    /// <summary>UT 1755 and 1756. Where a match stands.</summary>
    public enum FasePartida
    {
        /// <summary>Events are still coming or walking and the silo has water.</summary>
        EnCurso,

        /// <summary>Every event already came, none is walking and the silo still has water.</summary>
        Victoria,

        /// <summary>The silo ran dry.</summary>
        Derrota,
    }
}
