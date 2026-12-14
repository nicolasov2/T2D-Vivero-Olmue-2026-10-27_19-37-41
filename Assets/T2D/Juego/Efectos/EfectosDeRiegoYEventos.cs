using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;
using UnityEngine.Pool;

namespace T2D.Juego
{
    /// <summary>
    /// Animates pooled precision irrigation sprays from stations to their targets and plays a radial
    /// burst plus floating notice whenever a stress event is neutralized.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida), typeof(VistaMapa))]
    public sealed class EfectosDeRiegoYEventos : MonoBehaviour, IParteDePartida
    {
        private const int MaxChorros = 160;
        private const int MaxOndas = 64;
        private const int MaxParticulas = 128;
        private const float DuracionChorroBase = 0.3f;
        private const float RetrasoEntreGotas = 0.03f;
        private const float ElevacionAvisoNeutralizado = 0.35f;

        private static readonly Color ColorChorroPlantin = new Color(0.28f, 0.76f, 1f, 0.95f);
        private static readonly Color ColorChorroEvento = new Color(0.55f, 0.92f, 1f, 1f);
        private static readonly Color ColorSalpicadura = new Color(0.45f, 0.88f, 1f, 0.62f);
        private static readonly Color ColorBoquilla = new Color(0.5f, 0.88f, 1f, 0.45f);
        private static readonly Color ColorPopNeutralizado = new Color(0.36f, 0.94f, 0.66f, 0.82f);
        private static readonly Color ColorChispaDorada = new Color(1f, 0.9f, 0.48f, 0.92f);

        private readonly List<ChorroActivo> _chorros = new List<ChorroActivo>(48);
        private readonly List<OndaActiva> _ondas = new List<OndaActiva>(24);
        private readonly List<ParticulaRadialActiva> _particulas = new List<ParticulaRadialActiva>(48);

        private Partida _partida;
        private VistaMapa _mapa;
        private VistaMicroaspersor _microaspersor;
        private GeneradorDeEventos _generador;
        private AvisosFlotantesDeMundo _avisos;
        private ObjectPool<SpriteRenderer> _poolGotas;
        private ObjectPool<SpriteRenderer> _poolDestellos;

        private struct ChorroActivo
        {
            public SpriteRenderer Sprite;
            public Vector3 Origen;
            public Vector3 Destino;
            public Vector3 Perpendicular;
            public float AlturaArco;
            public float Edad;
            public float Duracion;
            public Color ColorBase;
            public bool GenerarSalpicadura;
            public bool EsEvento;
        }

        private struct OndaActiva
        {
            public SpriteRenderer Sprite;
            public float Edad;
            public float Duracion;
            public float EscalaInicial;
            public float EscalaFinal;
            public Color ColorBase;
        }

        private struct ParticulaRadialActiva
        {
            public SpriteRenderer Sprite;
            public Vector3 Origen;
            public Vector3 Direccion;
            public float Distancia;
            public float Edad;
            public float Duracion;
            public float EscalaInicial;
            public Color ColorBase;
        }

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _mapa = GetComponent<VistaMapa>();
            TryGetComponent(out _microaspersor);
            TryGetComponent(out _generador);
            TryGetComponent(out _avisos);

            _poolGotas = new ObjectPool<SpriteRenderer>(
                CrearGota,
                sprite =>
                {
                    sprite.enabled = true;
                    sprite.gameObject.SetActive(true);
                },
                sprite =>
                {
                    if (sprite != null)
                    {
                        sprite.gameObject.SetActive(false);
                    }
                },
                sprite =>
                {
                    if (sprite != null)
                    {
                        Destroy(sprite.gameObject);
                    }
                },
                collectionCheck: false,
                defaultCapacity: 32,
                maxSize: MaxChorros + MaxParticulas);

            _poolDestellos = new ObjectPool<SpriteRenderer>(
                CrearDestello,
                sprite =>
                {
                    sprite.enabled = true;
                    sprite.gameObject.SetActive(true);
                },
                sprite =>
                {
                    if (sprite != null)
                    {
                        sprite.gameObject.SetActive(false);
                    }
                },
                sprite =>
                {
                    if (sprite != null)
                    {
                        Destroy(sprite.gameObject);
                    }
                },
                collectionCheck: false,
                defaultCapacity: 16,
                maxSize: MaxOndas);

