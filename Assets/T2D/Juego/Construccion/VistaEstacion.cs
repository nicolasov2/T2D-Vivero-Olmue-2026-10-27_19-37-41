using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// UT 1687. Visual of a station placed on the map. Fase 6: dresses the prefab with the illustrated SBC
    /// camera (base and head) at runtime and animates its head, leaving the prefab asset untouched.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VistaEstacion : MonoBehaviour
    {
        private static readonly string[] NombresDeCabeza = { "Lente", "Cabeza" };

        private AnimacionDeEstacion _animacion;

        /// <summary>Domain station drawn by this object.</summary>
        public Estacion Estacion { get; private set; }

        /// <summary>Match the station belongs to, for its helper sprites.</summary>
        public Partida Partida { get; private set; }

        /// <summary>Binds the view to its station and places it on its cell.</summary>
        public void Inicializar(Estacion estacion, VistaMapa mapa)
        {
            Estacion = estacion;
            Partida = mapa.GetComponent<Partida>();
            transform.position = mapa.CentroDe(estacion.Posicion);

            // Runs before VistaEstadoEstacion.Start, so its damage tints start from the illustration colors.
            var cabeza = BuscarCabeza();
            AplicarArte(BuscarDefinicion(estacion), cabeza);
            _animacion = gameObject.AddComponent<AnimacionDeEstacion>();
            _animacion.Configurar(estacion, cabeza == null ? null : cabeza.transform);
        }

        /// <summary>Fase 6. Recoil of the head when this station fires an irrigation burst.</summary>
        public void AnimarRafaga()
        {
            if (_animacion != null)
            {
                _animacion.Disparar();
            }
        }

        private EstacionDefinicionSO BuscarDefinicion(Estacion estacion) =>
            Partida != null && Partida.TryGetComponent<PanelDeConstruccion>(out var panel)
                ? panel.BuscarDefinicion(estacion.Definicion)
                : null;

        private void AplicarArte(EstacionDefinicionSO definicion, SpriteRenderer cabeza)
        {
            var spriteBase = definicion != null ? definicion.SpriteBase : BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.CamaraBase);
            var spriteCabeza = definicion != null ? definicion.SpriteCabeza : BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.CamaraCabeza);
            if (spriteBase != null && TryGetComponent<SpriteRenderer>(out var cuerpo))
            {
                cuerpo.sprite = spriteBase;
                cuerpo.color = Color.white;
            }

            if (spriteCabeza != null && cabeza != null)
            {
                cabeza.sprite = spriteCabeza;
                cabeza.color = Color.white;
            }
        }

        private SpriteRenderer BuscarCabeza()
        {
            foreach (var nombre in NombresDeCabeza)
            {
                var hijo = transform.Find(nombre);
                if (hijo != null && hijo.TryGetComponent<SpriteRenderer>(out var renderer))
                {
                    return renderer;
                }
            }

            return null;
        }
    }
}
