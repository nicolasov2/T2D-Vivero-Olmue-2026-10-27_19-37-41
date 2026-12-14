#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>Game actions that can advance an achievement.</summary>
    public enum TipoCondicionLogro
    {
        EstacionesConstruidas,
        EventosNeutralizados,
    }

    /// <summary>Progress and unlock state for one achievement in the current match.</summary>
    public sealed class Logro
    {
        public Logro(string identificador, string nombre, string descripcion, TipoCondicionLogro condicion, int objetivo)
        {
            if (string.IsNullOrWhiteSpace(identificador))
            {
                throw new ArgumentException("El identificador del logro es obligatorio.", nameof(identificador));
            }

            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre del logro es obligatorio.", nameof(nombre));
            }

            if (objetivo <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(objetivo), "El objetivo debe ser mayor que 0.");
            }

            Identificador = identificador;
            Nombre = nombre;
            Descripcion = descripcion ?? string.Empty;
            Condicion = condicion;
            Objetivo = objetivo;
        }

        public string Identificador { get; }

        public string Nombre { get; }

        public string Descripcion { get; }

        public TipoCondicionLogro Condicion { get; }

        public int Objetivo { get; }

        public int Progreso { get; private set; }

        public bool Desbloqueado => Progreso >= Objetivo;

        /// <summary>Adds progress and returns true only when this call unlocks the achievement.</summary>
        public bool RegistrarProgreso(int cantidad)
        {
            if (cantidad < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidad), "El progreso no puede ser negativo.");
            }

            if (cantidad == 0 || Desbloqueado)
            {
                return false;
            }

            Progreso = (int)Math.Min(Objetivo, (long)Progreso + cantidad);
            return Desbloqueado;
        }
    }
}
