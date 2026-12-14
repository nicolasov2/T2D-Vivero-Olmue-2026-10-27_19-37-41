using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>UT 1690. Dehydration vector: lowers the hydration of seedling rows within reach of its route.</summary>
    [CreateAssetMenu(menuName = "T2D/Eventos/Deshidratación", fileName = "Vector_de_deshidratacion")]
    public sealed class DeshidratacionDefinicion : EventoDefinicionSO
    {
        // UT 1811. No [Min]: a negative value must reach BuscarError so the console explains it.
        [SerializeField] private int alcance = 1;
        [SerializeField] private int danioHidratacion = 10;

        /// <inheritdoc />
        protected override int Alcance => alcance;

        /// <inheritdoc />
        protected override int DanioDelEfecto => danioHidratacion;

        /// <inheritdoc />
        protected override IEfectoDeEvento CrearEfecto() => new EfectoDeshidratacion(alcance, danioHidratacion);
    }
}
