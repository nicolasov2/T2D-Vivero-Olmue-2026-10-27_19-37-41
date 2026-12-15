using T2D.Dominio;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace T2D.Juego
{
    /// <summary>
    /// Composition root of a match: builds the domain <see cref="Nivel"/> from the level asset,
    /// frames the camera and starts every <see cref="IParteDePartida"/> on this object.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(VistaMapa), typeof(ZonasDeInterfaz), typeof(ControladorDeToques))]
    public sealed class Partida : MonoBehaviour
    {
        private EfectoCamara _efectoCamara;
        private float _ultimoAspectoCamara = -1f;

        [SerializeField] private NivelDefinicion nivel = null;
        [SerializeField] private PaletaDeTiles paleta = null;
        [SerializeField] private Grid grid = null;
        [SerializeField] private Tilemap tilemap = null;
        [SerializeField] private Sprite spriteCuadrado = null;
        [SerializeField] private Sprite spriteCirculo = null;
        [SerializeField] private Sprite spriteMarco = null;
        [Tooltip("Unlit sprite material for URP. Leave empty in the built-in pipeline.")]
        [SerializeField] private Material materialSprites = null;

        /// <summary>Playable level; set in Start when the configuration is valid.</summary>
        public Nivel Nivel { get; private set; }

        /// <summary>UT 1787. Selection before building, shared by the input, the preview and the buttons.</summary>
        public SelectorDeCasilla Selector { get; } = new SelectorDeCasilla();

        /// <summary>Camera that renders the map.</summary>
        public Camera Camara { get; private set; }

        /// <summary>Level asset (also read in edit mode to draw the routes).</summary>
        public NivelDefinicion Definicion => nivel;

        /// <summary>Tiles by cell type.</summary>
        public PaletaDeTiles Paleta => paleta;

        /// <summary>Grid that places the tilemap in the world.</summary>
        public Grid Grid => grid;

        /// <summary>Tilemap painted from the level.</summary>
        public Tilemap Tilemap => tilemap;

        /// <summary>White square used for previews.</summary>
        public Sprite SpriteCuadrado => spriteCuadrado;

        /// <summary>White disk used for coverage radius.</summary>
        public Sprite SpriteCirculo => spriteCirculo;

        /// <summary>White outline used to highlight a cell.</summary>
        public Sprite SpriteMarco => spriteMarco;

        /// <summary>Material for sprites created at runtime; empty in the built-in pipeline.</summary>
        public Material MaterialSprites => materialSprites;

        private void Start()
        {
            var faltante = BuscarReferenciaFaltante();
            if (faltante.Length > 0)
            {
                Debug.LogError($"[T2D] Partida: falta asignar \"{faltante}\". Ejecuta el menú T2D → Crear escena de prueba.", this);
                enabled = false;
                return;
            }

            var resultado = ConstructorDeNivel.Construir(nivel.ADatos());
            if (!resultado.EsExito)
            {
                Debug.LogError($"[T2D] El nivel \"{nivel.name}\" no es válido: {resultado.Error}", nivel);
                enabled = false;
                return;
            }

            var errorDeEventos = TryGetComponent<GeneradorDeEventos>(out var generador) ? generador.BuscarError() : string.Empty;
            if (errorDeEventos.Length > 0)
            {
                Debug.LogError($"[T2D] La partida no puede partir: {errorDeEventos}", generador);
                enabled = false;
                return;
            }

            Nivel = resultado.Valor;
            Camara = Camera.main;
            EncuadrarCamara();
            AsegurarPartesDelSprint2();
            AsegurarMejoras();
            AsegurarLogros();
            TryGetComponent(out _efectoCamara);
            foreach (var parte in GetComponents<IParteDePartida>())
            {
                parte.Inicializar(this);
            }
        }

        private void Update()
        {
            if (Nivel == null || Camara == null)
            {
                return;
            }

            // Re-frame dynamically if the Game viewport aspect changes (e.g. switching 16:9 <-> 16:10 or resizing).
            if (Mathf.Abs(Camara.aspect - _ultimoAspectoCamara) > 0.001f)
            {
                EncuadrarCamara();
            }
        }

        // The scene committed in Sprint 1 does not have the Sprint 2 parts, so they are added here
        // instead of asking everyone to rebuild the scene.
        private void AsegurarPartesDelSprint2()
        {
            Asegurar<RotuloDeSilo>();
            Asegurar<PantallaFinDePartida>();
            Asegurar<AlertasSonoras>();
        }

        private void Asegurar<T>() where T : Component
        {
            if (!TryGetComponent<T>(out _))
            {
                gameObject.AddComponent<T>();
            }
        }

        // Registers post-Sprint 2 polish components without conflicting with AsegurarPartesDelSprint2().
        private void AsegurarMejoras()
        {
            Asegurar<ControladorDeFlujo>();
            Asegurar<AvisosFlotantesDeMundo>();
            Asegurar<EfectoCamara>();
            Asegurar<EfectosDeRiegoYEventos>();
            Asegurar<BarraDeProgresoEventos>();
            Asegurar<AdaptadorAudioDePartida>();
            Asegurar<TooltipInterfaz>();
            Asegurar<DecoradorVisualDelVivero>();
            Asegurar<EstelaDeEventos>();
        }

        private void AsegurarLogros()
        {
            Asegurar<GestorDeLogrosPartida>();
            Asegurar<PanelDeLogros>();
        }

        private string BuscarReferenciaFaltante()
        {
            if (nivel == null) return nameof(nivel);
            if (paleta == null) return nameof(paleta);
            if (grid == null) return nameof(grid);
            if (tilemap == null) return nameof(tilemap);
            if (spriteCuadrado == null || spriteCirculo == null || spriteMarco == null) return "sprites";
            return Camera.main == null ? "una cámara con la etiqueta MainCamera" : string.Empty;
        }

        private void EncuadrarCamara()
        {
            var aspecto = Mathf.Max(0.1f, Camara.aspect);
            _ultimoAspectoCamara = aspecto;

            var anchoVirtual = EstiloInterfaz.AltoReferencia * aspecto;
            var anchoMapa = Nivel.Cuadricula.Ancho * grid.cellSize.x;
            var altoMapa = Nivel.Cuadricula.Alto * grid.cellSize.y;

            var margenIzq = CalculadorDeEncuadre.FraccionDeMargen(EstiloInterfaz.MargenIzquierdoSeguro, anchoVirtual);
            var margenDer = CalculadorDeEncuadre.FraccionDeMargen(EstiloInterfaz.MargenDerechoSeguro, anchoVirtual);
            var margenSup = CalculadorDeEncuadre.FraccionDeMargen(EstiloInterfaz.MargenSuperiorSeguro, EstiloInterfaz.AltoReferencia);
            var margenInf = CalculadorDeEncuadre.FraccionDeMargen(EstiloInterfaz.MargenInferiorSeguro, EstiloInterfaz.AltoReferencia);

            var encuadre = CalculadorDeEncuadre.Calcular(
                anchoMapa,
                altoMapa,
                aspecto,
                margenIzq,
                margenDer,
                margenSup,
                margenInf);

            Camara.orthographic = true;
            Camara.orthographicSize = encuadre.TamanoOrtografico;

            var centroLocal = new Vector3(
                (anchoMapa * 0.5f) + encuadre.DesplazamientoHorizontal,
                (altoMapa * 0.5f) + encuadre.DesplazamientoVertical,
                0f);
            var centroMundo = grid.LocalToWorld(centroLocal);
            var nuevaPosicion = new Vector3(centroMundo.x, centroMundo.y, Camara.transform.position.z);

            if (_efectoCamara != null)
            {
                _efectoCamara.ActualizarPosicionBase(nuevaPosicion);
            }
            else
            {
                Camara.transform.position = nuevaPosicion;
            }
        }
    }
}
