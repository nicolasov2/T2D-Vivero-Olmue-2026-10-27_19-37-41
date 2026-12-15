using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Reads every touch on the map and decides what it means: move the preview (1787), select a
    /// station (1687, 1766), show a seedling label (1686) or select a cell (1787).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ControladorDeToques : MonoBehaviour, IParteDePartida
    {
        private Partida _partida;
        private ZonasDeInterfaz _zonas;
        private VistaMapa _mapa;
        private ControladorDeFlujo _flujo;

        /// <summary>UT 1687 and 1766. Station touched last; shows its radius and its panel.</summary>
        public Estacion EstacionSeleccionada { get; private set; }

        /// <summary>UT 1686. Seedling row touched last; shows its label.</summary>
        public PasilloDePlantines PasilloSeleccionado { get; private set; }

        /// <summary>UT 1693. Seedling cell touched last; enables its replacement action.</summary>
        public Plantin PlantinSeleccionado { get; private set; }

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _zonas = GetComponent<ZonasDeInterfaz>();
            _mapa = GetComponent<VistaMapa>();
            TryGetComponent(out _flujo);
            partida.Nivel.Estado.Cambio += AlCambiarFase;
        }

        private void OnDestroy()
        {
            if (_partida != null && _partida.Nivel != null)
            {
                _partida.Nivel.Estado.Cambio -= AlCambiarFase;
            }
        }

        /// <summary>Clears every selection, including the preview.</summary>
        public void LimpiarSeleccion()
        {
            EstacionSeleccionada = null;
            PasilloSeleccionado = null;
            PlantinSeleccionado = null;
            _partida.Selector.Cancelar();
        }

        /// <summary>UT 1687. Called by the build panel: choosing a station hides the station panel.</summary>
        public void OlvidarEstacionSeleccionada() => EstacionSeleccionada = null;

        private void AlCambiarFase(FasePartida _) => LimpiarSeleccion();

        private void Update()
        {
            if (_partida == null || _partida.Nivel == null)
            {
                return;
            }

            if (_partida.Nivel.Estado.Fase != FasePartida.EnCurso)
            {
                if (EstacionSeleccionada != null || PasilloSeleccionado != null || _partida.Selector.Estado is not SinSeleccion)
                {
                    LimpiarSeleccion();
                }

                return;
            }

            if (_flujo != null && _flujo.EstaEnMenuDePausa)
            {
                return;
            }

            if (LectorDePuntero.SePresionoEscapeEsteFrame())
            {
                // When ControladorDeFlujo is present it owns Escape to avoid opening pause on the same frame as cancelling selection.
                if (_flujo == null && _partida.Selector.Estado is not SinSeleccion)
                {
                    LimpiarSeleccion();
                }

                return;
            }

            if (!LectorDePuntero.SePresionoEsteFrame())
            {
                return;
            }

            var pantalla = LectorDePuntero.PosicionEnPantalla();
            if (_zonas.Contiene(pantalla))
            {
                return;
            }

            if (_mapa.IntentarObtenerPosicion(pantalla, out var posicion))
            {
                Tocar(posicion);
                return;
            }

            LimpiarSeleccion();
        }

        private void Tocar(Posicion posicion)
        {
            var selector = _partida.Selector;
            EstacionSeleccionada = null;
            PasilloSeleccionado = null;
            PlantinSeleccionado = null;
            if (selector.Estado is EstacionElegida || selector.Estado is Previsualizando)
            {
                selector.Seleccionar(posicion);
                return;
            }

            var estacion = _partida.Nivel.Construccion.EstacionEn(posicion);
            if (estacion != null)
            {
                selector.Cancelar();
                EstacionSeleccionada = estacion;
                return;
            }

            PasilloSeleccionado = _partida.Nivel.Pasillos.PasilloEn(posicion);
            PlantinSeleccionado = _partida.Nivel.Pasillos.PlantinEn(posicion);
            selector.Seleccionar(posicion);
        }
    }
}