            if (_microaspersor != null)
            {
                _microaspersor.RafagaLanzada += AlLanzarRafaga;
            }

            if (_generador != null)
            {
                _generador.EventoTerminado += AlTerminarEvento;
            }
        }

        private void OnDestroy()
        {
            if (_microaspersor != null)
            {
                _microaspersor.RafagaLanzada -= AlLanzarRafaga;
            }

            if (_generador != null)
            {
                _generador.EventoTerminado -= AlTerminarEvento;
            }

            _chorros.Clear();
            _ondas.Clear();
            _particulas.Clear();
        }

        private void Update()
        {
            if (_partida == null)
            {
                return;
            }

            var dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            ActualizarChorros(dt);
            ActualizarOndas(dt);
            ActualizarParticulas(dt);
        }

        private void AlLanzarRafaga(RafagaDeRiego rafaga)
        {
            if (_mapa == null || _poolGotas == null || rafaga == null || rafaga.CasillasAfectadas.Count == 0)
            {
                return;
            }

            var origen = _mapa.CentroDe(rafaga.Estacion.Posicion);
            CrearOnda(origen, 0.16f, 0.44f, 0.16f, ColorBoquilla);

            var gotasPorCasilla = rafaga.CasillasAfectadas.Count > 6 ? 2 : 3;
            for (var i = 0; i < rafaga.CasillasAfectadas.Count; i++)
            {
                var casilla = rafaga.CasillasAfectadas[i];
                var destino = _mapa.CentroDe(casilla);
                var esEvento = ContienePosicion(rafaga.CasillasDeEventos, casilla);
                LanzarChorroACelda(origen, destino, gotasPorCasilla, esEvento);
            }

            MostrarRecompensaSiCorresponde(rafaga, origen);
        }

        private void AlTerminarEvento(EventoEstres evento, Vector3 posicionMundo, bool fueNeutralizado)
        {
            if (!fueNeutralizado || _poolGotas == null || _poolDestellos == null)
            {
                return;
            }

            // Expanding emerald ring + inner gold flash give clear visual confirmation of neutralization.
            CrearOnda(posicionMundo, 0.2f, 1.15f, 0.32f, ColorPopNeutralizado);
            CrearOnda(posicionMundo, 0.12f, 0.72f, 0.22f, ColorChispaDorada);

            const int cantidadChispas = 8;
            var anguloBase = Random.Range(0f, 360f);
            for (var i = 0; i < cantidadChispas; i++)
            {
                var grados = anguloBase + (i * (360f / cantidadChispas)) + Random.Range(-10f, 10f);
                var rad = grados * Mathf.Deg2Rad;
                var direccion = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
                var color = i % 2 == 0 ? ColorPopNeutralizado : ColorChispaDorada;
                var distancia = Random.Range(0.72f, 1.02f);
                CrearParticulaRadial(posicionMundo, direccion, distancia, 0.38f, 0.22f, color);
            }

            if (_avisos != null)
            {
                _avisos.Mostrar(
                    "¡Neutralizado!",
                    posicionMundo + new Vector3(0f, ElevacionAvisoNeutralizado, 0f),
                    AvisosFlotantesDeMundo.ColorNeutralizado);
            }
        }

        private void LanzarChorroACelda(Vector3 origen, Vector3 destino, int cantidadGotas, bool esEvento)
        {
            var delta = destino - origen;
            var perpendicular = delta.sqrMagnitude > 0.0001f
                ? new Vector3(-delta.y, delta.x, 0f).normalized
                : Vector3.up;
            var color = esEvento ? ColorChorroEvento : ColorChorroPlantin;

            for (var i = 0; i < cantidadGotas; i++)
            {
                if (_chorros.Count >= MaxChorros)
                {
                    break;
                }

                var sprite = _poolGotas.Get();
                sprite.transform.position = origen;
                sprite.color = color;
                sprite.enabled = i == 0;

                var signoArco = i % 2 == 0 ? 1f : -1f;
                var altura = i == 0 ? 0.14f : 0.22f * signoArco;
                _chorros.Add(new ChorroActivo
                {
                    Sprite = sprite,
                    Origen = origen,
                    Destino = destino,
                    Perpendicular = perpendicular,
                    AlturaArco = altura,
                    Edad = -(i * RetrasoEntreGotas),
                    Duracion = DuracionChorroBase + (i * 0.02f),
                    ColorBase = color,
                    GenerarSalpicadura = i == 0,
                    EsEvento = esEvento,
                });
            }
        }

