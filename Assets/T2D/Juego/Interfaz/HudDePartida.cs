using System;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Responsive botanical top bar (level name, water/energy credits, neutralized count, and
    /// color-graded silo meter with hover tooltips), left column (next event + collapsible legend),
    /// right column (speed dock), and floating cost/refund badges.
    /// </summary>
    [RequireComponent(typeof(Partida))]
    public sealed class HudDePartida : MonoBehaviour, IParteDePartida
    {
        private const float AltoPildora = 32f;
        private const float MargenBarraX = 12f;
        private const float SeparacionPildoras = 8f;
        private const float TamanoIcono = 18f;

        private readonly AvisoProximoEvento _aviso = new AvisoProximoEvento();
        private readonly LeyendaDeColores _leyenda = new LeyendaDeColores();
        private readonly ControlDeVelocidad _velocidad = new ControlDeVelocidad();
        private readonly TextosFlotantes _textos = new TextosFlotantes();

        private Partida _partida;
        private ZonasDeInterfaz _zonas;
        private GeneradorDeEventos _generador;
        private bool _tieneGenerador;
        private VistaMicroaspersor _microaspersor;
        private VistaMapa _mapa;
        private ControladorDeFlujo _flujo;

        private GUIStyle _estiloEtiquetaPildora;
        private GUIStyle _estiloValorPildora;
        private GUIStyle _estiloValorSilo;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _zonas = GetComponent<ZonasDeInterfaz>();
            _tieneGenerador = TryGetComponent(out _generador);
            TryGetComponent(out _microaspersor);
            TryGetComponent(out _flujo);
            _mapa = GetComponent<VistaMapa>();
            partida.Nivel.Construccion.EstacionColocada += AlColocar;
            partida.Nivel.Construccion.EstacionDesmantelada += AlDesmantelar;
        }

        private void OnDestroy()
        {
            ControlDeVelocidad.Restablecer();
            if (_partida == null || _partida.Nivel == null)
            {
                return;
            }

            _partida.Nivel.Construccion.EstacionColocada -= AlColocar;
            _partida.Nivel.Construccion.EstacionDesmantelada -= AlDesmantelar;
        }

        private void AlColocar(Estacion estacion) =>
            _textos.Agregar(TextosFlotantes.Cobro(estacion.Definicion.Costo), _mapa.CentroDe(estacion.Posicion));

        private void AlDesmantelar(Estacion estacion) =>
            _textos.Agregar(TextosFlotantes.Reembolso(CalculadoraDeReembolso.Reembolso(estacion.Definicion.Costo)), _mapa.CentroDe(estacion.Posicion));

        private void OnGUI()
        {
            if (_partida == null || _partida.Nivel == null)
            {
                return;
            }

            AsegurarEstilosLocales();
            EstiloInterfaz.AplicarEscala();
            DibujarBarra();
            DibujarColumnaIzquierda();
            DibujarColumnaDerecha();
            _textos.Dibujar(_partida.Camara);
        }

        private void DibujarBarra()
        {
            var nivel = _partida.Nivel;
            var anchoVirtual = EstiloInterfaz.AnchoVirtual;
            var altoBarra = EstiloInterfaz.AltoBarraSuperior;
            var barra = new Rect(0f, 0f, anchoVirtual, altoBarra);
            _zonas.Registrar(barra);
            GUI.Box(barra, GUIContent.none, EstiloInterfaz.Barra);
            EstiloInterfaz.DibujarRectSolido(new Rect(0f, altoBarra - 1f, anchoVirtual, 1f), EstiloInterfaz.ColorBorde);

            var yPildora = (altoBarra - AltoPildora) * 0.5f;

            // Left title badge, right silo meter, and flex-centered metric pills that never overlap at 16:9, 16:10, or 4:3.
            var compacto = anchoVirtual < 1080f;
            var anchoTitulo = compacto ? 156f : 186f;
            var anchoSilo = compacto ? 236f : 272f;

            var rectTitulo = new Rect(MargenBarraX, yPildora, anchoTitulo, AltoPildora);
            DibujarTitulo(rectTitulo, nivel.Nombre);

            var rectSilo = new Rect(anchoVirtual - MargenBarraX - anchoSilo, yPildora, anchoSilo, AltoPildora);
            DibujarSilo(rectSilo, nivel.Silo);

            var inicioCentro = rectTitulo.xMax + SeparacionPildoras;
            var finCentro = rectSilo.x - SeparacionPildoras;
            var anchoCentroDisponible = Mathf.Max(0f, finCentro - inicioCentro);
            DibujarMetricasCentrales(inicioCentro, yPildora, anchoCentroDisponible, nivel);
        }

        private void DibujarTitulo(Rect zona, string nombreNivel)
        {
            EstiloInterfaz.DibujarRectSolido(new Rect(zona.x, zona.y + 4f, 3f, zona.height - 8f), EstiloInterfaz.ColorEsmeralda);
            GUI.Label(new Rect(zona.x + 10f, zona.y, zona.width - 10f, zona.height), nombreNivel, EstiloInterfaz.Titulo);
            TooltipInterfaz.Mostrar(
                zona,
                nombreNivel,
                "Protege el silo y los pasillos de plantines desplegando cámaras SBC con riego de precisión.");
        }

        private void DibujarMetricasCentrales(float xInicio, float y, float anchoDisponible, Nivel nivel)
        {
            var tieneNeutralizados = _microaspersor != null;
            var anchoAguaBase = 132f;
            var anchoEnergiaBase = 144f;
            var anchoNeutBase = tieneNeutralizados ? 182f : 0f;
            var cantidad = tieneNeutralizados ? 3 : 2;
            var separaciones = (cantidad - 1) * SeparacionPildoras;
            var anchoDeseado = anchoAguaBase + anchoEnergiaBase + anchoNeutBase + separaciones;

            var escala = anchoDeseado > 0f ? Mathf.Min(1f, anchoDisponible / anchoDeseado) : 1f;
            var gap = SeparacionPildoras * escala;
            var anchoAgua = anchoAguaBase * escala;
            var anchoEnergia = anchoEnergiaBase * escala;
            var anchoNeut = anchoNeutBase * escala;
            var anchoTotal = anchoAgua + anchoEnergia + anchoNeut + ((cantidad - 1) * gap);

            var x = xInicio + Mathf.Max(0f, (anchoDisponible - anchoTotal) * 0.5f);

            var rectAgua = new Rect(x, y, anchoAgua, AltoPildora);
            DibujarPildoraMetrica(
                rectAgua,
                IconosInterfaz.Agua,
                "Agua",
                nivel.Creditos.Agua.ToString(),
                EstiloInterfaz.ColorAgua);
            TooltipInterfaz.Mostrar(
                rectAgua,
                "Créditos de agua",
                "Recurso para construir cámaras SBC, reparar estaciones dañadas y disparar ráfagas de riego.");
            x += anchoAgua + gap;

            var rectEnergia = new Rect(x, y, anchoEnergia, AltoPildora);
            DibujarPildoraMetrica(
                rectEnergia,
                IconosInterfaz.Energia,
                "Energía",
                nivel.Creditos.Energia.ToString(),
                EstiloInterfaz.ColorEnergia);
            TooltipInterfaz.Mostrar(
                rectEnergia,
                "Créditos de energía",
                "Recurso necesario para instalar y reparar cámaras de monitoreo.");

            if (tieneNeutralizados)
            {
                x += anchoEnergia + gap;
                var rectNeut = new Rect(x, y, anchoNeut, AltoPildora);
                DibujarPildoraMetrica(
                    rectNeut,
                    IconosInterfaz.Neutralizados,
                    "Neutralizados",
                    _microaspersor.EventosNeutralizados.ToString(),
                    EstiloInterfaz.ColorEsmeralda);
                TooltipInterfaz.Mostrar(
                    rectNeut,
                    "Eventos neutralizados",
                    "Eventos de estrés detenidos por el riego de precisión antes de dañar el silo.");
            }
        }

        private void DibujarPildoraMetrica(Rect zona, Texture2D icono, string etiqueta, string valor, Color colorValor)
        {
            GUI.Box(zona, GUIContent.none, EstiloInterfaz.Pildora);

            var x = zona.x + 8f;
            var yIcono = zona.y + ((zona.height - TamanoIcono) * 0.5f);
            GUI.DrawTexture(new Rect(x, yIcono, TamanoIcono, TamanoIcono), icono, ScaleMode.ScaleToFit);
            x += TamanoIcono + 6f;

            var anchoRestante = Mathf.Max(20f, zona.xMax - 8f - x);
            var anchoValor = Mathf.Min(48f, anchoRestante * 0.42f);
            var anchoEtiqueta = Mathf.Max(10f, anchoRestante - anchoValor - 4f);

            GUI.Label(new Rect(x, zona.y, anchoEtiqueta, zona.height), etiqueta, _estiloEtiquetaPildora);
            EstiloInterfaz.DibujarEtiquetaConColor(
                new Rect(zona.xMax - 8f - anchoValor, zona.y, anchoValor, zona.height),
                valor,
                _estiloValorPildora,
                colorValor);
        }

        private void DibujarSilo(Rect zona, Silo silo)
        {
            GUI.Box(zona, GUIContent.none, EstiloInterfaz.Pildora);

            var x = zona.x + 8f;
            var yIcono = zona.y + ((zona.height - TamanoIcono) * 0.5f);
            GUI.DrawTexture(new Rect(x, yIcono, TamanoIcono, TamanoIcono), IconosInterfaz.Silo, ScaleMode.ScaleToFit);
            x += TamanoIcono + 6f;

            const float anchoEtiqueta = 28f;
            GUI.Label(new Rect(x, zona.y, anchoEtiqueta, zona.height), "Silo", _estiloEtiquetaPildora);
            x += anchoEtiqueta + 6f;

            var anchoLectura = silo.EstaAgotado ? 66f : 64f;
            var anchoBarra = Mathf.Max(40f, zona.xMax - 8f - anchoLectura - 6f - x);
            var barra = new Rect(x, zona.y + ((zona.height - 10f) * 0.5f), anchoBarra, 10f);
            var colorNivel = ColorDeSilo(silo.Fraccion, silo.EstaAgotado);
            EstiloInterfaz.DibujarBarraProgreso(barra, silo.Fraccion, colorNivel);

            var lectura = silo.EstaAgotado ? "Agotado" : $"{silo.Agua}/{silo.Capacidad}";
            EstiloInterfaz.DibujarEtiquetaConColor(
                new Rect(barra.xMax + 6f, zona.y, anchoLectura, zona.height),
                lectura,
                _estiloValorSilo,
                colorNivel);

            var porcentaje = Mathf.RoundToInt(silo.Fraccion * 100f);
            TooltipInterfaz.Mostrar(
                zona,
                "Silo de agua",
                $"{silo.Agua} / {silo.Capacidad} ({porcentaje} %)\nReserva principal del vivero. Si llega a 0 termina la partida en derrota.");
        }

        private void DibujarColumnaIzquierda()
        {
            var margen = EstiloInterfaz.MargenLateral;
            var anchoColumna = EstiloInterfaz.AnchoColumnaLateral;
            var origen = new Vector2(margen, EstiloInterfaz.AltoBarraSuperior + EstiloInterfaz.SeparacionPaneles);

            if (_tieneGenerador)
            {
                var aviso = _aviso.Dibujar(origen, anchoColumna, _generador, PartidaInteractiva());
                _zonas.Registrar(aviso);
                origen = new Vector2(margen, aviso.yMax + EstiloInterfaz.SeparacionPaneles);
            }

            var eventos = _tieneGenerador ? _generador.Eventos : Array.Empty<EventoDefinicionSO>();
            _zonas.Registrar(_leyenda.Dibujar(origen, anchoColumna, _partida.Paleta, eventos));
        }

        private void DibujarColumnaDerecha()
        {
            var anchoColumna = EstiloInterfaz.AnchoColumnaLateral;
            var panel = new Rect(
                EstiloInterfaz.AnchoVirtual - EstiloInterfaz.MargenLateral - anchoColumna,
                EstiloInterfaz.AltoBarraSuperior + EstiloInterfaz.SeparacionPaneles,
                anchoColumna,
                ControlDeVelocidad.Alto);
            _zonas.Registrar(panel);
            _velocidad.Dibujar(panel, PartidaInteractiva());
        }

        // The match is on and the pause menu is closed, so HUD buttons may act.
        private bool PartidaInteractiva() =>
            _partida.Nivel != null
            && _partida.Nivel.Estado.Fase == FasePartida.EnCurso
            && (_flujo == null || !_flujo.EstaEnMenuDePausa);

        private static Color ColorDeSilo(float fraccion, bool agotado)
        {
            if (agotado || fraccion <= 0.30f)
            {
                return EstiloInterfaz.ColorCoral;
            }

            return fraccion <= 0.60f ? EstiloInterfaz.ColorAlertaAmbar : EstiloInterfaz.ColorEsmeralda;
        }

        private void AsegurarEstilosLocales()
        {
            if (_estiloEtiquetaPildora != null)
            {
                return;
            }

            _estiloEtiquetaPildora = new GUIStyle(EstiloInterfaz.TextoSecundario)
            {
                fontSize = 13,
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Clip,
            };

            _estiloValorPildora = new GUIStyle(EstiloInterfaz.Titulo)
            {
                fontSize = 15,
                alignment = TextAnchor.MiddleRight,
                clipping = TextClipping.Clip,
            };

            _estiloValorSilo = new GUIStyle(EstiloInterfaz.Titulo)
            {
                fontSize = 13,
                alignment = TextAnchor.MiddleRight,
                clipping = TextClipping.Clip,
            };
        }
    }
}
