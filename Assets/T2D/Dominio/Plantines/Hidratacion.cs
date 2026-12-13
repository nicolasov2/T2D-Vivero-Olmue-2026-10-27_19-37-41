#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>
    /// UT 1690 and 1691. Water level of a seedling, from 0 (wilted) to <see cref="Maxima"/>.
    /// Once at 0 it only comes back with <see cref="Restablecer"/>.
    /// </summary>
    public sealed class Hidratacion
    {
        /// <summary>Fully watered.</summary>
        public const int Maxima = 100;

        /// <summary>At or below this level a seedling or its row counts as dry and the map warns about it.</summary>
        public const int UmbralSeco = 30;

        /// <summary>Raised when the level changes.</summary>
        public event Action? Cambio;

        /// <summary>Current level; never below 0.</summary>
        public int Actual { get; private set; } = Maxima;

        /// <summary>Level from 0 to 1.</summary>
        public float Fraccion => (float)Actual / Maxima;

        /// <summary>True once the level is at or below <see cref="UmbralSeco"/>.</summary>
        public bool EstaSeca => Actual <= UmbralSeco;

        /// <summary>Lowers the level, stopping at 0. Returns the amount actually removed.</summary>
        public int Deshidratar(int cantidad)
        {
            if (cantidad < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidad), "La deshidratación no puede ser negativa.");
            }

            var descontada = Math.Min(cantidad, Actual);
            Actual -= descontada;
            if (descontada > 0)
            {
                Cambio?.Invoke();
            }

            return descontada;
        }

        /// <summary>UT 1691. Raises the level up to <see cref="Maxima"/>; at 0 it does nothing. Returns the amount actually added.</summary>
        public int Hidratar(int cantidad)
        {
            if (cantidad < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidad), "La hidratación no puede ser negativa.");
            }

            var agregada = Actual == 0 ? 0 : Math.Min(cantidad, Maxima - Actual);
            Actual += agregada;
            if (agregada > 0)
            {
                Cambio?.Invoke();
            }

            return agregada;
        }

        /// <summary>UT 1691. Back to <see cref="Maxima"/>, even from 0. Used when a seedling is replaced (1693).</summary>
        public void Restablecer()
        {
            if (Actual == Maxima)
            {
                return;
            }

            Actual = Maxima;
            Cambio?.Invoke();
        }
    }
}
