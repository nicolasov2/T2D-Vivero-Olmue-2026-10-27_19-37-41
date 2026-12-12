#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>
    /// UT 1755 (with the end of the match that was planned for 1754, which stayed out of the sprint).
    /// Counts the events of the level and decides whether the match is still on, won or lost.
    /// Lost as soon as the silo runs dry; won once every event came, none is walking and the silo
    /// still has water.
    /// </summary>
    public sealed class EstadoDePartida
    {
        private readonly Silo _silo;

        /// <summary>Starts a match with a fixed number of events.</summary>
        public EstadoDePartida(int totalDeEventos, Silo silo)
        {
            if (totalDeEventos <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalDeEventos), "La cantidad de eventos del nivel debe ser mayor que 0.");
            }

            TotalDeEventos = totalDeEventos;
            _silo = silo ?? throw new ArgumentNullException(nameof(silo));
            _silo.Agotado += AlAgotarseElSilo;
        }

        /// <summary>Raised once, when the match reaches its final phase.</summary>
        public event Action<FasePartida>? Cambio;

        /// <summary>Events the level brings in total.</summary>
        public int TotalDeEventos { get; }

        /// <summary>Current phase.</summary>
        public FasePartida Fase { get; private set; } = FasePartida.EnCurso;

        /// <summary>Events that already came.</summary>
        public int Aparecidos { get; private set; }

        /// <summary>Events walking right now.</summary>
        public int Activos { get; private set; }

        /// <summary>Events stopped before reaching the silo.</summary>
        public int Neutralizados { get; private set; }

        /// <summary>Events still to come.</summary>
        public int Restantes => TotalDeEventos - Aparecidos;

        /// <summary>True while the match is on and there are events still to come.</summary>
        public bool PuedeAparecer => Fase == FasePartida.EnCurso && Restantes > 0;

        /// <summary>Counts a new event. Calling it when no event may come is a programming error.</summary>
        public void RegistrarAparicion()
        {
            if (!PuedeAparecer)
            {
                throw new InvalidOperationException("No pueden aparecer más eventos en esta partida.");
            }

            Aparecidos++;
            Activos++;
        }

        /// <summary>Counts an event that reached the silo or was neutralized.</summary>
        public void RegistrarFin(bool fueNeutralizado)
        {
            if (Activos == 0)
            {
                throw new InvalidOperationException("No hay eventos en camino que puedan terminar.");
            }

            Activos--;
            if (fueNeutralizado)
            {
                Neutralizados++;
            }

            Evaluar();
        }

        private void AlAgotarseElSilo() => Terminar(FasePartida.Derrota);

        private void Evaluar()
        {
            if (Fase != FasePartida.EnCurso)
            {
                return;
            }

            if (_silo.EstaAgotado)
            {
                Terminar(FasePartida.Derrota);
                return;
            }

            if (Restantes == 0 && Activos == 0)
            {
                Terminar(FasePartida.Victoria);
            }
        }

        private void Terminar(FasePartida fase)
        {
            if (Fase != FasePartida.EnCurso)
            {
                return;
            }

            Fase = fase;
            Cambio?.Invoke(fase);
        }
    }
}
