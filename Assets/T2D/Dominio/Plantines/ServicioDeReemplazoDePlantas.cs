#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>Expected outcome of validating or replacing a seedling.</summary>
    public enum ResultadoDeReemplazo
    {
        Valido,
        CasillaSinPlanta,
        EspecieNoDisponible,
        MismaEspecie,
        CreditosInsuficientes,
        SelectorCerrado,
        SinEspecieElegida,
    }

    /// <summary>Validates, charges and replaces the plant on one occupied seedling cell.</summary>
    public sealed class ServicioDeReemplazoDePlantas
    {
        private readonly RegistroDePasillos _pasillos;
        private readonly Creditos _creditos;

        public ServicioDeReemplazoDePlantas(RegistroDePasillos pasillos, Creditos creditos)
        {
            _pasillos = pasillos ?? throw new ArgumentNullException(nameof(pasillos));
            _creditos = creditos ?? throw new ArgumentNullException(nameof(creditos));
        }

        /// <summary>True only for a cell that currently contains a seedling.</summary>
        public bool PuedeReemplazar(Posicion posicion) => _pasillos.PlantinEn(posicion) != null;

        /// <summary>Checks the target species and balance without changing the level.</summary>
        public ResultadoDeReemplazo Validar(Posicion posicion, Especie nuevaEspecie)
        {
            if (!CatalogoDePlantas.EstaDisponible(nuevaEspecie))
            {
                return ResultadoDeReemplazo.EspecieNoDisponible;
            }

            var plantin = _pasillos.PlantinEn(posicion);
            if (plantin == null)
            {
                return ResultadoDeReemplazo.CasillaSinPlanta;
            }

            if (plantin.Especie == nuevaEspecie)
            {
                return ResultadoDeReemplazo.MismaEspecie;
            }

            return _creditos.Alcanza(CatalogoDePlantas.CostoDeReemplazo(nuevaEspecie))
                ? ResultadoDeReemplazo.Valido
                : ResultadoDeReemplazo.CreditosInsuficientes;
        }

        /// <summary>Charges and replaces the plant; a rejected attempt leaves both unchanged.</summary>
        public Resultado<Plantin, ResultadoDeReemplazo> IntentarReemplazar(Posicion posicion, Especie nuevaEspecie)
        {
            var validacion = Validar(posicion, nuevaEspecie);
            if (validacion != ResultadoDeReemplazo.Valido)
            {
                return Resultado<Plantin, ResultadoDeReemplazo>.Fallo(validacion);
            }

            var plantin = _pasillos.PlantinEn(posicion);
            if (plantin == null)
            {
                return Resultado<Plantin, ResultadoDeReemplazo>.Fallo(ResultadoDeReemplazo.CasillaSinPlanta);
            }

            var pago = _creditos.Pagar(CatalogoDePlantas.CostoDeReemplazo(nuevaEspecie));
            if (!pago.EsExito)
            {
                return Resultado<Plantin, ResultadoDeReemplazo>.Fallo(ResultadoDeReemplazo.CreditosInsuficientes);
            }

            plantin.ReemplazarPor(nuevaEspecie);
            return Resultado<Plantin, ResultadoDeReemplazo>.Exito(plantin);
        }
    }

    /// <summary>Selection and confirmation state for replacing one selected seedling.</summary>
    public sealed class SelectorDeReemplazo
    {
        /// <summary>Seedling whose replacement dialog is open, or null when closed.</summary>
        public Plantin? PlantinSeleccionado { get; private set; }

        /// <summary>Target species chosen in the open dialog.</summary>
        public Especie? EspecieElegida { get; private set; }

        /// <summary>True while the player is choosing a replacement species.</summary>
        public bool EstaAbierto => PlantinSeleccionado != null;

        /// <summary>Opens the selector without changing the seedling or spending credits.</summary>
        public void Abrir(Plantin plantin)
        {
            PlantinSeleccionado = plantin ?? throw new ArgumentNullException(nameof(plantin));
            EspecieElegida = null;
        }

        /// <summary>Selects an available target species.</summary>
        public void Elegir(Especie especie)
        {
            if (!EstaAbierto)
            {
                throw new InvalidOperationException("No hay un reemplazo abierto.");
            }

            if (!CatalogoDePlantas.EstaDisponible(especie))
            {
                throw new ArgumentOutOfRangeException(nameof(especie), especie, "Especie no disponible.");
            }

            EspecieElegida = especie;
        }

        /// <summary>True when the currently selected replacement can be confirmed.</summary>
        public bool PuedeConfirmar(ServicioDeReemplazoDePlantas servicio)
        {
            if (PlantinSeleccionado == null || !EspecieElegida.HasValue)
            {
                return false;
            }

            return servicio.Validar(PlantinSeleccionado.Posicion, EspecieElegida.Value) ==
                ResultadoDeReemplazo.Valido;
        }

        /// <summary>Attempts the replacement and closes only after success.</summary>
        public Resultado<Plantin, ResultadoDeReemplazo> Confirmar(ServicioDeReemplazoDePlantas servicio)
        {
            if (PlantinSeleccionado == null)
            {
                return Resultado<Plantin, ResultadoDeReemplazo>.Fallo(ResultadoDeReemplazo.SelectorCerrado);
            }

            if (!EspecieElegida.HasValue)
            {
                return Resultado<Plantin, ResultadoDeReemplazo>.Fallo(ResultadoDeReemplazo.SinEspecieElegida);
            }

            var resultado = servicio.IntentarReemplazar(PlantinSeleccionado.Posicion, EspecieElegida.Value);
            if (resultado.EsExito)
            {
                Cancelar();
            }

            return resultado;
        }

        /// <summary>Closes the selector without replacing the plant or spending credits.</summary>
        public void Cancelar()
        {
            PlantinSeleccionado = null;
            EspecieElegida = null;
        }
    }
}
