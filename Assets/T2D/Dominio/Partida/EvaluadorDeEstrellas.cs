#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>
    /// Computes the 0 to 3 star rating for a match based on final phase, remaining silo water
    /// fraction, and wilted seedling count.
    /// </summary>
    public static class EvaluadorDeEstrellas
    {
        private const float UmbralSiloTresEstrellas = 0.8f;
        private const float UmbralSiloDosEstrellas = 0.5f;
        private const int DenominadorMarchitosDosEstrellas = 4;

        /// <summary>Evaluates the current state of <paramref name="nivel"/> and returns 0 to 3 stars.</summary>
        public static int Calcular(Nivel nivel)
        {
            if (nivel == null)
            {
                throw new ArgumentNullException(nameof(nivel));
            }

            var totalPlantines = 0;
            var plantinesMarchitos = 0;
            foreach (var pasillo in nivel.Pasillos.Pasillos)
            {
                totalPlantines += pasillo.CantidadDePlantines;
                plantinesMarchitos += pasillo.CantidadDeMarchitos;
            }

            return Calcular(nivel.Estado.Fase, nivel.Silo.Fraccion, plantinesMarchitos, totalPlantines);
        }

        /// <summary>
        /// Evaluates the star rating from individual match metrics:
        /// 0 outside victory; 3 at >= 80% silo with 0 wilted; 2 at >= 50% silo with <= 25% wilted;
        /// 1 otherwise on victory.
        /// </summary>
        public static int Calcular(FasePartida fase, float fraccionSilo, int plantinesMarchitos, int totalPlantines)
        {
            if (plantinesMarchitos < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(plantinesMarchitos), "La cantidad de plantines marchitos no puede ser negativa.");
            }

            if (totalPlantines < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalPlantines), "El total de plantines no puede ser negativo.");
            }

            if (fase != FasePartida.Victoria)
            {
                return 0;
            }

            if (fraccionSilo >= UmbralSiloTresEstrellas && plantinesMarchitos == 0)
            {
                return 3;
            }

            if (fraccionSilo >= UmbralSiloDosEstrellas
                && (totalPlantines == 0 || (long)plantinesMarchitos * DenominadorMarchitosDosEstrellas <= totalPlantines))
            {
                return 2;
            }

            return 1;
        }
    }
}
