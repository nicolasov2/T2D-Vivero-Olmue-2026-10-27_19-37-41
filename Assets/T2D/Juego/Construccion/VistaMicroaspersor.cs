using System;
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;
using UnityEngine.Pool;

namespace T2D.Juego
{
    /// <summary>UT 1751. Advances precision irrigation and displays pooled water drops over affected cells.</summary>
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(Partida), typeof(VistaMapa), typeof(GeneradorDeEventos))]
    public sealed class VistaMicroaspersor : MonoBehaviour, IParteDePartida
    {
        private const float DuracionGota = 0.65f;
        private const float EscalaGota = 0.22f;

        private readonly Microaspersor _microaspersor = new Microaspersor();
        private readonly List<(SpriteRenderer sprite, float venceEn)> _gotasActivas =
            new List<(SpriteRenderer, float)>();

        [SerializeField] private Color colorGota = new Color(0.18f, 0.58f, 0.98f, 0.95f);
        [SerializeField, Min(1)] private int gotasIniciales = 32;

        private Partida _partida;
        private VistaMapa _mapa;
        private GeneradorDeEventos _generador;
        private ObjectPool<SpriteRenderer> _poolGotas;

        /// <summary>Raised for each precision irrigation burst launched by an operating station.</summary>
        public event Action<RafagaDeRiego> RafagaLanzada;

        /// <summary>Events neutralized by automatic irrigation in this match.</summary>
        public int EventosNeutralizados => _microaspersor.EventosNeutralizados;

        /// <inheritdoc />
        public void Inicializar(Partida partida)
        {
            _partida = partida;
            _mapa = GetComponent<VistaMapa>();
            _generador = GetComponent<GeneradorDeEventos>();
            _poolGotas = new ObjectPool<SpriteRenderer>(
                CrearGota,
                gota => gota.gameObject.SetActive(true),
                gota => gota.gameObject.SetActive(false),
                gota => Destroy(gota.gameObject),
                collectionCheck: true,
                defaultCapacity: gotasIniciales,
                maxSize: gotasIniciales * 4);
        }

        private void Update()
        {
            if (_partida == null || _partida.Nivel == null)
            {
                return;
            }

            ActualizarGotas();
            if (_partida.Nivel.Estado.Fase != FasePartida.EnCurso)
            {
                return;
            }

            var rafagas = _microaspersor.Avanzar(
                Time.deltaTime,
                _partida.Nivel.Pasillos.Pasillos,
                _partida.Nivel.Construccion.Estaciones,
                _generador.EventosActivos,
                _partida.Nivel.Creditos);
            foreach (var rafaga in rafagas)
            {
                foreach (var casilla in rafaga.CasillasAfectadas)
                {
                    MostrarGota(casilla);
                }

                RafagaLanzada?.Invoke(rafaga);
            }
        }

        private SpriteRenderer CrearGota()
        {
            var gota = FabricaDeSprites.Crear(
                _partida,
                "Gota de microaspersión",
                SpritesProcedurales.Gota(),
                OrdenDeDibujo.GotaRiego);
            gota.transform.localScale = Vector3.one * EscalaGota;
            gota.color = colorGota;
            return gota;
        }

        private void MostrarGota(Posicion posicion)
        {
            var gota = _poolGotas.Get();
            gota.transform.position = _mapa.CentroDe(posicion) + new Vector3(0f, 0.28f, 0f);
            _gotasActivas.Add((gota, Time.time + DuracionGota));
        }

        private void ActualizarGotas()
        {
            for (var i = _gotasActivas.Count - 1; i >= 0; i--)
            {
                if (Time.time < _gotasActivas[i].venceEn)
                {
                    continue;
                }

                _poolGotas.Release(_gotasActivas[i].sprite);
                _gotasActivas.RemoveAt(i);
            }
        }
    }
}
