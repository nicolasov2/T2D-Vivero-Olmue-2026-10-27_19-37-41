#nullable enable
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>UT 1687. Editable data of a kind of station; the default is the fixed SBC camera of the mockups.</summary>
    [CreateAssetMenu(menuName = "T2D/Estación", fileName = "Estacion")]
    public sealed class EstacionDefinicionSO : ScriptableObject
    {
        [SerializeField] private string nombre = "Cámara SBC";
        [SerializeField, Min(0)] private int costoAgua = 60;
        [SerializeField, Min(0)] private int costoEnergia = 40;
        [SerializeField, Min(1)] private int radioCobertura = 2;
        [SerializeField, Min(1)] private int integridadMaxima = 3;
        [SerializeField, Min(1)] private int potenciaRiego = 1;
        [SerializeField, Min(0.1f)] private float recargaRiegoSegundos = 1.5f;
        [SerializeField, Min(0)] private int aguaPorRafaga = 2;
        [SerializeField, Min(0)] private int hidratacionPorRafaga = 15;

        [Header("Arte (opcional)")]
        [Tooltip("Base of the placed station. Empty: T2DArte/Camara_SBC, and the prefab sprite if that is missing too.")]
        [SerializeField] private Sprite? spriteBase = null;
        [Tooltip("Rotating head (lens) of the station. Empty: T2DArte/Camara_SBC_Cabeza, then the prefab lens.")]
        [SerializeField] private Sprite? spriteCabeza = null;

        private DefinicionEstacion? _definicion;

        /// <summary>Fase 6. Base sprite of the station; null keeps the prefab sprite.</summary>
        public Sprite? SpriteBase => spriteBase != null ? spriteBase : BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.CamaraBase);

        /// <summary>Fase 6. Head (lens) sprite of the station; null keeps the prefab lens.</summary>
        public Sprite? SpriteCabeza => spriteCabeza != null ? spriteCabeza : BibliotecaDeArte.ObtenerSprite(BibliotecaDeArte.CamaraCabeza);

        /// <summary>
        /// Domain definition. The same instance is returned every time so the selection can compare it;
        /// it is rebuilt when the asset is edited.
        /// </summary>
        public DefinicionEstacion Definicion =>
            _definicion ??= new DefinicionEstacion(
                nombre,
                new Costo(costoAgua, costoEnergia),
                radioCobertura,
                integridadMaxima,
                Mathf.Max(1, potenciaRiego),
                Mathf.Max(0.1f, recargaRiegoSegundos),
                Mathf.Max(0, aguaPorRafaga),
                Mathf.Max(0, hidratacionPorRafaga));

        private void OnEnable() => _definicion = null;

        private void OnValidate() => _definicion = null;
    }
}
