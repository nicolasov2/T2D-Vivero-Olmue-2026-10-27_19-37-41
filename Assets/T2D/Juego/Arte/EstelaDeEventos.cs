#nullable enable
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 6. Shared pool of tiny trail sprites left behind by stress events: rising embers for heat waves,
    /// thin streaks for wind and slow dust puffs for dehydration. Capped so busy waves never clutter the board.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida))]
    public sealed class EstelaDeEventos : MonoBehaviour, IParteDePartida
    {
        private const int MaxParticulas = 120;

        private static readonly Color ColorBrasa = new Color(1f, 0.62f, 0.18f, 0.85f);
        private static readonly Color ColorBrasaClara = new Color(1f, 0.86f, 0.4f, 0.85f);
        private static readonly Color ColorRafaga = new Color(0.88f, 0.95f, 1f, 0.55f);
        private static readonly Color ColorPolvo = new Color(0.9f, 0.76f, 0.48f, 0.42f);

        private readonly List<ParticulaDeEstela> _activas = new List<ParticulaDeEstela>(MaxParticulas);
        private Partida? _partida;
        private ObjectPool<SpriteRenderer>? _pool;

        /// <summary>Seconds between two trail sprites of one event of the given kind.</summary>
        public static float IntervaloDe(EstiloDeEvento estilo) => estilo switch
        {
            EstiloDeEvento.OlaDeCalor => 0.07f,
            EstiloDeEvento.Viento => 0.06f,
            EstiloDeEvento.Deshidratacion => 0.1f,
            _ => float.PositiveInfinity,
        };

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _pool = new ObjectPool<SpriteRenderer>(
                () => FabricaDeSprites.Crear(partida, "Estela de evento", partida.SpriteCirculo, OrdenDeDibujo.EstelaEvento),
                sprite => sprite.gameObject.SetActive(true),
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
                defaultCapacity: 48,
                maxSize: MaxParticulas);
        }

        /// <summary>Leaves one trail sprite of <paramref name="estilo"/> behind an event moving along <paramref name="direccion"/>.</summary>
        public void Emitir(EstiloDeEvento estilo, Vector3 posicion, Vector3 direccion)
        {
            if (_partida == null || _pool == null || _activas.Count >= MaxParticulas || estilo == EstiloDeEvento.Generico)
            {
                return;
            }

            var lateral = new Vector3(-direccion.y, direccion.x, 0f);
            var sprite = _pool.Get();
            var particula = new ParticulaDeEstela { Sprite = sprite };
            sprite.transform.rotation = Quaternion.identity;
            switch (estilo)
            {
                case EstiloDeEvento.OlaDeCalor:
                    sprite.sprite = _partida.SpriteCirculo;
                    sprite.transform.position = posicion + (Vector3)(Random.insideUnitCircle * 0.15f);
                    particula.Velocidad = new Vector3(Random.Range(-0.08f, 0.08f), Random.Range(0.25f, 0.45f), 0f);
                    particula.EscalaInicial = Vector2.one * 0.06f;
                    particula.EscalaFinal = Vector2.one * 0.015f;
                    particula.Color = Color.Lerp(ColorBrasa, ColorBrasaClara, Random.value);
                    particula.Vida = Random.Range(0.55f, 0.8f);
                    break;
                case EstiloDeEvento.Viento:
                    sprite.sprite = _partida.SpriteCuadrado;
                    sprite.transform.position = posicion - (direccion * 0.22f) + (lateral * Random.Range(-0.22f, 0.22f));
                    sprite.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg);
                    particula.Velocidad = -direccion * Random.Range(0.35f, 0.6f);
                    particula.EscalaInicial = new Vector2(0.22f, 0.022f);
                    particula.EscalaFinal = new Vector2(0.08f, 0.012f);
                    particula.Color = ColorRafaga;
                    particula.Vida = Random.Range(0.4f, 0.55f);
                    break;
                default:
                    sprite.sprite = _partida.SpriteCirculo;
                    sprite.transform.position = posicion + (Vector3)(Random.insideUnitCircle * 0.2f);
                    particula.Velocidad = ((Vector3)(Random.insideUnitCircle * Random.Range(0.05f, 0.15f))) - (direccion * 0.1f);
                    particula.EscalaInicial = Vector2.one * 0.05f;
                    particula.EscalaFinal = Vector2.one * 0.13f;
                    particula.Color = ColorPolvo;
                    particula.Vida = Random.Range(0.8f, 1.1f);
                    break;
            }

            particula.Pintar(0f);
            _activas.Add(particula);
        }

        private void Update()
        {
            // Time.deltaTime is 0 while paused, so trails freeze with the match.
            var dt = Time.deltaTime;
            if (_pool == null || dt <= 0f)
            {
                return;
            }

            for (var i = _activas.Count - 1; i >= 0; i--)
            {
                var particula = _activas[i];
                particula.Edad += dt;
                if (particula.Sprite == null || particula.Edad >= particula.Vida)
                {
                    if (particula.Sprite != null)
                    {
                        _pool.Release(particula.Sprite);
                    }

                    _activas[i] = _activas[_activas.Count - 1];
                    _activas.RemoveAt(_activas.Count - 1);
                    continue;
                }

                particula.Sprite.transform.position += particula.Velocidad * dt;
                particula.Pintar(particula.Edad / particula.Vida);
                _activas[i] = particula;
            }
        }
    }
}
