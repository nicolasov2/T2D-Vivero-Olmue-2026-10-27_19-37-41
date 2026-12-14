#nullable enable
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 6. A fixed pool of faint sunlight motes drifting up over the Olmué valley board. Each mote wraps
    /// back to the bottom when it leaves the top, so no object is created after the match starts.
    /// </summary>
    internal sealed class MotasDeAmbiente
    {
        private const int Cantidad = 18;
        private const float DistanciaDeFundido = 0.8f;

        private static readonly Color ColorLuz = new Color(1f, 0.94f, 0.74f, 1f);

        private readonly SpriteRenderer[] _motas = new SpriteRenderer[Cantidad];
        private readonly Vector2[] _velocidades = new Vector2[Cantidad];
        private readonly float[] _fases = new float[Cantidad];
        private readonly float[] _opacidades = new float[Cantidad];
        private readonly Rect _limites;
        private float _tiempo;

        /// <summary>Creates the motes scattered over <paramref name="limites"/> (world rectangle of the cells).</summary>
        public MotasDeAmbiente(Partida partida, Rect limites)
        {
            _limites = limites;
            for (var i = 0; i < Cantidad; i++)
            {
                var mota = FabricaDeSprites.Crear(partida, "Mota de luz", partida.SpriteCirculo, OrdenDeDibujo.Ambiente);
                var lado = Random.Range(0.035f, 0.085f);
                mota.transform.localScale = new Vector3(lado, lado, 1f);
                mota.transform.position = new Vector3(
                    Random.Range(limites.xMin, limites.xMax),
                    Random.Range(limites.yMin, limites.yMax),
                    0f);
                _velocidades[i] = new Vector2(Random.Range(-0.05f, 0.05f), Random.Range(0.05f, 0.12f));
                _fases[i] = Random.Range(0f, Mathf.PI * 2f);
                _opacidades[i] = Random.Range(0.07f, 0.17f);
                mota.gameObject.SetActive(true);
                _motas[i] = mota;
            }

            Actualizar(0f);
        }

        /// <summary>Drifts every mote; a zero step (pause) leaves them still.</summary>
        public void Actualizar(float dt)
        {
            _tiempo += dt;
            for (var i = 0; i < Cantidad; i++)
            {
                var mota = _motas[i];
                if (mota == null)
                {
                    continue;
                }

                var posicion = mota.transform.position;
                posicion.x += (_velocidades[i].x + (Mathf.Sin((_tiempo * 0.7f) + _fases[i]) * 0.04f)) * dt;
                posicion.y += _velocidades[i].y * dt;
                if (posicion.y > _limites.yMax)
                {
                    posicion.y = _limites.yMin;
                    posicion.x = Random.Range(_limites.xMin, _limites.xMax);
                }

                posicion.x = Mathf.Repeat(posicion.x - _limites.xMin, _limites.width) + _limites.xMin;
                mota.transform.position = posicion;

                // Fade in at the bottom and out at the top so wrapping never pops.
                var borde = Mathf.Min(posicion.y - _limites.yMin, _limites.yMax - posicion.y);
                var fundido = Mathf.Clamp01(borde / DistanciaDeFundido);
                var titileo = 0.6f + (0.4f * Mathf.Sin((_tiempo * 1.3f) + (_fases[i] * 3f)));
                mota.color = new Color(ColorLuz.r, ColorLuz.g, ColorLuz.b, _opacidades[i] * titileo * fundido);
            }
        }
    }
}