        private void CrearSalpicadura(Vector3 posicion, bool esEvento)
        {
            var escalaFinal = esEvento ? 0.68f : 0.54f;
            var color = esEvento ? ColorChorroEvento : ColorSalpicadura;
            CrearOnda(posicion, 0.14f, escalaFinal, 0.2f, new Color(color.r, color.g, color.b, 0.65f));

            const int gotasSalpicadura = 3;
            var anguloBase = Random.Range(0f, 360f);
            for (var i = 0; i < gotasSalpicadura; i++)
            {
                var rad = (anguloBase + (i * (360f / gotasSalpicadura))) * Mathf.Deg2Rad;
                var direccion = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
                CrearParticulaRadial(posicion, direccion, esEvento ? 0.42f : 0.34f, 0.22f, 0.14f, color);
            }
        }

        private void CrearOnda(Vector3 posicion, float escalaInicial, float escalaFinal, float duracion, Color color)
        {
            if (_ondas.Count >= MaxOndas || _poolDestellos == null)
            {
                return;
            }

            var sprite = _poolDestellos.Get();
            sprite.transform.position = posicion;
            sprite.transform.rotation = Quaternion.identity;
            sprite.transform.localScale = Vector3.one * escalaInicial;
            sprite.color = color;

            _ondas.Add(new OndaActiva
            {
                Sprite = sprite,
                Edad = 0f,
                Duracion = duracion,
                EscalaInicial = escalaInicial,
                EscalaFinal = escalaFinal,
                ColorBase = color,
            });
        }

        private void CrearParticulaRadial(
            Vector3 origen,
            Vector3 direccion,
            float distancia,
            float duracion,
            float escalaInicial,
            Color color)
        {
            if (_particulas.Count >= MaxParticulas || _poolGotas == null)
            {
                return;
            }

            var sprite = _poolGotas.Get();
            sprite.transform.position = origen;
            var angulo = (Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg) + 90f;
            sprite.transform.rotation = Quaternion.Euler(0f, 0f, angulo);
            sprite.transform.localScale = new Vector3(escalaInicial * 0.8f, escalaInicial * 1.15f, 1f);
            sprite.color = color;

            _particulas.Add(new ParticulaRadialActiva
            {
                Sprite = sprite,
                Origen = origen,
                Direccion = direccion,
                Distancia = distancia,
                Edad = 0f,
                Duracion = duracion,
                EscalaInicial = escalaInicial,
                ColorBase = color,
            });
        }

        private void ActualizarChorros(float dt)
        {
            for (var i = _chorros.Count - 1; i >= 0; i--)
            {
                var chorro = _chorros[i];
                chorro.Edad += dt;
                if (chorro.Edad < 0f)
                {
                    _chorros[i] = chorro;
                    continue;
                }

                if (chorro.Edad >= chorro.Duracion)
                {
                    _poolGotas.Release(chorro.Sprite);
                    _chorros.RemoveAt(i);
                    if (chorro.GenerarSalpicadura)
                    {
                        CrearSalpicadura(chorro.Destino, chorro.EsEvento);
                    }

                    continue;
                }

                if (!chorro.Sprite.enabled)
                {
                    chorro.Sprite.enabled = true;
                }

                var t = chorro.Edad / chorro.Duracion;
                var arco = Mathf.Sin(t * Mathf.PI) * chorro.AlturaArco;
                var posicion = Vector3.Lerp(chorro.Origen, chorro.Destino, t) + (chorro.Perpendicular * arco);
                var tangente = (chorro.Destino - chorro.Origen) + (chorro.Perpendicular * (Mathf.Cos(t * Mathf.PI) * Mathf.PI * chorro.AlturaArco));

                var transformGota = chorro.Sprite.transform;
                transformGota.position = posicion;
                if (tangente.sqrMagnitude > 0.0001f)
                {
                    // SpritesProcedurales.Gota() points its narrow tail up (+Y), so +90 deg lets the rounded drop lead.
                    var angulo = (Mathf.Atan2(tangente.y, tangente.x) * Mathf.Rad2Deg) + 90f;
                    transformGota.rotation = Quaternion.Euler(0f, 0f, angulo);
                }

                var pulso = 0.85f + (0.25f * Mathf.Sin(t * Mathf.PI));
                transformGota.localScale = new Vector3(0.14f * pulso, 0.28f * pulso, 1f);
                var color = chorro.ColorBase;
                color.a = chorro.ColorBase.a * (1f - (0.25f * t));
                chorro.Sprite.color = color;

                _chorros[i] = chorro;
            }
        }

