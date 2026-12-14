#nullable enable
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>Fase 6. One live trail sprite of <see cref="EstelaDeEventos"/>.</summary>
    internal struct ParticulaDeEstela
    {
        public SpriteRenderer Sprite;
        public Vector3 Velocidad;
        public Vector2 EscalaInicial;
        public Vector2 EscalaFinal;
        public Color Color;
        public float Edad;
        public float Vida;

        /// <summary>Scale and fade at <paramref name="t"/> (0 to 1 of its life): quick fade in, linear fade out.</summary>
        public readonly void Pintar(float t)
        {
            var escala = Vector2.Lerp(EscalaInicial, EscalaFinal, t);
            Sprite.transform.localScale = new Vector3(escala.x, escala.y, 1f);
            var color = Color;
            color.a *= Mathf.Clamp01(t * 6f) * (1f - t);
            Sprite.color = color;
        }
    }
}
