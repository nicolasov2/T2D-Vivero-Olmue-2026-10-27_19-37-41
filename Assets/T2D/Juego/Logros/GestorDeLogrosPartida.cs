using System;
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>Connects match events to the in-memory achievement registry.</summary>
    [RequireComponent(typeof(Partida), typeof(VistaMicroaspersor))]
    public sealed class GestorDeLogrosPartida : MonoBehaviour, IParteDePartida
    {
        [SerializeField] private CatalogoLogrosSO catalogo;

        private readonly RegistroDeLogros _registro = new RegistroDeLogros();
        private Partida _partida;
        private VistaMicroaspersor _microaspersor;
        private int _eventosNeutralizadosProcesados;
        private bool _inicializado;

        public event Action<Logro> LogroDesbloqueado;

        public IReadOnlyList<Logro> Logros => _registro.Logros;

        public void Inicializar(Partida partida)
        {
            _partida = partida;
            var definiciones = catalogo != null ? catalogo.Logros : CatalogoLogrosSO.CrearPredeterminados();
            if (catalogo == null)
            {
                Debug.LogWarning("[T2D] GestorDeLogrosPartida sin catálogo asignado: se usará el catálogo predeterminado.", this);
            }

            foreach (var definicion in definiciones)
            {
                if (definicion == null)
                {
                    Debug.LogError("[T2D] El catálogo de logros contiene una definición vacía.", catalogo);
                    continue;
                }

                _registro.RegistrarLogro(definicion.CrearLogro());
            }

            _registro.LogroDesbloqueado += NotificarDesbloqueo;
            _partida.Nivel.Construccion.EstacionColocada += AlConstruirEstacion;
            _microaspersor = GetComponent<VistaMicroaspersor>();
            _eventosNeutralizadosProcesados = _microaspersor.EventosNeutralizados;
            _inicializado = true;
        }

        public Sprite IconoDe(Logro logro)
        {
            if (catalogo == null)
            {
                return null;
            }

            foreach (var definicion in catalogo.Logros)
            {
                if (definicion != null && definicion.Identificador == logro.Identificador)
                {
                    return definicion.Icono;
                }
            }

            return null;
        }

        /// <summary>Updates achievements listening for a game action.</summary>
        public void VerificarCondiciones(TipoCondicionLogro condicion, int cantidad = 1)
        {
            if (!_inicializado)
            {
                throw new InvalidOperationException("El gestor de logros debe inicializarse antes de registrar progreso.");
            }

            _registro.VerificarCondiciones(condicion, cantidad);
        }

        private void Update()
        {
            if (!_inicializado || _microaspersor == null)
            {
                return;
            }

            var neutralizados = _microaspersor.EventosNeutralizados;
            var nuevos = neutralizados - _eventosNeutralizadosProcesados;
            _eventosNeutralizadosProcesados = neutralizados;
            if (nuevos > 0)
            {
                VerificarCondiciones(TipoCondicionLogro.EventosNeutralizados, nuevos);
            }
        }

        private void AlConstruirEstacion(Estacion estacion) =>
            VerificarCondiciones(TipoCondicionLogro.EstacionesConstruidas);

        private void NotificarDesbloqueo(Logro logro) => LogroDesbloqueado?.Invoke(logro);

        private void OnDestroy()
        {
            if (_partida != null && _partida.Nivel != null)
            {
                _partida.Nivel.Construccion.EstacionColocada -= AlConstruirEstacion;
            }

            _registro.LogroDesbloqueado -= NotificarDesbloqueo;
        }
    }
}
