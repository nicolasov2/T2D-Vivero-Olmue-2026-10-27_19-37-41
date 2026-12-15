#nullable enable
using System;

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
        public Especie Especie { get; private set; }

        /// <summary>Cell it grows on.</summary>
        public Posicion Posicion { get; }

        /// <summary>Water level of this seedling.</summary>
        public Hidratacion Hidratacion { get; } = new Hidratacion();

        /// <summary>Raised after this seedling is replaced with another species.</summary>
        public event Action<Plantin>? EspecieCambiada;

        /// <summary>UT 1752. Water stress index, from 0 (fully watered) to 100 (wilted).</summary>
        public int IndiceEstresHidrico => Hidratacion.Maxima - Hidratacion.Actual;

        /// <summary>UT 1752. True at the same dry threshold used by the row labels.</summary>
        public bool EsFocoCritico => Hidratacion.EstaSeca;

        /// <summary>True once the water level reaches 0.</summary>
        public bool EstaMarchito => Hidratacion.Actual == 0;

        internal void ReemplazarPor(Especie especie)
        {
            Especie = especie;
            Hidratacion.Restablecer();
            EspecieCambiada?.Invoke(this);
        }
    }
}
