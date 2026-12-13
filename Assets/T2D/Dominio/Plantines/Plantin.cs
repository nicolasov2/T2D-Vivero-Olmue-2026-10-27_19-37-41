#nullable enable
namespace T2D.Dominio
{
    /// <summary>UT 1691. One seedling on one cell, with its own water level.</summary>
    public sealed class Plantin
    {
        /// <summary>Creates a fully watered seedling.</summary>
        public Plantin(Especie especie, Posicion posicion)
        {
            Especie = especie;
            Posicion = posicion;
        }

        /// <summary>Species of the seedling.</summary>
        public Especie Especie { get; }

        /// <summary>Cell it grows on.</summary>
        public Posicion Posicion { get; }

        /// <summary>Water level of this seedling.</summary>
        public Hidratacion Hidratacion { get; } = new Hidratacion();

        /// <summary>True once the water level reaches 0.</summary>
        public bool EstaMarchito => Hidratacion.Actual == 0;
    }
}
