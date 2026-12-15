#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace T2D.Dominio
{
    /// <summary>UT 1686. A row of palto or citrus seedlings that the player protects. One seedling per cell.</summary>
    public sealed class PasilloDePlantines
    {
        private readonly HashSet<Posicion> _casillas;

        /// <summary>Creates a row covering the given cells.</summary>
        public PasilloDePlantines(Especie especie, IReadOnlyList<Posicion> casillas)
        {
            if (casillas.Count == 0)
            {
                throw new ArgumentException("Un pasillo necesita al menos una casilla.", nameof(casillas));
            }

            Especie = especie;
            Casillas = casillas.ToArray();
            _casillas = new HashSet<Posicion>(casillas);
            Plantines = casillas.Select(casilla => new Plantin(especie, casilla)).ToArray();
            Hidratacion = new HidratacionPromedio(Plantines);
        }

        /// <summary>Species assigned when this row was created; individual seedlings may later differ.</summary>
        public Especie Especie { get; }

        /// <summary>Cells of the row.</summary>
        public IReadOnlyList<Posicion> Casillas { get; }

        /// <summary>Number of seedlings shown in the label.</summary>
        public int CantidadDePlantines => Casillas.Count;

        /// <summary>UT 1691. Seedlings of the row, one per cell and in the same order as <see cref="Casillas"/>.</summary>
        public IReadOnlyList<Plantin> Plantines { get; }

        /// <summary>UT 1690. Average water level of the row.</summary>
        public HidratacionPromedio Hidratacion { get; }

        /// <summary>UT 1691. Seedlings that have wilted.</summary>
        public int CantidadDeMarchitos => Plantines.Count(plantin => plantin.EstaMarchito);

        /// <summary>True when the cell belongs to the row.</summary>
        public bool Contiene(Posicion posicion) => _casillas.Contains(posicion);

        /// <summary>Seedling on the cell; <c>null</c> when it is outside this row.</summary>
        public Plantin? PlantinEn(Posicion posicion) =>
            Plantines.FirstOrDefault(plantin => plantin.Posicion == posicion);

        /// <summary>UT 1690. Lowers the water level of every seedling of the row.</summary>
        public void Deshidratar(int cantidad)
        {
            foreach (var plantin in Plantines)
            {
                plantin.Hidratacion.Deshidratar(cantidad);
            }
        }

        /// <summary>Distance from the closest cell of the row to <paramref name="posicion"/>.</summary>
        public int DistanciaA(Posicion posicion) => Casillas.Min(casilla => casilla.DistanciaA(posicion));
    }
}
