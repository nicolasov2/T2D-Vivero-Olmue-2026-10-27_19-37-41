using System;
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>UT 1752. Shows active station coverage, the water-stress map and critical-focus alerts.</summary>
    [RequireComponent(typeof(Partida), typeof(VistaMapa), typeof(VistaPasillos))]
    public sealed class VistaCobertura : MonoBehaviour, IParteDePartida
    {
        public static readonly Color ColorEstresSaludable = new Color(0.16f, 0.68f, 0.28f);
        public static readonly Color ColorEstresCritico = new Color(0.88f, 0.16f, 0.14f);

        private sealed class DibujoDeCobertura
        {
            public DibujoDeCobertura(SpriteRenderer sprite, Action alCambiarIntegridad)
            {
                Sprite = sprite;
                AlCambiarIntegridad = alCambiarIntegridad;
            }

            public SpriteRenderer Sprite { get; }
            public Action AlCambiarIntegridad { get; }
        }

        private readonly Dictionary<Estacion, DibujoDeCobertura> _coberturas =
            new Dictionary<Estacion, DibujoDeCobertura>();
        private readonly List<(Hidratacion hidratacion, Action alCambiar)> _suscripciones =
            new List<(Hidratacion, Action)>();

        [SerializeField] private Color colorCobertura = new Color(0.28f, 0.66f, 0.34f, 0.1f);

        private Partida _partida;
        private VistaMapa _mapa;
        private VistaPasillos _vistaPasillos;
        private ServicioDeConstruccion _construccion;
        private DeteccionDeFocos _deteccion;
        private GUIStyle _estiloFoco;
        private bool _mapaSucio = true;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _mapa = GetComponent<VistaMapa>();
            _vistaPasillos = GetComponent<VistaPasillos>();
            _construccion = partida.Nivel.Construccion;

            foreach (var pasillo in partida.Nivel.Pasillos.Pasillos)
            {
                foreach (var plantin in pasillo.Plantines)
                {
                    Action alCambiar = MarcarMapaTermicoSucio;
                    plantin.Hidratacion.Cambio += alCambiar;
                    _suscripciones.Add((plantin.Hidratacion, alCambiar));
                }
            }

            _construccion.EstacionColocada += CrearCobertura;
            _construccion.EstacionDesmantelada += QuitarCobertura;
        }

        private void LateUpdate()
        {
            if (_partida != null && _mapaSucio)
            {
                _mapaSucio = false;
                ActualizarMapaTermico();
            }
        }

        private void CrearCobertura(Estacion estacion)
        {
            var dibujo = FabricaDeSprites.Crear(
                _partida,
                $"Cobertura de {estacion.Definicion.Nombre} {estacion.Posicion}",
                _partida.SpriteCuadrado,
                OrdenDeDibujo.Cobertura);
            dibujo.color = colorCobertura;
            dibujo.transform.position = _mapa.CentroDe(estacion.Posicion);
            var diametro = (estacion.Definicion.RadioCobertura * 2f) + 1f;
            dibujo.transform.localScale = new Vector3(diametro, diametro, 1f);

            Action alCambiarIntegridad = () =>
            {
                ActualizarVisibilidad(dibujo, estacion);
                MarcarMapaTermicoSucio();
            };
            estacion.Integridad.Cambio += alCambiarIntegridad;
            _coberturas.Add(estacion, new DibujoDeCobertura(dibujo, alCambiarIntegridad));
            ActualizarVisibilidad(dibujo, estacion);
            MarcarMapaTermicoSucio();
        }

        private void QuitarCobertura(Estacion estacion)
        {
            if (!_coberturas.TryGetValue(estacion, out var cobertura))
            {
                return;
            }

            estacion.Integridad.Cambio -= cobertura.AlCambiarIntegridad;
            _coberturas.Remove(estacion);
            Destroy(cobertura.Sprite.gameObject);
            MarcarMapaTermicoSucio();
        }

        private static void ActualizarVisibilidad(SpriteRenderer dibujo, Estacion estacion) =>
            dibujo.gameObject.SetActive(estacion.EstaOperativa);

        private void MarcarMapaTermicoSucio() => _mapaSucio = true;

        private void ActualizarMapaTermico()
        {
            _deteccion = DetectorDeFocos.Detectar(
                _partida.Nivel.Pasillos.Pasillos,
                _construccion.Estaciones);
            var cubiertos = new HashSet<Plantin>(_deteccion.PlantinesCubiertos);
            foreach (var pasillo in _partida.Nivel.Pasillos.Pasillos)
            {
                foreach (var plantin in pasillo.Plantines)
                {
                    if (cubiertos.Contains(plantin))
                    {
                        var intensidad = plantin.IndiceEstresHidrico / (float)Hidratacion.Maxima;
                        _vistaPasillos.AplicarColorEstres(
                            plantin,
                            Color.Lerp(ColorEstresSaludable, ColorEstresCritico, intensidad));
                    }
                    else
                    {
                        _vistaPasillos.RestaurarColorNatural(plantin);
                    }
                }
            }
        }

        private void OnGUI()
        {
            if (_partida == null || _deteccion == null || _deteccion.FocosCriticos.Count == 0)
            {
                return;
            }

            EstiloInterfaz.AplicarEscala();
            if (_estiloFoco == null)
            {
                _estiloFoco = new GUIStyle(EstiloInterfaz.Titulo)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 26,
                };
                _estiloFoco.normal.textColor = ColorEstresCritico;
            }

            foreach (var foco in _deteccion.FocosCriticos)
            {
                var mundo = _mapa.CentroDe(foco.Posicion) + new Vector3(0f, 0.35f, 0f);
                var punto = EstiloInterfaz.MundoAVirtual(_partida.Camara, mundo);
                GUI.Label(new Rect(punto.x - 14f, punto.y - 28f, 28f, 28f), "!", _estiloFoco);
            }
        }

        private void OnDestroy()
        {
            if (_construccion != null)
            {
                _construccion.EstacionColocada -= CrearCobertura;
                _construccion.EstacionDesmantelada -= QuitarCobertura;
            }

            foreach (var (hidratacion, alCambiar) in _suscripciones)
            {
                hidratacion.Cambio -= alCambiar;
            }

            foreach (var (estacion, cobertura) in _coberturas)
            {
                estacion.Integridad.Cambio -= cobertura.AlCambiarIntegridad;
            }
        }
    }
}
