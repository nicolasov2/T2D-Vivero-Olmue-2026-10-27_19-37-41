#nullable enable
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Bridges in-match domain and gameplay events to <see cref="GestorDeAudio"/> so every station
    /// action, irrigation burst, event neutralization, silo hit, and match outcome plays its SFX.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Partida))]
    public sealed class AdaptadorAudioDePartida : MonoBehaviour, IParteDePartida
    {
        private Partida? _partida;
        private VistaMicroaspersor? _microaspersor;
        private GeneradorDeEventos? _generador;
        private GestorDeAudio? _gestor;
        private bool _finDePartidaReproducido;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _finDePartidaReproducido = false;
            _gestor = GestorDeAudio.AsegurarInstancia();
            _gestor.AsegurarMusicaEnCurso();

            TryGetComponent(out _microaspersor);
            TryGetComponent(out _generador);

            var nivel = partida.Nivel;
            if (nivel != null)
            {
                nivel.Construccion.EstacionColocada += AlColocarEstacion;
                nivel.Construccion.EstacionDesmantelada += AlDesmantelarEstacion;
                nivel.Construccion.EstacionReparada += AlRepararEstacion;
                nivel.Silo.DanioRecibido += AlRecibirDanioEnSilo;
                nivel.Estado.Cambio += AlCambiarFase;
            }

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
            if (_partida != null && _partida.Nivel != null)
            {
                var nivel = _partida.Nivel;
                nivel.Construccion.EstacionColocada -= AlColocarEstacion;
                nivel.Construccion.EstacionDesmantelada -= AlDesmantelarEstacion;
                nivel.Construccion.EstacionReparada -= AlRepararEstacion;
                nivel.Silo.DanioRecibido -= AlRecibirDanioEnSilo;
                nivel.Estado.Cambio -= AlCambiarFase;
            }

            if (_microaspersor != null)
            {
                _microaspersor.RafagaLanzada -= AlLanzarRafaga;
            }

            if (_generador != null)
            {
                _generador.EventoTerminado -= AlTerminarEvento;
            }
        }

        private void AlColocarEstacion(Estacion _) => _gestor?.ReproducirSfx(TipoSfx.ColocarEstacion);

        private void AlDesmantelarEstacion(Estacion _) => _gestor?.ReproducirSfx(TipoSfx.DesmantelarEstacion);

        private void AlRepararEstacion(Estacion _, Costo __) => _gestor?.ReproducirSfx(TipoSfx.RepararEstacion);

        private void AlLanzarRafaga(RafagaDeRiego _) => _gestor?.ReproducirSfx(TipoSfx.Riego);

        private void AlTerminarEvento(EventoEstres _, Vector3 __, bool fueNeutralizado)
        {
            if (fueNeutralizado)
            {
                _gestor?.ReproducirSfx(TipoSfx.EventoNeutralizado);
            }
        }

        private void AlRecibirDanioEnSilo(int _) => _gestor?.ReproducirSfx(TipoSfx.DanioAlSilo);

        private void AlCambiarFase(FasePartida fase)
        {
            if (_finDePartidaReproducido)
            {
                return;
            }

            if (fase == FasePartida.Victoria)
            {
                _finDePartidaReproducido = true;
                _gestor?.ReproducirSfx(TipoSfx.Victoria);
            }
            else if (fase == FasePartida.Derrota)
            {
                _finDePartidaReproducido = true;
                _gestor?.ReproducirSfx(TipoSfx.Derrota);
            }
        }
    }
}
