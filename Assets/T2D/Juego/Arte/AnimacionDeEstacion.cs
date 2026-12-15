#nullable enable
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 6. Moves the head (lens) of a placed station: a slow scanning sweep while it is operating, easing
    /// to a stop when it goes out of service or the match is paused, and a short recoil kick on every
    /// irrigation burst it fires. Only the head moves, so the integrity bar keeps its size.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AnimacionDeEstacion : MonoBehaviour
    {
        private const float AmplitudEscaneo = 32f;
        private const float VelocidadEscaneo = 1.9f;
        private const float VelocidadArranque = 2.5f;
        private const float DuracionRetroceso = 0.28f;
        private const float EscalaPulso = 0.2f;
        private const float DistanciaRetroceso = 0.06f;
        private const float GiroRetroceso = 7f;

        private Estacion? _estacion;
        private Transform? _cabeza;
        private Vector3 _escalaBase;
        private Vector3 _posicionBase;
        private float _anguloBase;
        private float _fase;
        private float _actividad;
        private float _retroceso;

        /// <summary>Binds the animation to its station and head; without a head nothing moves.</summary>
        public void Configurar(Estacion estacion, Transform? cabeza)
        {
            _estacion = estacion;
            _cabeza = cabeza;
            if (cabeza == null)
            {
                return;
            }

            _escalaBase = cabeza.localScale;
            _posicionBase = cabeza.localPosition;

            // Each station starts facing one of four directions and at its own phase, so a row of
            // cameras does not sweep in lockstep.
            var semilla = Mathf.Abs((estacion.Posicion.X * 73) + (estacion.Posicion.Y * 37));
            _anguloBase = (semilla % 4) * 90f;
            _fase = (semilla % 7) * 0.9f;
            _actividad = estacion.EstaOperativa ? 1f : 0f;
            Aplicar();
        }

        /// <summary>Plays the recoil kick of an irrigation burst.</summary>
        public void Disparar()
        {
            if (_estacion != null && _estacion.EstaOperativa)
            {
                _retroceso = 1f;
            }
        }

        private void Update()
        {
            var dt = Time.deltaTime;
            if (_estacion == null || _cabeza == null || dt <= 0f)
            {
                return;
            }

            _actividad = Mathf.MoveTowards(_actividad, _estacion.EstaOperativa ? 1f : 0f, dt * VelocidadArranque);
            _fase += dt * VelocidadEscaneo * _actividad;
            _retroceso = Mathf.MoveTowards(_retroceso, 0f, dt / DuracionRetroceso);
            Aplicar();
        }

        private void Aplicar()
        {
            if (_cabeza == null)
            {
                return;
            }

            // Quadratic falloff makes the kick snap out and settle quickly.
            var golpe = _retroceso * _retroceso;
            var angulo = _anguloBase + (Mathf.Sin(_fase) * AmplitudEscaneo) + (golpe * GiroRetroceso);
            _cabeza.localRotation = Quaternion.Euler(0f, 0f, angulo);
            _cabeza.localScale = _escalaBase * (1f + (EscalaPulso * golpe));

            // The lens faces local +X, so the recoil pushes the head the other way.
            var radianes = angulo * Mathf.Deg2Rad;
            var atras = new Vector3(-Mathf.Cos(radianes), -Mathf.Sin(radianes), 0f);
            _cabeza.localPosition = _posicionBase + (atras * (DistanciaRetroceso * golpe));
        }
    }
}
