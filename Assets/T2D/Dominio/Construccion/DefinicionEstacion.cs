#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>UT 1687. Static data of a kind of station (for example, the fixed SBC camera).</summary>
    public sealed class DefinicionEstacion
    {
        /// <summary>Creates the definition. Coverage, integrity and irrigation settings must be valid.</summary>
        public DefinicionEstacion(
            string nombre,
            Costo costo,
            int radioCobertura,
            int integridadMaxima,
            int potenciaRiego = 1,
            float recargaRiegoSegundos = 1.5f,
            int aguaPorRafaga = 2,
            int hidratacionPorRafaga = 15)
        {
            if (radioCobertura <= 0 || integridadMaxima <= 0 ||
                potenciaRiego <= 0 || recargaRiegoSegundos <= 0f ||
                aguaPorRafaga < 0 || hidratacionPorRafaga < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(radioCobertura), $"La estación \"{nombre}\" tiene cobertura, integridad o parámetros de riego inválidos.");
            }

            Nombre = nombre;
            Costo = costo;
            RadioCobertura = radioCobertura;
            IntegridadMaxima = integridadMaxima;
            PotenciaRiego = potenciaRiego;
            RecargaRiegoSegundos = recargaRiegoSegundos;
            AguaPorRafaga = aguaPorRafaga;
            HidratacionPorRafaga = hidratacionPorRafaga;
        }

        /// <summary>Name shown in the build panel.</summary>
        public string Nombre { get; }

        /// <summary>Price in water and energy.</summary>
        public Costo Costo { get; }

        /// <summary>Coverage radius in cells.</summary>
        public int RadioCobertura { get; }

        /// <summary>UT 1689. Integrity when new.</summary>
        public int IntegridadMaxima { get; }

        /// <summary>UT 1751. Event intensity removed by each irrigation burst.</summary>
        public int PotenciaRiego { get; }

        /// <summary>UT 1751. Seconds between this station's bursts.</summary>
        public float RecargaRiegoSegundos { get; }

        /// <summary>UT 1751. Water credits spent per burst.</summary>
        public int AguaPorRafaga { get; }

        /// <summary>UT 1751. Hydration added to each non-wilted critical seedling per burst.</summary>
        public int HidratacionPorRafaga { get; }
    }
}
