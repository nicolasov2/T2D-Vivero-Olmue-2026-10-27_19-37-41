#nullable enable
using System;
using System.Collections.Generic;

namespace T2D.Dominio
{
    /// <summary>
    /// Fase 7. Plays a <see cref="PlanDeOleadas"/> as time passes: spawns each wave's events at its
    /// interval, waits until the wave's events end, then counts down the preparation pause before the
    /// next wave. The last wave ends without a pause. Tick it with scaled time so pausing freezes it.
    /// </summary>
    public sealed class PlanificadorDeOleadas
    {
        private float _acumulado;
        private float _preparacionRestante;
        private int _siguienteEnOleada;
        private bool _iniciado;

        /// <summary>Starts before the first wave; the first tick starts it.</summary>
        public PlanificadorDeOleadas(PlanDeOleadas plan) => Plan = plan ?? throw new ArgumentNullException(nameof(plan));

        /// <summary>Raised with the wave index each time a wave starts, the first one included.</summary>
        public event Action<int>? OleadaIniciada;

        /// <summary>Waves being played.</summary>
        public PlanDeOleadas Plan { get; }

        /// <summary>Current phase.</summary>
        public FaseDeOleada Fase { get; private set; } = FaseDeOleada.EnOleada;

        /// <summary>Index of the wave in progress, or of the next one during the preparation pause.</summary>
        public int IndiceDeOleada { get; private set; }

        /// <summary>Wave at <see cref="IndiceDeOleada"/>.</summary>
        public DefinicionDeOleada OleadaActual => Plan.Oleadas[IndiceDeOleada];

        /// <summary>Waves whose events all came and ended.</summary>
        public int OleadasSuperadas { get; private set; }

        /// <summary>True during the preparation pause before a wave.</summary>
        public bool EnPreparacion => Fase == FaseDeOleada.Preparacion;

        /// <summary>True once the last wave came and was cleared.</summary>
        public bool Terminado => Fase == FaseDeOleada.Completada;

        /// <summary>Seconds left in the preparation pause; 0 outside it.</summary>
        public float SegundosDePreparacionRestantes => EnPreparacion ? _preparacionRestante : 0f;

        /// <summary>Full length of the current preparation pause; 0 outside it.</summary>
        public float DuracionDePreparacion { get; private set; }

        /// <summary>Kind of the next event and the seconds until it spawns; false when that is not known yet.</summary>
        public bool TryObtenerProximo(out int tipo, out float segundos)
        {
            var oleada = OleadaActual;
            switch (Fase)
            {
                case FaseDeOleada.EnOleada:
                    tipo = oleada.Secuencia[_siguienteEnOleada];
                    segundos = oleada.Intervalo - _acumulado;
                    return true;
                case FaseDeOleada.Preparacion:
                    tipo = oleada.Secuencia[0];
                    segundos = _preparacionRestante + oleada.Intervalo;
                    return true;
                default:
                    tipo = -1;
                    segundos = 0f;
                    return false;
            }
        }

        /// <summary>
        /// Adds the elapsed scaled time and fills <paramref name="aparecen"/> with the kinds to spawn now.
        /// <paramref name="eventosActivos"/> are the events still walking, which keep a wave from closing.
        /// </summary>
        public void Avanzar(float segundos, int eventosActivos, List<int> aparecen)
        {
            if (segundos < 0f) throw new ArgumentOutOfRangeException(nameof(segundos), "El tiempo no puede ser negativo.");
            if (eventosActivos < 0) throw new ArgumentOutOfRangeException(nameof(eventosActivos), "Los eventos activos no pueden ser negativos.");
            if (aparecen == null) throw new ArgumentNullException(nameof(aparecen));

            aparecen.Clear();
            if (!_iniciado)
            {
                _iniciado = true;
                OleadaIniciada?.Invoke(0);
            }

            switch (Fase)
            {
                case FaseDeOleada.EnOleada:
                    AvanzarOleada(segundos, aparecen);
                    break;
                case FaseDeOleada.Despejando when eventosActivos == 0:
                    CerrarOleada();
                    break;
                case FaseDeOleada.Preparacion:
                    _preparacionRestante -= segundos;
                    if (_preparacionRestante <= 0f)
                    {
                        var sobrante = -_preparacionRestante;
                        IniciarSiguiente();
                        AvanzarOleada(sobrante, aparecen);
                    }

                    break;
            }
        }

        /// <summary>Ends the preparation pause now and returns the bonus to credit, or why it cannot.</summary>
        public Resultado<Costo, string> LanzarSiguienteOleada()
        {
            if (!EnPreparacion)
            {
                return Resultado<Costo, string>.Fallo("No hay una pausa de preparación en curso.");
            }

            IniciarSiguiente();
            return Resultado<Costo, string>.Exito(Plan.BonificacionPorAdelantar);
        }

        private void AvanzarOleada(float segundos, List<int> aparecen)
        {
            var oleada = OleadaActual;
            _acumulado += segundos;
            while (_siguienteEnOleada < oleada.TotalDeEventos && _acumulado >= oleada.Intervalo)
            {
                _acumulado -= oleada.Intervalo;
                aparecen.Add(oleada.Secuencia[_siguienteEnOleada]);
                _siguienteEnOleada++;
            }

            // The events spawned now are not active yet, so clearing is checked from the next tick on.
            if (_siguienteEnOleada >= oleada.TotalDeEventos)
            {
                Fase = FaseDeOleada.Despejando;
                _acumulado = 0f;
            }
        }

        private void CerrarOleada()
        {
            OleadasSuperadas++;
            if (IndiceDeOleada == Plan.Oleadas.Count - 1)
            {
                Fase = FaseDeOleada.Completada;
                return;
            }

            DuracionDePreparacion = OleadaActual.SegundosDePreparacion;
            _preparacionRestante = DuracionDePreparacion;
            IndiceDeOleada++;
            Fase = FaseDeOleada.Preparacion;
        }

        private void IniciarSiguiente()
        {
            Fase = FaseDeOleada.EnOleada;
            _acumulado = 0f;
            _siguienteEnOleada = 0;
            _preparacionRestante = 0f;
            DuracionDePreparacion = 0f;
            OleadaIniciada?.Invoke(IndiceDeOleada);
        }
    }
}
