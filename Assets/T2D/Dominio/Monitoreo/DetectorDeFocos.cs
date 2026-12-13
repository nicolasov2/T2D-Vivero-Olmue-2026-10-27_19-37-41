#nullable enable
using System.Collections.Generic;
using System.Linq;

namespace T2D.Dominio
{
    /// <summary>Plant seedlings covered by operating stations and the critical ones among them.</summary>
    public sealed class DeteccionDeFocos
    {
        internal DeteccionDeFocos(Plantin[] cubiertos, Plantin[] focosCriticos)
        {
            PlantinesCubiertos = cubiertos;
            FocosCriticos = focosCriticos;
        }

        /// <summary>Each covered seedling appears once, even when several stations reach it.</summary>
        public IReadOnlyList<Plantin> PlantinesCubiertos { get; }

        /// <summary>Covered seedlings whose hydration is at or below the dry threshold.</summary>
        public IReadOnlyList<Plantin> FocosCriticos { get; }
    }

    /// <summary>UT 1752. Finds stressed seedlings inside the coverage of operating stations.</summary>
    public static class DetectorDeFocos
    {
        /// <summary>
        /// Detects seedlings within an operating station's coverage. Chebyshev distance includes
        /// diagonal cells and uses the same radius as station and event reach.
        /// </summary>
        public static DeteccionDeFocos Detectar(
            IEnumerable<PasilloDePlantines> pasillos,
            IEnumerable<Estacion> estaciones)
        {
            var operativas = estaciones.Where(estacion => estacion.EstaOperativa).ToArray();
            var cubiertos = pasillos
                .SelectMany(pasillo => pasillo.Plantines)
                .Where(plantin => operativas.Any(estacion =>
                    plantin.Posicion.DistanciaA(estacion.Posicion) <= estacion.Definicion.RadioCobertura))
                .ToArray();
            var focosCriticos = cubiertos.Where(plantin => plantin.EsFocoCritico).ToArray();

            return new DeteccionDeFocos(cubiertos, focosCriticos);
        }
    }
}
