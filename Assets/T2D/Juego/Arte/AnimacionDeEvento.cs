#nullable enable
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 6. Draws a pooled stress event with its illustration on a child sprite and gives each kind its own
    /// motion: a thermal pulse with a glow ring (heat wave), a fast cyclone spin with a flutter (wind) and an
    /// ominous bob with a slow counter-spin (dehydration). It also leaves a light trail through
    /// <see cref="EstelaDeEventos"/>. The root keeps its scale, so the reach disc stays exact.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AnimacionDeEvento : MonoBehaviour
    {
        private const float GiroViento = -240f;
        private const float GiroDeshidratacion = 40f;

        private static readonly Color ColorHalo = new Color(1f, 0.55f, 0.15f, 1f);

        private SpriteRenderer? _ilustracion;
        private SpriteRenderer? _halo;
        private EstelaDeEventos? _estela;
        private Sprite? _spriteRespaldo;
        private EstiloDeEvento _estilo;
        private float _tiempo;
        private float _proximaEstela;
        private Vector3 _ultimaPosicion;
        private Vector3 _direccion = Vector3.right;

        /// <summary>Called once per pooled instance: moves the drawing to a child and hides the root sprite.</summary>
        public void Configurar(Partida partida, SpriteRenderer cuerpo)
        {
            _spriteRespaldo = cuerpo.sprite;
            _ilustracion = FabricaDeSprites.Crear(transform, partida.MaterialSprites, "Ilustración", cuerpo.sprite, OrdenDeDibujo.Evento);
            _ilustracion.gameObject.SetActive(true);
            _halo = FabricaDeSprites.Crear(transform, partida.MaterialSprites, "Halo", partida.SpriteCirculo, OrdenDeDibujo.HaloEvento);
            cuerpo.enabled = false;
            partida.TryGetComponent(out _estela);
        }

        /// <summary>Starts the motion of a new walk; without an illustration the prefab disc is tinted with <paramref name="color"/>.</summary>
        public void Iniciar(EstiloDeEvento estilo, Sprite? ilustracion, Color color)
        {
            if (_ilustracion == null || _halo == null)
            {
                return;
            }

            _estilo = estilo;
            _tiempo = 0f;
            _proximaEstela = 0f;
            _ultimaPosicion = transform.position;
            _ilustracion.sprite = ilustracion != null ? ilustracion : _spriteRespaldo;
            _ilustracion.color = ilustracion != null ? Color.white : color;
            _ilustracion.transform.localPosition = Vector3.zero;
            _ilustracion.transform.localRotation = Quaternion.identity;
            _ilustracion.transform.localScale = Vector3.one;
            _halo.gameObject.SetActive(estilo == EstiloDeEvento.OlaDeCalor);
        }

        private void Update()
        {
            // Time.deltaTime is 0 while paused, so the motion and the trail freeze with the match.
            var dt = Time.deltaTime;
            if (_ilustracion == null || dt <= 0f)
            {
                return;
            }

            _tiempo += dt;
            var delta = transform.position - _ultimaPosicion;
            if (delta.sqrMagnitude > 1e-6f)
            {
                _direccion = delta.normalized;
            }

            _ultimaPosicion = transform.position;
            Mover(_ilustracion.transform, dt);
            EmitirEstela();
        }

        private void Mover(Transform dibujo, float dt)
        {
            // Offsets are given in world units; the event object is scaled down.
            var escala = Mathf.Max(0.01f, transform.lossyScale.x);
            switch (_estilo)
            {
                case EstiloDeEvento.OlaDeCalor:
                    var pulso = Mathf.Sin(_tiempo * 4.2f);
                    dibujo.localScale = Vector3.one * (1f + (0.08f * pulso));
                    dibujo.Rotate(0f, 0f, 12f * dt);
                    PulsarHalo(0.5f + (0.5f * Mathf.Sin((_tiempo * 4.2f) - 0.8f)));
                    break;
                case EstiloDeEvento.Viento:
                    dibujo.Rotate(0f, 0f, GiroViento * dt);
                    var lateral = new Vector3(-_direccion.y, _direccion.x, 0f);
                    dibujo.localPosition = lateral * (Mathf.Sin(_tiempo * 11f) * 0.035f / escala);
                    break;
                case EstiloDeEvento.Deshidratacion:
                    dibujo.Rotate(0f, 0f, GiroDeshidratacion * dt);
                    dibujo.localPosition = new Vector3(0f, Mathf.Sin(_tiempo * 2.6f) * 0.035f / escala, 0f);
                    dibujo.localScale = Vector3.one * (1f + (0.05f * Mathf.Sin(_tiempo * 3.1f)));
                    break;
                default:
                    dibujo.localScale = Vector3.one * (1f + (0.04f * Mathf.Sin(_tiempo * 3f)));
                    break;
            }
        }

        private void PulsarHalo(float pulso)
        {
            if (_halo == null)
            {
                return;
            }

            _halo.transform.localScale = Vector3.one * (1.05f + (0.35f * pulso));
            _halo.color = new Color(ColorHalo.r, ColorHalo.g, ColorHalo.b, 0.12f + (0.18f * pulso));
        }

        private void EmitirEstela()
        {
            if (_estela == null || _tiempo < _proximaEstela)
            {
                return;
            }

            _proximaEstela = _tiempo + EstelaDeEventos.IntervaloDe(_estilo);
            _estela.Emitir(_estilo, transform.position, _direccion);
        }
    }
}
