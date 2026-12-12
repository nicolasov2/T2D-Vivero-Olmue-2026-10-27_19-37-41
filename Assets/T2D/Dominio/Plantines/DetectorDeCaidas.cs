#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace T2D.Dominio
{
    /// <summary>
    /// UT 1708. Watches the hydration of each seedling row and says when it drops by
    /// <see cref="Umbral"/> points or more within <see cref="VentanaSegundos"/>. After an alert, the
    /// same row stays quiet for one more window.
    /// </summary>
    public sealed class DetectorDeCaidas
    {
        /// <summary>Drop in points used when the level does not set one.</summary>
        public const int UmbralPorDefecto = 20;

        /// <summary>Window in seconds used when the level does not set one.</summary>
        public const float VentanaPorDefecto = 5f;

        private readonly Dictionary<PasilloDePlantines, List<(float tiempo, int hidratacion)>> _historial =
            new Dictionary<PasilloDePlantines, List<(float, int)>>();

        private readonly Dictionary<PasilloDePlantines, float> _ultimaAlerta = new Dictionary<PasilloDePlantines, float>();

        /// <summary>Creates a detector; both values must be greater than 0.</summary>
        public DetectorDeCaidas(int umbral, float ventanaSegundos)
        {
            if (umbral <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(umbral), "El umbral de la alerta debe ser mayor que 0.");
            }

            if (ventanaSegundos <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(ventanaSegundos), "La ventana de la alerta debe ser mayor que 0.");
            }

            Umbral = umbral;
            VentanaSegundos = ventanaSegundos;
        }

        /// <summary>Drop in points that raises an alert.</summary>
        public int Umbral { get; }

        /// <summary>Seconds in which the drop must happen, and quiet time after an alert.</summary>
        public float VentanaSegundos { get; }

        /// <summary>Detector with the level values, using the defaults for any value of 0 or less.</summary>
        public static DetectorDeCaidas ConValoresDelNivel(int umbral, float ventanaSegundos) =>
            new DetectorDeCaidas(umbral > 0 ? umbral : UmbralPorDefecto, ventanaSegundos > 0f ? ventanaSegundos : VentanaPorDefecto);

        /// <summary>
        /// Records the row hydration at <paramref name="tiempo"/> seconds and returns true when it
        /// must raise an alert now. Times must not go backwards for the same row.
        /// </summary>
        public bool Observar(PasilloDePlantines pasillo, int hidratacion, float tiempo)
        {
            var muestras = HistorialDe(pasillo);
            muestras.RemoveAll(muestra => tiempo - muestra.tiempo > VentanaSegundos);
            muestras.Add((tiempo, hidratacion));
            var maximo = muestras.Max(muestra => muestra.hidratacion);
            if (maximo - hidratacion < Umbral || EstaEnSilencio(pasillo, tiempo))
            {
                return false;
            }

            _ultimaAlerta[pasillo] = tiempo;
            return true;
        }

        private List<(float tiempo, int hidratacion)> HistorialDe(PasilloDePlantines pasillo)
        {
            if (!_historial.TryGetValue(pasillo, out var muestras))
            {
                muestras = new List<(float, int)>();
                _historial[pasillo] = muestras;
            }

            return muestras;
        }

        private bool EstaEnSilencio(PasilloDePlantines pasillo, float tiempo) =>
            _ultimaAlerta.TryGetValue(pasillo, out var ultima) && tiempo - ultima < VentanaSegundos;
    }
}
