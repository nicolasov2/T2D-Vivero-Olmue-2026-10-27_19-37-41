#nullable enable
using System;
using System.Collections.Generic;

namespace T2D.Dominio
{
    /// <summary>Plant species available to the player and their replacement prices.</summary>
    public static class CatalogoDePlantas
    {
        private static readonly IReadOnlyList<Especie> Disponibles =
            Array.AsReadOnly(new[] { Especie.Palto, Especie.Citrico });

        /// <summary>Species currently available in the seed inventory.</summary>
        public static IReadOnlyList<Especie> EspeciesDisponibles => Disponibles;

        /// <summary>Base replacement price, lower than the cost of building a station.</summary>
        public static Costo CostoDeReemplazo(Especie especie) => especie switch
        {
            Especie.Palto => new Costo(30, 20),
            Especie.Citrico => new Costo(20, 15),
            _ => throw new ArgumentOutOfRangeException(nameof(especie), especie, "Especie no disponible."),
        };

        /// <summary>Whether the species can be selected from the current seed inventory.</summary>
        public static bool EstaDisponible(Especie especie) =>
            especie == Especie.Palto || especie == Especie.Citrico;
    }
}
