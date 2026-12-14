#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>
    /// Immutable snapshot of a match's outcome, star rating, events, silo water, seedlings and stations.
    /// </summary>
    public sealed class ResumenDePartida
    {
        private ResumenDePartida(
            FasePartida fase,
            int estrellas,
            int eventosNeutralizados,
            int totalDeEventos,
            int aguaSilo,
            int capacidadSilo,
            int porcentajeSilo,
            int plantinesVivos,
            int plantinesMarchitos,
            int totalPlantines,
            int estacionesInstaladas,
            int estacionesOperativas)
        {
            Fase = fase;
            Estrellas = estrellas;
            EventosNeutralizados = eventosNeutralizados;
            TotalDeEventos = totalDeEventos;
            AguaSilo = aguaSilo;
            CapacidadSilo = capacidadSilo;
            PorcentajeSilo = porcentajeSilo;
            PlantinesVivos = plantinesVivos;
            PlantinesMarchitos = plantinesMarchitos;
            TotalPlantines = totalPlantines;
            EstacionesInstaladas = estacionesInstaladas;
            EstacionesOperativas = estacionesOperativas;
        }

        /// <summary>Phase of the match when the summary was captured.</summary>
        public FasePartida Fase { get; }

        /// <summary>Earned star rating (0 to 3).</summary>
        public int Estrellas { get; }

        /// <summary>Stress events neutralized before reaching the silo.</summary>
        public int EventosNeutralizados { get; }

        /// <summary>Total stress events configured for the level.</summary>
        public int TotalDeEventos { get; }

        /// <summary>Remaining water in the silo.</summary>
        public int AguaSilo { get; }

        /// <summary>Maximum water capacity of the silo.</summary>
        public int CapacidadSilo { get; }

        /// <summary>Remaining silo water rounded to an integer percentage (0 to 100).</summary>
        public int PorcentajeSilo { get; }

        /// <summary>Seedlings still alive (not wilted).</summary>
        public int PlantinesVivos { get; }

        /// <summary>Seedlings that wilted during the match.</summary>
        public int PlantinesMarchitos { get; }

        /// <summary>Total seedlings across every row of the level.</summary>
        public int TotalPlantines { get; }

        /// <summary>Stations currently standing on the map.</summary>
        public int EstacionesInstaladas { get; }

        /// <summary>Standing stations that are still operational.</summary>
        public int EstacionesOperativas { get; }

        /// <summary>Builds a summary snapshot from the current state of <paramref name="nivel"/>.</summary>
        public static ResumenDePartida Desde(Nivel nivel)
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

            var plantinesVivos = totalPlantines - plantinesMarchitos;
            var estrellas = EvaluadorDeEstrellas.Calcular(
                nivel.Estado.Fase,
                nivel.Silo.Fraccion,
                plantinesMarchitos,
                totalPlantines);

            var porcentajeRedondeado = (int)Math.Round(nivel.Silo.Fraccion * 100.0, MidpointRounding.AwayFromZero);
            var porcentajeSilo = Math.Max(0, Math.Min(100, porcentajeRedondeado));

            var estaciones = nivel.Construccion.Estaciones;
            var estacionesOperativas = 0;
            foreach (var estacion in estaciones)
            {
                if (estacion.EstaOperativa)
                {
                    estacionesOperativas++;
                }
            }

            return new ResumenDePartida(
                nivel.Estado.Fase,
                estrellas,
                nivel.Estado.Neutralizados,
                nivel.Estado.TotalDeEventos,
                nivel.Silo.Agua,
                nivel.Silo.Capacidad,
                porcentajeSilo,
                plantinesVivos,
                plantinesMarchitos,
                totalPlantines,
                estaciones.Count,
                estacionesOperativas);
        }
    }
}
