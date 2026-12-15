#nullable enable
using System;
using System.Collections.Generic;

namespace T2D.Dominio
{
    /// <summary>
    /// Fase 7. One wave: its events, the seconds between spawns and the preparation pause that follows
    /// it (ignored for the last wave). Events of different kinds alternate in spawn order.
    /// </summary>
    public sealed class DefinicionDeOleada
    {
        private readonly int[] _secuencia;

        /// <summary>Creates the wave. Invalid values are a programming error; check them first with <see cref="BuscarError"/>.</summary>
        public DefinicionDeOleada(string nombre, IReadOnlyList<EntradaDeOleada> entradas, float intervalo, float segundosDePreparacion)
        {
            var error = BuscarError(nombre, entradas, intervalo, segundosDePreparacion);
            if (error.Length > 0)
            {
                throw new ArgumentException(error, nameof(entradas));
            }

            Nombre = nombre ?? string.Empty;
            Intervalo = intervalo;
            SegundosDePreparacion = segundosDePreparacion;
            _secuencia = Intercalar(entradas);
        }

        /// <summary>Themed name shown to the player; may be empty.</summary>
        public string Nombre { get; }

        /// <summary>Seconds between spawns; the first event also waits one interval.</summary>
        public float Intervalo { get; }

        /// <summary>Preparation pause after this wave, before the next one.</summary>
        public float SegundosDePreparacion { get; }

        /// <summary>Events the wave brings.</summary>
        public int TotalDeEventos => _secuencia.Length;

        /// <summary>Event kinds in spawn order.</summary>
        public IReadOnlyList<int> Secuencia => _secuencia;

        /// <summary>First invalid value, explained for the console; empty when the wave can be used.</summary>
        public static string BuscarError(string? nombre, IReadOnlyList<EntradaDeOleada>? entradas, float intervalo, float segundosDePreparacion)
        {
            var etiqueta = string.IsNullOrWhiteSpace(nombre) ? "La oleada" : $"La oleada \"{nombre}\"";
            if (entradas == null || entradas.Count == 0)
            {
                return $"{etiqueta} no tiene eventos.";
            }

            foreach (var entrada in entradas)
            {
                if (entrada.Tipo < 0) return $"{etiqueta} tiene un tipo de evento inválido ({entrada.Tipo}).";
                if (entrada.Cantidad <= 0) return $"{etiqueta} necesita una cantidad mayor que 0 en cada evento (vale {entrada.Cantidad}).";
            }

            if (float.IsNaN(intervalo) || intervalo <= 0f)
            {
                return $"{etiqueta} necesita un intervalo mayor que 0 s (vale {intervalo}).";
            }

            return float.IsNaN(segundosDePreparacion) || segundosDePreparacion < 0f
                ? $"{etiqueta} no puede tener una pausa de preparación negativa (vale {segundosDePreparacion})."
                : string.Empty;
        }

        // Round-robin over the entries so kinds alternate: [A x2, B x1] spawns A, B, A.
        private static int[] Intercalar(IReadOnlyList<EntradaDeOleada> entradas)
        {
            var total = 0;
            var maximo = 0;
            foreach (var entrada in entradas)
            {
                total += entrada.Cantidad;
                maximo = Math.Max(maximo, entrada.Cantidad);
            }

            var secuencia = new int[total];
            var indice = 0;
            for (var ronda = 0; ronda < maximo; ronda++)
            {
                foreach (var entrada in entradas)
                {
                    if (ronda < entrada.Cantidad)
                    {
                        secuencia[indice++] = entrada.Tipo;
                    }
                }
            }

            return secuencia;
        }
    }
}
