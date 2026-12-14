using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 7. Wave path of the generator: loads the level's wave plan from Resources, lets the
    /// <see cref="PlanificadorDeOleadas"/> decide when and what spawns, and launches a wave early for
    /// a bonus. Without a valid plan it logs a warning and the fixed-interval loop keeps running.
    /// </summary>
    public sealed partial class GeneradorDeEventos
    {
        private readonly List<EventoDefinicionSO> _tiposDeOleada = new List<EventoDefinicionSO>();
        private readonly List<int> _aparecenEnOleada = new List<int>();
        private PlanificadorDeOleadas _oleadas;

        /// <summary>Wave planner; null when the level plays as a single stream of events.</summary>
        public PlanificadorDeOleadas Oleadas => _oleadas;

        /// <summary>True while the match is on and in a preparation pause between waves.</summary>
        public bool EstaEnPreparacion => PuedeAparecer && OleadasEnCurso && _oleadas.EnPreparacion;

        /// <summary>True while the match is on and every event of the wave came, but some are still walking.</summary>
        public bool EstaDespejandoOleada => PuedeAparecer && OleadasEnCurso && _oleadas.Fase == FaseDeOleada.Despejando;

        // False once the plan is done: any event left (one skipped by a config error) comes from the loop.
        private bool OleadasEnCurso => _oleadas != null && !_oleadas.Terminado;

        /// <summary>"Oleada 2 de 3 · Vientos del Valle" for the wave in progress, or the next one during a pause.</summary>
        public string TituloDeOleada()
        {
            if (_oleadas == null)
            {
                return string.Empty;
            }

            var numero = $"Oleada {_oleadas.IndiceDeOleada + 1} de {_oleadas.Plan.Oleadas.Count}";
            var nombre = _oleadas.OleadaActual.Nombre;
            return string.IsNullOrWhiteSpace(nombre) ? numero : $"{numero} · {nombre}";
        }

        /// <summary>Ends the preparation pause now and credits the plan's bonus; false when there is no pause to skip.</summary>
        public bool LanzarOleadaAhora()
        {
            if (!EstaEnPreparacion)
            {
                return false;
            }

            var resultado = _oleadas.LanzarSiguienteOleada();
            if (!resultado.EsExito)
            {
                return false;
            }

            var bonificacion = resultado.Valor;
            if (bonificacion.Agua > 0 || bonificacion.Energia > 0)
            {
                _partida.Nivel.Creditos.Abonar(bonificacion);
            }

            return true;
        }

        private void PrepararOleadas()
        {
            var plan = Resources.Load<PlanDeOleadasSO>(PlanDeOleadasSO.RutaRecursos);
            if (plan == null)
            {
                Debug.LogWarning(
                    $"[T2D] No se encontró el plan de oleadas en Resources/{PlanDeOleadasSO.RutaRecursos}: los eventos aparecen en un solo flujo cada {intervalo} s.",
                    this);
                return;
            }

            var resultado = plan.ADominio(_partida.Nivel.Estado.TotalDeEventos, _tiposDeOleada);
            if (!resultado.EsExito)
            {
                Debug.LogWarning(
                    $"[T2D] Plan de oleadas \"{plan.name}\" ignorado: {resultado.Error} Los eventos aparecen en un solo flujo cada {intervalo} s.",
                    plan);
                return;
            }

            _oleadas = new PlanificadorDeOleadas(resultado.Valor);
        }

        // True while the planner drives spawning; false hands control to the fixed-interval loop.
        private bool AvanzarOleadas()
        {
            if (!OleadasEnCurso)
            {
                return false;
            }

            _oleadas.Avanzar(Time.deltaTime, _partida.Nivel.Estado.Activos, _aparecenEnOleada);
            foreach (var tipo in _aparecenEnOleada)
            {
                if (!PuedeAparecer)
                {
                    break;
                }

                Aparecer(_tiposDeOleada[tipo]);
            }

            return true;
        }

        private bool TryObtenerProximoDeOleada(out EventoDefinicionSO proximo, out float segundos)
        {
            if (_oleadas.TryObtenerProximo(out var tipo, out segundos))
            {
                proximo = _tiposDeOleada[tipo];
                return true;
            }

            proximo = null;
            return false;
        }
    }
}
