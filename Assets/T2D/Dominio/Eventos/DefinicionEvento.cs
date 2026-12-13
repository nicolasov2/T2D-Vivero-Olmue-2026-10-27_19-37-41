#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>UT 1688. Configuration of a kind of stress event.</summary>
    public sealed class DefinicionEvento
    {
        /// <summary>Creates the definition. Speed must be positive and silo damage not negative.</summary>
        public DefinicionEvento(string nombre, float velocidad, int danioAlSilo, IEfectoDeEvento efecto)
        {
            if (velocidad <= 0f || danioAlSilo < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(velocidad), $"El evento \"{nombre}\" necesita velocidad > 0 y daño al silo >= 0.");
            }

            Nombre = nombre;
            Velocidad = velocidad;
            DanioAlSilo = danioAlSilo;
            Efecto = efecto;
        }

        /// <summary>
        /// UT 1811. First invalid value of an event configuration, explained for the console; empty when
        /// everything is valid. Reach and effect damage are 0 for events without an area effect.
        /// </summary>
        public static string BuscarError(string nombre, float velocidad, int danioAlSilo, int alcance, int danioDelEfecto)
        {
            if (velocidad < 0f) return $"La velocidad de \"{nombre}\" no puede ser negativa (vale {velocidad}).";
            if (velocidad == 0f) return $"La velocidad de \"{nombre}\" debe ser mayor que 0.";
            if (danioAlSilo < 0) return $"El daño al silo de \"{nombre}\" no puede ser negativo (vale {danioAlSilo}).";
            if (alcance < 0) return $"El alcance de \"{nombre}\" no puede ser negativo (vale {alcance}).";
            return danioDelEfecto < 0 ? $"El daño de \"{nombre}\" no puede ser negativo (vale {danioDelEfecto})." : string.Empty;
        }

        /// <summary>Name for logs and the interface.</summary>
        public string Nombre { get; }

        /// <summary>Cells per second.</summary>
        public float Velocidad { get; }

        /// <summary>Water removed from the silo on arrival.</summary>
        public int DanioAlSilo { get; }

        /// <summary>What the event does on every cell it enters.</summary>
        public IEfectoDeEvento Efecto { get; }
    }
}
