using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>UT 1689. Strong wind: damages stations within reach of its route.</summary>
    [CreateAssetMenu(menuName = "T2D/Eventos/Viento fuerte", fileName = "Viento_fuerte")]
    public sealed class VientoDefinicion : EventoDefinicionSO
    {
        // UT 1811. No [Min]: a negative value must reach BuscarError so the console explains it.
        [SerializeField] private int alcance = 1;
        [SerializeField] private int danioAEstaciones = 1;

        /// <inheritdoc />
        protected override int Alcance => alcance;

        /// <inheritdoc />
        protected override int DanioDelEfecto => danioAEstaciones;

        /// <inheritdoc />
        protected override IEfectoDeEvento CrearEfecto() => new EfectoViento(alcance, danioAEstaciones);
    }
}
