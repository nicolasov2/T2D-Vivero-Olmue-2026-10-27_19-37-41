using System;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1688. Pooled visual of a stress event: advances the domain event every frame and returns to
    /// the pool when it reaches the silo. A faint disc shows the reach of its effect (1689, 1690).
    /// Fase 6: <see cref="AnimacionDeEvento"/> draws its illustration with per-kind motion and trail.
    /// </summary>
    [RequireComponent(typeof(SeguidorDeRuta), typeof(SpriteRenderer))]
    public sealed class VistaEventoEstres : MonoBehaviour
    {
        private const float OpacidadAlcance = 0.18f;
        private const float TamanoEtiquetaIntensidad = 22f;

        private Nivel _nivel;
        private VistaMapa _mapa;
        private Camera _camara;
        private EventoEstres _evento;
        private Action<VistaEventoEstres> _alTerminar;
        private SpriteRenderer _alcance;
        private AnimacionDeEvento _animacion;
        private GUIStyle _estiloIntensidad;

        /// <summary>Domain event bound to this pooled view, or null while it is available.</summary>
        public EventoEstres Evento => _evento;

        /// <summary>Called once when the pool creates the instance.</summary>
        public void Configurar(Partida partida)
        {
            _nivel = partida.Nivel;
            _mapa = partida.GetComponent<VistaMapa>();
            _camara = partida.Camara;
            if (partida.MaterialSprites != null)
            {
                GetComponent<SpriteRenderer>().sharedMaterial = partida.MaterialSprites;
            }

            _alcance = FabricaDeSprites.Crear(transform, partida.MaterialSprites, "Alcance", partida.SpriteCirculo, OrdenDeDibujo.Alcance);
            _animacion = gameObject.AddComponent<AnimacionDeEvento>();
            _animacion.Configurar(partida, GetComponent<SpriteRenderer>());
        }

        /// <summary>
        /// Starts a new walk; <paramref name="alTerminar"/> receives this view when it arrives. Without an
        /// <paramref name="ilustracion"/> the prefab disc is tinted with <paramref name="color"/>.
        /// </summary>
        public void Iniciar(EventoEstres evento, Color color, Sprite ilustracion, Action<VistaEventoEstres> alTerminar)
        {
            _evento = evento;
            _alTerminar = alTerminar;
            name = evento.Definicion.Nombre;
            GetComponent<SpriteRenderer>().color = color;
            MostrarAlcance(evento.Definicion.Efecto.Alcance, color);
            GetComponent<SeguidorDeRuta>().Seguir(evento.Recorrido, _mapa);
            _animacion.Iniciar(BibliotecaDeArte.EstiloDe(evento.Definicion.Efecto), ilustracion, color);
        }

        // The effect reaches every cell within Alcance (Chebyshev distance), so the disc spans
        // 2 * Alcance + 1 cells. The event object is scaled down, so the child compensates.
        private void MostrarAlcance(int alcance, Color color)
        {
            _alcance.gameObject.SetActive(alcance > 0);
            if (alcance <= 0)
            {
                return;
            }

            var diametro = ((2f * alcance) + 1f) / transform.lossyScale.x;
            _alcance.transform.localScale = new Vector3(diametro, diametro, 1f);
            _alcance.color = new Color(color.r, color.g, color.b, OpacidadAlcance);
        }

        private void Update()
        {
            if (_evento == null)
            {
                return;
            }

            if (_evento.Neutralizado)
            {
                Terminar();
                return;
            }

            if (_evento.Avanzar(Time.deltaTime, _nivel) == AvanceEvento.EnCamino)
            {
                return;
            }

            Terminar();
        }

        private void Terminar()
        {
            var alTerminar = _alTerminar;
            if (alTerminar == null)
            {
                return;
            }

            var evento = _evento;
            _alTerminar = null;
            try
            {
                // Keep _evento readable during the callback so GeneradorDeEventos can inspect Neutralizado.
                alTerminar(this);
            }
            finally
            {
                if (ReferenceEquals(_evento, evento))
                {
                    _evento = null;
                }
            }
        }

        private void OnGUI()
        {
            if (_evento == null || _evento.Neutralizado)
            {
                return;
            }

            EstiloInterfaz.AplicarEscala();
            _estiloIntensidad ??= new GUIStyle(EstiloInterfaz.Chip)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleCenter,
            };
            var punto = EstiloInterfaz.MundoAVirtual(_camara, transform.position);
            GUI.Label(
                new Rect(punto.x + 10f, punto.y - (TamanoEtiquetaIntensidad / 2f),
                    TamanoEtiquetaIntensidad, TamanoEtiquetaIntensidad),
                _evento.IntensidadRestante.ToString(),
                _estiloIntensidad);
        }
    }
}
