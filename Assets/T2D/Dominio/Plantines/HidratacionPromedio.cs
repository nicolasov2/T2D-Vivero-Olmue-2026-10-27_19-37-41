#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace T2D.Dominio
{
    /// <summary>UT 1691. Average water level of the seedlings of a row. Read only: the water belongs to each seedling.</summary>
    public sealed class HidratacionPromedio
    {
        private readonly IReadOnlyList<Plantin> _plantines;

        internal HidratacionPromedio(IReadOnlyList<Plantin> plantines) => _plantines = plantines;

        /// <summary>Average level, rounded up so it is 0 only when every seedling has wilted.</summary>
        public int Actual => (int)Math.Ceiling(_plantines.Average(plantin => plantin.Hidratacion.Actual));

        /// <summary>Average level from 0 to 1.</summary>
        public float Fraccion => (float)Actual / Hidratacion.Maxima;

        /// <summary>True once the average is at or below <see cref="Hidratacion.UmbralSeco"/>.</summary>
        public bool EstaSeca => Actual <= Hidratacion.UmbralSeco;
    }
}
