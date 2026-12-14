#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>UT 1688. Configuration of a kind of stress event.</summary>
    public sealed class DefinicionEvento
    {
        /// <summary>Creates the definition. Speed must be positive, damage non-negative and intensity positive.</summary>
        public DefinicionEvento(
            string nombre,
            float velocidad,
            int danioAlSilo,
            IEfectoDeEvento efecto,
            int intensidad = 3,
            Costo recompensaAlNeutralizar = default)
        {
            if (velocidad <= 0f || danioAlSilo < 0 || intensidad <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(velocidad), $"El evento \"{nombre}\" necesita velocidad > 0, daño al silo >= 0 e intensidad > 0.");
            }

            Nombre = nombre;
            Velocidad = velocidad;
            DanioAlSilo = danioAlSilo;
            Efecto = efecto;
            Intensidad = intensidad;
            RecompensaAlNeutralizar = recompensaAlNeutralizar;
        }

        /// <summary>
        /// UT 1811. First invalid value of an event configuration, explained for the console; empty when
        /// everything is valid. Reach and effect damage are 0 for events without an area effect.
        /// </summary>
        public static string BuscarError(
            string nombre,
            float velocidad,
            int danioAlSilo,
            int alcance,
            int danioDelEfecto,
            int recompensaAgua = 0,
            int recompensaEnergia = 0)
        {
            if (velocidad < 0f) return $"La velocidad de \"{nombre}\" no puede ser negativa (vale {velocidad}).";
            if (velocidad == 0f) return $"La velocidad de \"{nombre}\" debe ser mayor que 0.";
            if (danioAlSilo < 0) return $"El daño al silo de \"{nombre}\" no puede ser negativo (vale {danioAlSilo}).";
            if (alcance < 0) return $"El alcance de \"{nombre}\" no puede ser negativo (vale {alcance}).";
            if (danioDelEfecto < 0) return $"El daño de \"{nombre}\" no puede ser negativo (vale {danioDelEfecto}).";
            if (recompensaAgua < 0) return $"La recompensa de agua de \"{nombre}\" no puede ser negativa (vale {recompensaAgua}).";
            return recompensaEnergia < 0 ? $"La recompensa de energía de \"{nombre}\" no puede ser negativa (vale {recompensaEnergia})." : string.Empty;
        }

        /// <summary>Name for logs and the interface.</summary>
        public string Nombre { get; }

        /// <summary>Cells per second.</summary>
        public float Velocidad { get; }

        /// <summary>Water removed from the silo on arrival.</summary>
        public int DanioAlSilo { get; }

        /// <summary>What the event does on every cell it enters.</summary>
        public IEfectoDeEvento Efecto { get; }

        /// <summary>UT 1751. Initial intensity; each irrigation burst removes station power.</summary>
        public int Intensidad { get; }

        /// <summary>Credits awarded when this event is neutralized by precision irrigation.</summary>
        public Costo RecompensaAlNeutralizar { get; }
    }
}
