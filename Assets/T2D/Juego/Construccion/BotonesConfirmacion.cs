using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>UT 1787. Botanical Confirm (emerald) and Cancel (muted terracotta) buttons near the previewed station.</summary>
    [RequireComponent(typeof(MensajeDeRechazo))]
    public sealed class BotonesConfirmacion : MonoBehaviour, IParteDePartida
    {
        private const float AnchoBoton = 112f;
        private const float AltoBoton = 34f;
        private const float Separacion = 8f;
        private const float DistanciaVertical = 38f;
        private const float MargenSeguro = 8f;

        private Partida _partida;
        private VistaMapa _mapa;
        private ZonasDeInterfaz _zonas;
        private MensajeDeRechazo _mensaje;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _mapa = GetComponent<VistaMapa>();
            _zonas = GetComponent<ZonasDeInterfaz>();
            _mensaje = GetComponent<MensajeDeRechazo>();
        }

        private void OnGUI()
        {
            if (_partida == null || _partida.Selector.Estado is not Previsualizando previa)
            {
                return;
            }

            EstiloInterfaz.AplicarEscala();
            var ancla = EstiloInterfaz.MundoAVirtual(_partida.Camara, _mapa.CentroDe(previa.Posicion));
            var anchoTotal = (AnchoBoton * 2f) + Separacion;
            var x = Mathf.Clamp(
                ancla.x - (anchoTotal * 0.5f),
                MargenSeguro,
                Mathf.Max(MargenSeguro, EstiloInterfaz.AnchoVirtual - MargenSeguro - anchoTotal));

            var limiteInferior = EstiloInterfaz.AltoReferencia - EstiloInterfaz.AltoPanelConstruccion - MargenSeguro;
            var limiteSuperior = EstiloInterfaz.AltoBarraSuperior + MargenSeguro;
            var y = ancla.y + DistanciaVertical;
            if (y + AltoBoton > limiteInferior)
            {
                y = ancla.y - DistanciaVertical - AltoBoton;
            }

            y = Mathf.Clamp(y, limiteSuperior, Mathf.Max(limiteSuperior, limiteInferior - AltoBoton));

            var zona = new Rect(x, y, anchoTotal, AltoBoton);
            _zonas.Registrar(zona);

            var puedeConfirmar = _partida.Selector.PuedeConfirmar(_partida.Nivel.Construccion);
            var habilitadoAnterior = GUI.enabled;
            GUI.enabled = puedeConfirmar;
            var rectConfirmar = new Rect(zona.x, zona.y, AnchoBoton, AltoBoton);
            var confirmar = GUI.Button(rectConfirmar, "Confirmar", EstiloInterfaz.BotonPrimario);
            GUI.enabled = habilitadoAnterior;

            if (confirmar)
            {
                Confirmar();
            }

            var rectCancelar = new Rect(zona.x + AnchoBoton + Separacion, zona.y, AnchoBoton, AltoBoton);
            if (GUI.Button(rectCancelar, "Cancelar", EstiloInterfaz.BotonTerracota))
            {
                GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);
                _partida.Selector.Cancelar();
            }
        }

        private void Confirmar()
        {
            var resultado = _partida.Selector.Confirmar(_partida.Nivel.Construccion);
            if (!resultado.EsExito)
            {
                GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);
            }

            _mensaje.Mostrar(resultado.EsExito ? $"{resultado.Valor.Definicion.Nombre} instalada" : resultado.Error.Mensaje());
        }
    }
}
