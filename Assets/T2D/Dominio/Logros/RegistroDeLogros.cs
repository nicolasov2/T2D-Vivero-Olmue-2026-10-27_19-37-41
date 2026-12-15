#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace T2D.Dominio
{
    /// <summary>Catalog and in-match progress for the available achievements.</summary>
    public sealed class RegistroDeLogros
    {
        private readonly List<Logro> _logros = new List<Logro>();
        private readonly HashSet<string> _identificadores = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Raised exactly once when an achievement becomes complete.</summary>
        public event Action<Logro>? LogroDesbloqueado;

        public IReadOnlyList<Logro> Logros => _logros;

        /// <summary>Adds an achievement to the match catalog.</summary>
        public void RegistrarLogro(Logro logro)
        {
            if (logro == null)
            {
                throw new ArgumentNullException(nameof(logro));
            }

            if (!_identificadores.Add(logro.Identificador))
            {
                throw new InvalidOperationException($"Ya existe un logro con identificador '{logro.Identificador}'.");
            }

            _logros.Add(logro);
        }

        /// <summary>Advances every pending achievement that listens for this action.</summary>
        public void VerificarCondiciones(TipoCondicionLogro condicion, int cantidad = 1)
        {
            if (cantidad < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidad), "El progreso no puede ser negativo.");
            }

            if (cantidad == 0)
            {
                return;
            }

            foreach (var logro in _logros.Where(logro => logro.Condicion == condicion))
            {
                if (logro.RegistrarProgreso(cantidad))
                {
                    LogroDesbloqueado?.Invoke(logro);
                }
            }
        }
    }
}
