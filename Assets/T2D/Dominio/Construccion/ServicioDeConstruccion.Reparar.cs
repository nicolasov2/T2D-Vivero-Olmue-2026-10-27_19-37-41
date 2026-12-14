#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>Outcome reason when attempting to repair a placed station.</summary>
    public enum ResultadoReparacion
    {
        /// <summary>The station was repaired to full integrity.</summary>
        Reparada,
        /// <summary>The station is not registered on the map.</summary>
        EstacionNoEncontrada,
        /// <summary>The station already has full integrity.</summary>
        IntegridadCompleta,
        /// <summary>Water or energy credits do not cover the repair cost.</summary>
        SinCreditos,
    }

    /// <summary>Player-facing text for each station repair result.</summary>
    public static class TextosDeReparacion
    {
        /// <summary>Message shown in the rejection or confirmation notice.</summary>
        public static string Mensaje(this ResultadoReparacion resultado) => resultado switch
        {
            ResultadoReparacion.Reparada => "Estación reparada",
            ResultadoReparacion.EstacionNoEncontrada => "No se encontró la estación",
            ResultadoReparacion.IntegridadCompleta => "La estación ya tiene integridad completa",
            ResultadoReparacion.SinCreditos => Creditos.MensajeInsuficientes,
            _ => throw new ArgumentOutOfRangeException(nameof(resultado), resultado, "Resultado de reparación sin texto."),
        };
    }

    /// <summary>Station repair: charges a reduced fee and restores integrity to full.</summary>
    public sealed partial class ServicioDeConstruccion
    {
        /// <summary>Raised after a station is repaired, with the cost charged.</summary>
        public event Action<Estacion, Costo>? EstacionReparada;

        /// <summary>Repair cost for a station: one third of water and one quarter of energy, rounded down.</summary>
        public Costo CostoDeReparacion(Estacion estacion)
        {
            if (estacion == null)
            {
                throw new ArgumentNullException(nameof(estacion));
            }

            return new Costo(
                Math.Max(0, estacion.Definicion.Costo.Agua / 3),
                Math.Max(0, estacion.Definicion.Costo.Energia / 4));
        }

        /// <summary>
        /// Repairs a damaged station back to full integrity after verifying registration and credits.
        /// A rejected attempt leaves credits and station integrity unchanged.
        /// </summary>
        public Resultado<Costo, ResultadoReparacion> Reparar(Estacion estacion)
        {
            if (estacion == null || !_estaciones.Contains(estacion))
            {
                return Resultado<Costo, ResultadoReparacion>.Fallo(ResultadoReparacion.EstacionNoEncontrada);
            }

            if (estacion.Integridad.Actual >= estacion.Integridad.Maxima)
            {
                return Resultado<Costo, ResultadoReparacion>.Fallo(ResultadoReparacion.IntegridadCompleta);
            }

            var costo = CostoDeReparacion(estacion);
            if (!_creditos.Alcanza(costo))
            {
                return Resultado<Costo, ResultadoReparacion>.Fallo(ResultadoReparacion.SinCreditos);
            }

            var pago = _creditos.Pagar(costo);
            if (!pago.EsExito)
            {
                return Resultado<Costo, ResultadoReparacion>.Fallo(ResultadoReparacion.SinCreditos);
            }

            estacion.Integridad.RepararPorCompleto();
            EstacionReparada?.Invoke(estacion, costo);
            return Resultado<Costo, ResultadoReparacion>.Exito(costo);
        }
    }
}
