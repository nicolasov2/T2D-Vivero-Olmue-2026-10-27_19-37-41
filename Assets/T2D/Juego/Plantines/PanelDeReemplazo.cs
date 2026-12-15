using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>Lets the player choose and confirm a replacement for the selected seedling.</summary>
    [RequireComponent(typeof(ControladorDeToques), typeof(ZonasDeInterfaz))]
    public sealed class PanelDeReemplazo : MonoBehaviour, IParteDePartida
    {
        private const float AnchoAccion = 204f;
        private const float AltoAccion = 38f;
        private const float AnchoSelector = 448f;
        private const float AltoSelector = 218f;

        private readonly SelectorDeReemplazo _selector = new SelectorDeReemplazo();

        private Partida _partida;
        private ControladorDeToques _toques;
        private ZonasDeInterfaz _zonas;
        private VistaMapa _mapa;
        private ControladorDeFlujo _flujo;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _toques = GetComponent<ControladorDeToques>();
            _zonas = GetComponent<ZonasDeInterfaz>();
            _mapa = GetComponent<VistaMapa>();
            TryGetComponent(out _flujo);
        }

        private void OnGUI()
        {
            if (_partida == null || _partida.Nivel == null || _partida.Nivel.Estado.Fase != FasePartida.EnCurso)
            {
                _selector.Cancelar();
                return;
            }

            if (_flujo != null && _flujo.EstaEnMenuDePausa)
            {
                return;
            }

            var plantin = _toques.PlantinSeleccionado;
            if (plantin == null || !_partida.Nivel.ReemplazoDePlantas.PuedeReemplazar(plantin.Posicion))
            {
                _selector.Cancelar();
                return;
            }

            if (_selector.EstaAbierto && _selector.PlantinSeleccionado != plantin)
            {
                _selector.Cancelar();
            }

            EstiloInterfaz.AplicarEscala();
            if (_selector.EstaAbierto)
            {
                DibujarSelector(plantin);
            }
            else
            {
                DibujarAccion(plantin);
            }
        }

        private void DibujarAccion(Plantin plantin)
        {
            var ancla = EstiloInterfaz.MundoAVirtual(_partida.Camara, _mapa.CentroDe(plantin.Posicion));
            var x = Mathf.Clamp(
                ancla.x - (AnchoAccion / 2f),
                8f,
                EstiloInterfaz.AnchoVirtual - AnchoAccion - 8f);
            var y = Mathf.Clamp(
                ancla.y + 22f,
                EstiloInterfaz.AltoBarraSuperior + 8f,
                EstiloInterfaz.AltoReferencia - EstiloInterfaz.AltoPanelConstruccion - AltoAccion - 8f);
            var rect = new Rect(x, y, AnchoAccion, AltoAccion);
            _zonas.Registrar(rect);

            if (GUI.Button(rect, "Reemplazar planta", EstiloInterfaz.BotonTerracota))
            {
                _selector.Abrir(plantin);
            }
        }

        private void DibujarSelector(Plantin plantin)
        {
            var rect = new Rect(
                (EstiloInterfaz.AnchoVirtual - AnchoSelector) / 2f,
                (EstiloInterfaz.AltoReferencia - AltoSelector) / 2f,
                AnchoSelector,
                AltoSelector);
            _zonas.Registrar(rect);
            GUI.Box(rect, GUIContent.none, EstiloInterfaz.Caja);

            var xContenido = rect.x + 16f;
            var anchoContenido = rect.width - 32f;
            GUI.Label(
                new Rect(xContenido, rect.y + 10f, anchoContenido, 24f),
                "Elegir planta de reemplazo",
                EstiloInterfaz.Titulo);
            GUI.Label(
                new Rect(xContenido, rect.y + 34f, anchoContenido, 20f),
                $"Planta actual: {NombreSingular(plantin.Especie)}",
                EstiloInterfaz.TextoSecundario);

            var anchoTarjeta = (anchoContenido - 8f) / CatalogoDePlantas.EspeciesDisponibles.Count;
            for (var i = 0; i < CatalogoDePlantas.EspeciesDisponibles.Count; i++)
            {
                var especie = CatalogoDePlantas.EspeciesDisponibles[i];
                var tarjeta = new Rect(
                    xContenido + (i * (anchoTarjeta + 8f)),
                    rect.y + 60f,
                    anchoTarjeta,
                    88f);
                DibujarOpcion(tarjeta, especie, plantin.Especie);
            }

            DibujarMensaje(plantin, rect, xContenido, anchoContenido);
            DibujarBotones(rect, xContenido, anchoContenido);
        }

        private void DibujarOpcion(Rect tarjeta, Especie especie, Especie especieActual)
        {
            var esActual = especie == especieActual;
            var seleccionada = _selector.EspecieElegida == especie;
            var costo = CatalogoDePlantas.CostoDeReemplazo(especie);
            var puedePagar = _partida.Nivel.Creditos.Alcanza(costo);

            var guiHabilitado = GUI.enabled;
            GUI.enabled = guiHabilitado && !esActual;
            if (GUI.Button(
                tarjeta,
                GUIContent.none,
                seleccionada ? EstiloInterfaz.PildoraDestacada : EstiloInterfaz.Boton))
            {
                _selector.Elegir(especie);
            }

            GUI.enabled = guiHabilitado;

            var colorAnterior = GUI.color;
            if (!puedePagar)
            {
                GUI.color = new Color(1f, 0.62f, 0.58f, 1f);
            }

            var sprite = SpritesProcedurales.Plantin(especie);
            if (sprite != null && sprite.texture != null)
            {
                GUI.DrawTexture(
                    new Rect(tarjeta.x + 9f, tarjeta.y + 14f, 42f, 42f),
                    sprite.texture,
                    ScaleMode.ScaleToFit,
                    true);
            }

            var nombre = NombreSingular(especie);
            GUI.Label(
                new Rect(tarjeta.x + 58f, tarjeta.y + 10f, tarjeta.width - 64f, 22f),
                esActual ? $"{nombre} · Actual" : nombre,
                EstiloInterfaz.Titulo);
            GUI.Label(
                new Rect(tarjeta.x + 58f, tarjeta.y + 36f, tarjeta.width - 64f, 34f),
                costo.ToString(),
                EstiloInterfaz.TextoChico);

            GUI.color = colorAnterior;
        }

        private void DibujarMensaje(Plantin plantin, Rect rect, float xContenido, float anchoContenido)
        {
            var mensaje = string.Empty;
            if (_selector.EspecieElegida.HasValue)
            {
                var validacion = _partida.Nivel.ReemplazoDePlantas.Validar(
                    plantin.Posicion,
                    _selector.EspecieElegida.Value);
                mensaje = validacion switch
                {
                    ResultadoDeReemplazo.CreditosInsuficientes => "Créditos insuficientes para esta planta.",
                    ResultadoDeReemplazo.MismaEspecie => "Elige una especie distinta a la actual.",
                    ResultadoDeReemplazo.CasillaSinPlanta => "La casilla ya no contiene una planta.",
                    _ => string.Empty,
                };
            }

            if (mensaje.Length > 0)
            {
                GUI.Label(
                    new Rect(xContenido, rect.y + 149f, anchoContenido, 18f),
                    mensaje,
                    EstiloInterfaz.BotonCompactoAlerta);
            }
        }

        private void DibujarBotones(Rect rect, float xContenido, float anchoContenido)
        {
            const float separacion = 10f;
            const float altoBoton = 36f;
            var anchoBoton = (anchoContenido - separacion) / 2f;
            var y = rect.y + rect.height - altoBoton - 12f;
            var servicio = _partida.Nivel.ReemplazoDePlantas;
            var puedeConfirmar = _selector.PuedeConfirmar(servicio);
            var guiHabilitado = GUI.enabled;
            GUI.enabled = guiHabilitado && puedeConfirmar;
            if (GUI.Button(
                new Rect(xContenido, y, anchoBoton, altoBoton),
                "Confirmar",
                EstiloInterfaz.BotonPrimario))
            {
                var resultado = _selector.Confirmar(servicio);
                if (!resultado.EsExito)
                {
                    Debug.LogWarning($"[T2D] No se pudo reemplazar la planta: {resultado.Error}.", this);
                }
            }

            GUI.enabled = guiHabilitado;
            if (GUI.Button(
                new Rect(xContenido + anchoBoton + separacion, y, anchoBoton, altoBoton),
                "Cancelar",
                EstiloInterfaz.Boton))
            {
                _selector.Cancelar();
            }
        }

        private static string NombreSingular(Especie especie) => especie switch
        {
            Especie.Palto => "Palto",
            Especie.Citrico => "Cítrico",
            _ => especie.ToString(),
        };
    }
}
