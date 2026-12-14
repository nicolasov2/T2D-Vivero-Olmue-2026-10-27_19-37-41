#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace T2D.Dominio
{
    /// <summary>One successful irrigation burst and the cells it affected.</summary>
    public sealed class RafagaDeRiego
    {
        internal RafagaDeRiego(
            Estacion estacion,
            Posicion[] casillasAfectadas,
            int eventosImpactados,
            Posicion[]? casillasDeEventos = null,
            Costo recompensaObtenida = default)
        {
            Estacion = estacion;
            CasillasAfectadas = casillasAfectadas;
            EventosImpactados = eventosImpactados;
            CasillasDeEventos = casillasDeEventos ?? Array.Empty<Posicion>();
            RecompensaObtenida = recompensaObtenida;
        }

        /// <summary>Station that launched this burst.</summary>
        public Estacion Estacion { get; }

        /// <summary>Cells where water changed hydration or reduced event intensity.</summary>
        public IReadOnlyList<Posicion> CasillasAfectadas { get; }

        /// <summary>Events whose intensity was reduced by this burst.</summary>
        public int EventosImpactados { get; }

        /// <summary>Cells of stress events whose intensity was reduced by this burst.</summary>
        public IReadOnlyList<Posicion> CasillasDeEventos { get; }

        /// <summary>Total credits awarded by events neutralized during this burst.</summary>
        public Costo RecompensaObtenida { get; }
    }

    /// <summary>UT 1751. Runs independent, water-funded precision irrigation cycles for stations.</summary>
    public sealed class Microaspersor
    {
        private readonly Dictionary<Estacion, float> _segundosParaRafaga = new Dictionary<Estacion, float>();

        /// <summary>Events neutralized by any station since this micro-sprinkler was created.</summary>
        public int EventosNeutralizados { get; private set; }

        /// <summary>
        /// Advances each operating station's independent recharge. A pulse snapshot lets two cameras
        /// due on the same update act independently on the same focus without exceeding max hydration.
        /// </summary>
        public IReadOnlyList<RafagaDeRiego> Avanzar(
            float segundos,
            IEnumerable<PasilloDePlantines> pasillos,
            IEnumerable<Estacion> estaciones,
            IEnumerable<EventoEstres> eventos,
            Creditos creditos)
        {
            if (segundos < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(segundos), "El tiempo no puede ser negativo.");
            }

            var enServicio = estaciones.Where(estacion => estacion.EstaOperativa).ToArray();
            var estacionesEnServicio = new HashSet<Estacion>(enServicio);
            foreach (var estacion in _segundosParaRafaga.Keys.Where(estacion => !estacionesEnServicio.Contains(estacion)).ToArray())
            {
                _segundosParaRafaga.Remove(estacion);
            }

            foreach (var estacion in enServicio)
            {
                if (!_segundosParaRafaga.ContainsKey(estacion))
                {
                    _segundosParaRafaga.Add(estacion, estacion.Definicion.RecargaRiegoSegundos);
                }

                _segundosParaRafaga[estacion] -= segundos;
            }

            var filas = pasillos.ToArray();
            var eventosActivos = eventos.Where(evento => !evento.Termino && !evento.Neutralizado).ToArray();
            var rafagas = new List<RafagaDeRiego>();
            while (enServicio.Any(estacion => _segundosParaRafaga[estacion] <= 0f))
            {
                var debidas = enServicio.Where(estacion => _segundosParaRafaga[estacion] <= 0f).ToArray();
                var focosDelPulso = DetectorDeFocos.Detectar(filas, enServicio)
                    .FocosCriticos
                    .ToArray();

                foreach (var estacion in debidas)
                {
                    var definicion = estacion.Definicion;
                    _segundosParaRafaga[estacion] += definicion.RecargaRiegoSegundos;
                    var focosAlAlcance = focosDelPulso
                        .Where(plantin => EstaAlAlcance(estacion, plantin.Posicion))
                        .ToArray();
                    var eventosAlAlcance = eventosActivos
                        .Where(evento => !evento.Termino && !evento.Neutralizado &&
                            EstaAlAlcance(estacion, evento.Posicion))
                        .ToArray();
                    if (focosAlAlcance.Length == 0 && eventosAlAlcance.Length == 0)
                    {
                        continue;
                    }

                    var pago = creditos.Pagar(new Costo(definicion.AguaPorRafaga, 0));
                    if (!pago.EsExito)
                    {
                        continue;
                    }

                    var casillas = new HashSet<Posicion>();
                    foreach (var plantin in focosAlAlcance)
                    {
                        if (plantin.Hidratacion.Hidratar(definicion.HidratacionPorRafaga) > 0)
                        {
                            casillas.Add(plantin.Posicion);
                        }
                    }

                    var eventosImpactados = 0;
                    var casillasDeEventos = new HashSet<Posicion>();
                    var aguaRecompensa = 0;
                    var energiaRecompensa = 0;
                    foreach (var evento in eventosAlAlcance)
                    {
                        if (evento.RecibirRafaga(definicion.PotenciaRiego))
                        {
                            EventosNeutralizados++;
                            var recompensa = evento.Definicion.RecompensaAlNeutralizar;
                            if (recompensa.Agua > 0 || recompensa.Energia > 0)
                            {
                                creditos.Abonar(recompensa);
                                aguaRecompensa += recompensa.Agua;
                                energiaRecompensa += recompensa.Energia;
                            }
                        }

                        eventosImpactados++;
                        casillas.Add(evento.Posicion);
                        casillasDeEventos.Add(evento.Posicion);
                    }

                    var recompensaObtenida = new Costo(aguaRecompensa, energiaRecompensa);
                    rafagas.Add(new RafagaDeRiego(estacion, casillas.ToArray(), eventosImpactados, casillasDeEventos.ToArray(), recompensaObtenida));
                }
            }

            return rafagas;
        }

        private static bool EstaAlAlcance(Estacion estacion, Posicion posicion) =>
            estacion.Posicion.DistanciaA(posicion) <= estacion.Definicion.RadioCobertura;
    }
}