        private void ActualizarOndas(float dt)
        {
            for (var i = _ondas.Count - 1; i >= 0; i--)
            {
                var onda = _ondas[i];
                onda.Edad += dt;
                if (onda.Edad >= onda.Duracion)
                {
                    _poolDestellos.Release(onda.Sprite);
                    _ondas.RemoveAt(i);
                    continue;
                }

                var t = onda.Edad / onda.Duracion;
                var curva = 1f - ((1f - t) * (1f - t));
                var escala = Mathf.Lerp(onda.EscalaInicial, onda.EscalaFinal, curva);
                onda.Sprite.transform.localScale = Vector3.one * escala;
                var color = onda.ColorBase;
                color.a = onda.ColorBase.a * (1f - t);
                onda.Sprite.color = color;

                _ondas[i] = onda;
            }
        }

        private void ActualizarParticulas(float dt)
        {
            for (var i = _particulas.Count - 1; i >= 0; i--)
            {
                var particula = _particulas[i];
                particula.Edad += dt;
                if (particula.Edad >= particula.Duracion)
                {
                    _poolGotas.Release(particula.Sprite);
                    _particulas.RemoveAt(i);
                    continue;
                }

                var t = particula.Edad / particula.Duracion;
                var curva = 1f - Mathf.Pow(1f - t, 3f);
                particula.Sprite.transform.position = particula.Origen + (particula.Direccion * (particula.Distancia * curva));
                var escala = particula.EscalaInicial * (1f - (0.45f * t));
                particula.Sprite.transform.localScale = new Vector3(escala * 0.8f, escala * 1.15f, 1f);
                var color = particula.ColorBase;
                color.a = particula.ColorBase.a * (1f - t);
                particula.Sprite.color = color;

                _particulas[i] = particula;
            }
        }

        private SpriteRenderer CrearGota() =>
            FabricaDeSprites.Crear(
                _partida,
                "Efecto gota de riego",
                SpritesProcedurales.Gota(),
                OrdenDeDibujo.EfectoRiego);

        private SpriteRenderer CrearDestello() =>
            FabricaDeSprites.Crear(
                _partida,
                "Efecto destello",
                _partida.SpriteCirculo,
                OrdenDeDibujo.EfectoImpacto);

        private void MostrarRecompensaSiCorresponde(RafagaDeRiego rafaga, Vector3 posicionEstacion)
        {
            if (_avisos == null)
            {
                return;
            }

            var recompensa = rafaga.RecompensaObtenida;
            if (recompensa.Agua <= 0 && recompensa.Energia <= 0)
            {
                return;
            }

            var posicionAviso = rafaga.CasillasDeEventos.Count > 0
                ? _mapa.CentroDe(rafaga.CasillasDeEventos[0])
                : posicionEstacion;
            _avisos.Mostrar(
                FormatearRecompensa(recompensa),
                posicionAviso + new Vector3(0f, ElevacionAvisoNeutralizado, 0f),
                AvisosFlotantesDeMundo.ColorRecompensa);
        }

        private static string FormatearRecompensa(Costo recompensa)
        {
            if (recompensa.Agua > 0 && recompensa.Energia > 0)
            {
                return $"+{recompensa.Agua} agua · +{recompensa.Energia} energía";
            }

            return recompensa.Agua > 0 ? $"+{recompensa.Agua} agua" : $"+{recompensa.Energia} energía";
        }

        private static bool ContienePosicion(IReadOnlyList<Posicion> posiciones, Posicion buscada)
        {
            for (var i = 0; i < posiciones.Count; i++)
            {
                if (posiciones[i] == buscada)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
