#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>UT 1688. Outcome of one step of a stress event.</summary>
    public enum AvanceEvento
    {
        /// <summary>Still walking the route.</summary>
        EnCamino,
        /// <summary>Reached the silo and drained it.</summary>
        LlegoAlSilo,
        /// <summary>Neutralized by an irrigation burst before reaching the silo.</summary>
        Neutralizado,
    }

    /// <summary>
    /// UT 1688. A stress event walking a route: applies its effect on each new cell and drains the
    /// silo when it arrives. After arriving it does nothing more.
    /// </summary>
    public sealed class EventoEstres
    {
        /// <summary>Places the event at the route entrance.</summary>
        public EventoEstres(DefinicionEvento definicion, Ruta ruta)
        {
            Definicion = definicion;
            Recorrido = new RecorridoDeRuta(ruta, definicion.Velocidad);
            IntensidadRestante = definicion.Intensidad;
        }

        /// <summary>Kind of event.</summary>
        public DefinicionEvento Definicion { get; }

        /// <summary>Movement along the route (1680).</summary>
        public RecorridoDeRuta Recorrido { get; }

        /// <summary>UT 1751. Event intensity left before neutralization.</summary>
        public int IntensidadRestante { get; private set; }

        /// <summary>True once it has reached the silo.</summary>
        public bool Termino { get; private set; }

        /// <summary>True when irrigation reduced the intensity to zero before arrival.</summary>
        public bool Neutralizado { get; private set; }

        /// <summary>Current route cell used by station coverage checks.</summary>
        public Posicion Posicion => Recorrido.CasillaActual;

        /// <summary>UT 1751. Removes event intensity. Returns true only on the shot that neutralizes it.</summary>
        public bool RecibirRafaga(int potencia)
        {
            if (potencia <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(potencia), "La potencia de riego debe ser mayor que 0.");
            }

            if (Termino || Neutralizado)
            {
                return false;
            }

            IntensidadRestante = Math.Max(0, IntensidadRestante - potencia);
            Neutralizado = IntensidadRestante == 0;
            return Neutralizado;
        }

        /// <summary>Moves the event and applies its effects on the level.</summary>
        public AvanceEvento Avanzar(float segundos, Nivel nivel)
        {
            if (Neutralizado)
            {
                return AvanceEvento.Neutralizado;
            }

            if (Termino)
            {
                return AvanceEvento.LlegoAlSilo;
            }

            foreach (var casilla in Recorrido.Avanzar(segundos))
            {
                Definicion.Efecto.AlEntrarEnCasilla(casilla, nivel);
            }

            if (!Recorrido.HaLlegado)
            {
                return AvanceEvento.EnCamino;
            }

            if (Neutralizado)
            {
                return AvanceEvento.Neutralizado;
            }

            nivel.Silo.RecibirDanio(Definicion.DanioAlSilo);
            Termino = true;
            return AvanceEvento.LlegoAlSilo;
        }
    }
}
