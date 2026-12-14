using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1766. Panel of the selected station: integrity, repair when damaged, refund and the Dismantle button.
    /// UT 1811 adds "Fuera de servicio".
    /// </summary>
    [RequireComponent(typeof(ControladorDeToques), typeof(MensajeDeRechazo))]
    public sealed class PanelDeEstacion : MonoBehaviour, IParteDePartida
    {
        private const float Ancho = 316f;
        private const float MargenInterno = 14f;
        private const float AltoBase = 132f;
        private const float AltoLinea = 22f;
        private const float AltoBoton = 34f;
        private const float SeparacionBotones = 8f;
        private const float Separacion = 40f;
        private const float MargenPantalla = 12f;
        private const float MargenSuperior = 56f;

        private Partida _partida;
        private VistaMapa _mapa;
        private ZonasDeInterfaz _zonas;
        private ControladorDeToques _toques;
        private MensajeDeRechazo _mensaje;
        private AvisosFlotantesDeMundo _avisos;
        private ControladorDeFlujo _flujo;
        private TemaBotanico _tema;
        private GUIStyle _estiloBotonReparar;
        private GUIStyle _estiloBotonSecundario;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _mapa = GetComponent<VistaMapa>();
            _zonas = GetComponent<ZonasDeInterfaz>();
            _toques = GetComponent<ControladorDeToques>();
            _mensaje = GetComponent<MensajeDeRechazo>();
            TryGetComponent(out _avisos);
            TryGetComponent(out _flujo);
        }

        private void OnDestroy()
        {
            _tema?.Dispose();
            _tema = null;
            _estiloBotonReparar = null;
            _estiloBotonSecundario = null;
        }

        private void OnGUI()
        {
            var estacion = _toques == null ? null : _toques.EstacionSeleccionada;
            if (estacion == null || _partida == null || (_flujo != null && _flujo.EstaEnMenuDePausa))
            {
                return;
            }

            AsegurarEstilos();
            EstiloInterfaz.AplicarEscala();

            var estaDaniada = estacion.Integridad.Actual < estacion.Integridad.Maxima;
            var extraFueraDeServicio = estacion.EstaOperativa ? 0f : AltoLinea;
            var extraReparar = estaDaniada ? AltoBoton + SeparacionBotones : 0f;
            var alto = AltoBase + extraFueraDeServicio + extraReparar;

            var ancla = EstiloInterfaz.MundoAVirtual(_partida.Camara, _mapa.CentroDe(estacion.Posicion));
            var rect = CalcularRectEnPantalla(ancla, Ancho, alto);
            _zonas.Registrar(rect);
            GUI.Box(rect, GUIContent.none, EstiloInterfaz.Caja);

            var anchoContenido = Ancho - (2f * MargenInterno);
            var xContenido = rect.x + MargenInterno;
            var y = rect.y + 10f;

            GUI.Label(new Rect(xContenido, y, anchoContenido, 24f), estacion.Definicion.Nombre, EstiloInterfaz.Titulo);
            y += 26f;

            GUI.Label(
                new Rect(xContenido, y, anchoContenido, AltoLinea),
                $"Integridad {estacion.Integridad.Actual}/{estacion.Integridad.Maxima}",
                EstiloInterfaz.Texto);
            y += AltoLinea;

            if (!estacion.EstaOperativa)
            {
                GUI.Label(new Rect(xContenido, y, anchoContenido, AltoLinea), "Fuera de servicio", EstiloInterfaz.Texto);
                y += AltoLinea;
            }

            var reembolso = CalculadoraDeReembolso.Reembolso(estacion.Definicion.Costo);
            GUI.Label(new Rect(xContenido, y, anchoContenido, AltoLinea), $"Recuperas: {reembolso}", EstiloInterfaz.Texto);
            y += 28f;

            if (estaDaniada)
            {
                var costoReparacion = _partida.Nivel.Construccion.CostoDeReparacion(estacion);
                var puedeReparar = _partida.Nivel.Creditos.Alcanza(costoReparacion);
                var colorAnterior = GUI.color;
                var estiloReparar = puedeReparar ? _estiloBotonReparar : _estiloBotonSecundario;
                if (!puedeReparar)
                {
                    GUI.color = new Color(0.68f, 0.72f, 0.69f, 0.78f);
                }

                if (GUI.Button(new Rect(xContenido, y, anchoContenido, AltoBoton), $"Reparar ({costoReparacion})", estiloReparar))
                {
                    Reparar(estacion);
                }

                GUI.color = colorAnterior;
                y += AltoBoton + SeparacionBotones;
            }

            if (GUI.Button(new Rect(xContenido, y, anchoContenido, AltoBoton), "Desmantelar", _estiloBotonSecundario))
            {
                Desmantelar(estacion);
            }
        }

        private void Reparar(Estacion estacion)
        {
            var resultado = _partida.Nivel.Construccion.Reparar(estacion);
            if (!resultado.EsExito)
            {
                _mensaje.Mostrar(resultado.Error.Mensaje());
                return;
            }

            _mensaje.Mostrar($"Estación reparada ({resultado.Valor})");
            if (_avisos != null)
            {
                _avisos.Mostrar(
                    TextosFlotantes.Cobro(resultado.Valor),
                    _mapa.CentroDe(estacion.Posicion),
                    AvisosFlotantesDeMundo.ColorReparacion,
                    usarTiempoSinEscala: true);
            }
        }

        private void Desmantelar(Estacion estacion)
        {
            var resultado = _partida.Nivel.Construccion.Desmantelar(estacion);
            _mensaje.Mostrar(resultado.EsExito ? $"Recuperaste {resultado.Valor}" : resultado.Error);
            _toques.LimpiarSeleccion();
        }

        private void AsegurarEstilos()
        {
            if (_tema != null)
            {
                return;
            }

            _tema = new TemaBotanico();
            _estiloBotonReparar = new GUIStyle(_tema.BotonPrimario)
            {
                fontSize = 14,
                padding = new RectOffset(10, 10, 6, 6),
            };
            _estiloBotonSecundario = new GUIStyle(_tema.BotonSecundario)
            {
                fontSize = 14,
                padding = new RectOffset(10, 10, 6, 6),
            };
        }

        private static Rect CalcularRectEnPantalla(Vector2 ancla, float ancho, float alto)
        {
            var anchoVirtual = EstiloInterfaz.AnchoVirtual;
            var altoVirtual = EstiloInterfaz.AltoReferencia;

            // Place on the right of the station by default, flipping left near the right edge before clamping.
            var x = ancla.x + Separacion;
            if (x + ancho > anchoVirtual - MargenPantalla)
            {
                x = ancla.x - Separacion - ancho;
            }

            var xMax = Mathf.Max(MargenPantalla, anchoVirtual - MargenPantalla - ancho);
            var yMin = Mathf.Max(MargenSuperior, EstiloInterfaz.PosicionYBarraEventos + EstiloInterfaz.AltoBarraEventos + 4f);
            var yMax = Mathf.Max(yMin, altoVirtual - EstiloInterfaz.AltoPanelConstruccion - MargenPantalla - alto);
            x = Mathf.Clamp(x, MargenPantalla, xMax);
            var y = Mathf.Clamp(ancla.y - (alto / 2f), yMin, yMax);
            return new Rect(x, y, ancho, alto);
        }
    }
}
