#nullable enable
using System.Collections.Generic;

namespace T2D.Dominio
{
    /// <summary>
    /// Fase 7. Validated waves of a level and the credits granted for launching a wave before its
    /// preparation pause ends. The waves add up to the level's event total.
    /// </summary>
    public sealed class PlanDeOleadas
    {
        private readonly DefinicionDeOleada[] _oleadas;

        private PlanDeOleadas(DefinicionDeOleada[] oleadas, Costo bonificacionPorAdelantar, int totalDeEventos)
        {
            _oleadas = oleadas;
            BonificacionPorAdelantar = bonificacionPorAdelantar;
            TotalDeEventos = totalDeEventos;
        }

        /// <summary>Waves in play order.</summary>
        public IReadOnlyList<DefinicionDeOleada> Oleadas => _oleadas;

        /// <summary>Credits granted when the player skips a preparation pause.</summary>
        public Costo BonificacionPorAdelantar { get; }

        /// <summary>Events across every wave.</summary>
        public int TotalDeEventos { get; }

        /// <summary>
        /// Builds the plan, or explains why it cannot be used: no waves, a missing wave, a pause of
        /// 0 s between waves, or a total that differs from the level's <paramref name="totalDelNivel"/>.
        /// </summary>
        public static Resultado<PlanDeOleadas, string> Crear(
            IReadOnlyList<DefinicionDeOleada?>? oleadas,
            Costo bonificacionPorAdelantar,
            int totalDelNivel)
        {
            if (oleadas == null || oleadas.Count == 0)
            {
                return Resultado<PlanDeOleadas, string>.Fallo("El plan de oleadas no tiene oleadas.");
            }

            var copia = new DefinicionDeOleada[oleadas.Count];
            var total = 0;
            for (var i = 0; i < oleadas.Count; i++)
            {
                var oleada = oleadas[i];
                if (oleada == null)
                {
                    return Resultado<PlanDeOleadas, string>.Fallo($"La oleada {i + 1} está vacía.");
                }

                var esUltima = i == oleadas.Count - 1;
                if (!esUltima && oleada.SegundosDePreparacion <= 0f)
                {
                    return Resultado<PlanDeOleadas, string>.Fallo(
                        $"La oleada {i + 1} necesita una pausa de preparación mayor que 0 s antes de la siguiente (vale {oleada.SegundosDePreparacion}).");
                }

                copia[i] = oleada;
                total += oleada.TotalDeEventos;
            }

            if (total != totalDelNivel)
            {
                return Resultado<PlanDeOleadas, string>.Fallo($"Las oleadas suman {total} eventos, pero el nivel trae {totalDelNivel}.");
            }

            return Resultado<PlanDeOleadas, string>.Exito(new PlanDeOleadas(copia, bonificacionPorAdelantar, total));
        }
    }
}
