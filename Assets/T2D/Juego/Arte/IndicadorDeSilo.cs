#nullable enable
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 6. Light over the silo cell (1750): a gentle cyan shimmer while the tank is healthy and a warm
    /// crimson pulse with an outline once its water drops below <see cref="UmbralAguaBaja"/>.
    /// </summary>
    internal sealed class IndicadorDeSilo
    {
        /// <summary>Fraction of water under which the silo pulses as an alarm.</summary>
        public const float UmbralAguaBaja = 0.3f;

        private const float VelocidadTransicion = 2f;

        private static readonly Color ColorAlarma = new Color(0.86f, 0.14f, 0.1f, 1f);
        private static readonly Color ColorBrillo = new Color(0.55f, 0.92f, 1f, 1f);

        private readonly Silo _silo;
        private readonly SpriteRenderer _halo;
        private readonly SpriteRenderer _anillo;
        private float _tiempo;
        private float _alarma;

        /// <summary>Creates the glow and the outline centred on the silo.</summary>
        public IndicadorDeSilo(Partida partida, Vector3 centro)
        {
            _silo = partida.Nivel.Silo;
            _halo = FabricaDeSprites.Crear(partida, "Brillo del silo", partida.SpriteCirculo, OrdenDeDibujo.IndicadorSilo);
            _halo.transform.position = centro;
            _halo.gameObject.SetActive(true);
            _anillo = FabricaDeSprites.Crear(partida, "Alarma del silo", partida.SpriteMarco, OrdenDeDibujo.IndicadorSilo);
            _anillo.transform.position = centro;
            _alarma = EstaBajo(_silo) ? 1f : 0f;
            Actualizar(0f);
        }

        /// <summary>True when the silo has less water than the alarm threshold.</summary>
        public static bool EstaBajo(Silo silo) => silo.Fraccion < UmbralAguaBaja;

        /// <summary>Advances the shimmer or the alarm pulse; a zero step (pause) freezes it.</summary>
        public void Actualizar(float dt)
        {
            if (_halo == null || _anillo == null)
            {
                return;
            }

            _tiempo += dt;
            _alarma = Mathf.MoveTowards(_alarma, EstaBajo(_silo) ? 1f : 0f, dt * VelocidadTransicion);
            var pulso = 0.5f + (0.5f * Mathf.Sin(_tiempo * 5.5f));
            var brillo = 0.5f + (0.5f * Mathf.Sin(_tiempo * 1.7f));

            var color = Color.Lerp(ColorBrillo, ColorAlarma, _alarma);
            color.a = Mathf.Lerp(0.05f + (0.07f * brillo), 0.16f + (0.24f * pulso), _alarma);
            _halo.color = color;
            var escala = Mathf.Lerp(0.78f + (0.04f * brillo), 0.95f + (0.12f * pulso), _alarma);
            _halo.transform.localScale = new Vector3(escala, escala, 1f);

            _anillo.gameObject.SetActive(_alarma > 0.01f);
            _anillo.color = new Color(ColorAlarma.r, ColorAlarma.g, ColorAlarma.b, _alarma * (0.45f + (0.5f * pulso)));
            var escalaAnillo = 1f + (0.06f * pulso);
            _anillo.transform.localScale = new Vector3(escalaAnillo, escalaAnillo, 1f);
        }
    }
}
