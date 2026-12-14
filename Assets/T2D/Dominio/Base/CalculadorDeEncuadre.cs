#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>
    /// Orthographic camera framing result relative to the geometric center of the map.
    /// </summary>
    public readonly struct ResultadoEncuadre : IEquatable<ResultadoEncuadre>
    {
        /// <summary>Creates a framing result with orthographic half-height and center offsets in world units.</summary>
        public ResultadoEncuadre(float tamanoOrtografico, float desplazamientoHorizontal, float desplazamientoVertical)
        {
            TamanoOrtografico = tamanoOrtografico;
            DesplazamientoHorizontal = desplazamientoHorizontal;
            DesplazamientoVertical = desplazamientoVertical;
        }

        /// <summary>Orthographic half-height (<c>Camera.orthographicSize</c>) in world units.</summary>
        public float TamanoOrtografico { get; }

        /// <summary>Horizontal camera offset from the map center in world units (positive shifts camera right, map left).</summary>
        public float DesplazamientoHorizontal { get; }

        /// <summary>Vertical camera offset from the map center in world units (positive shifts camera up, map down).</summary>
        public float DesplazamientoVertical { get; }

        /// <inheritdoc />
        public bool Equals(ResultadoEncuadre other) =>
            TamanoOrtografico.Equals(other.TamanoOrtografico)
            && DesplazamientoHorizontal.Equals(other.DesplazamientoHorizontal)
            && DesplazamientoVertical.Equals(other.DesplazamientoVertical);

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is ResultadoEncuadre other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => HashCode.Combine(TamanoOrtografico, DesplazamientoHorizontal, DesplazamientoVertical);

        /// <summary>Value equality.</summary>
        public static bool operator ==(ResultadoEncuadre izquierda, ResultadoEncuadre derecha) => izquierda.Equals(derecha);

        /// <summary>Value inequality.</summary>
        public static bool operator !=(ResultadoEncuadre izquierda, ResultadoEncuadre derecha) => !izquierda.Equals(derecha);
    }

    /// <summary>
    /// Normalized screen-space bounds of the projected map (origin top-left, 0..1 across width and height).
    /// </summary>
    public readonly struct BordesProyectados
    {
        /// <summary>Creates projected normalized bounds for a framed map.</summary>
        public BordesProyectados(float izquierda, float derecha, float superior, float inferior)
        {
            Izquierda = izquierda;
            Derecha = derecha;
            Superior = superior;
            Inferior = inferior;
        }

        /// <summary>Left map edge as a fraction of viewport width from the left border.</summary>
        public float Izquierda { get; }

        /// <summary>Right map edge as a fraction of viewport width from the left border.</summary>
        public float Derecha { get; }

        /// <summary>Top map edge as a fraction of viewport height from the top border.</summary>
        public float Superior { get; }

        /// <summary>Bottom map edge as a fraction of viewport height from the top border.</summary>
        public float Inferior { get; }
    }

    /// <summary>
    /// Pure framing calculator that fits a rectangular 2D board strictly inside the viewport safe play area
    /// reserved by top, bottom, left, and right HUD margins across arbitrary aspect ratios.
    /// </summary>
    public static class CalculadorDeEncuadre
    {
        /// <summary>
        /// Computes the orthographic size and camera center offsets so the entire map sits centered
        /// within the safe viewport rectangle defined by the four normalized HUD margin fractions.
        /// </summary>
        public static ResultadoEncuadre Calcular(
            float anchoMapa,
            float altoMapa,
            float aspectoViewport,
            float fraccionMargenIzquierdo,
            float fraccionMargenDerecho,
            float fraccionMargenSuperior,
            float fraccionMargenInferior)
        {
            ValidarPositivoFinito(anchoMapa, nameof(anchoMapa));
            ValidarPositivoFinito(altoMapa, nameof(altoMapa));
            ValidarPositivoFinito(aspectoViewport, nameof(aspectoViewport));
            ValidarMargen(fraccionMargenIzquierdo, nameof(fraccionMargenIzquierdo));
            ValidarMargen(fraccionMargenDerecho, nameof(fraccionMargenDerecho));
            ValidarMargen(fraccionMargenSuperior, nameof(fraccionMargenSuperior));
            ValidarMargen(fraccionMargenInferior, nameof(fraccionMargenInferior));

            var anchoSeguro = 1f - fraccionMargenIzquierdo - fraccionMargenDerecho;
            if (anchoSeguro <= 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(fraccionMargenIzquierdo),
                    "Horizontal HUD margins must leave a positive safe width.");
            }

            var altoSeguro = 1f - fraccionMargenSuperior - fraccionMargenInferior;
            if (altoSeguro <= 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(fraccionMargenSuperior),
                    "Vertical HUD margins must leave a positive safe height.");
            }

            var tamanoPorAlto = altoMapa / (2f * altoSeguro);
            var tamanoPorAncho = anchoMapa / (2f * aspectoViewport * anchoSeguro);
            var tamanoOrtografico = Math.Max(tamanoPorAlto, tamanoPorAncho);

            var desplazamientoHorizontal = tamanoOrtografico * aspectoViewport * (fraccionMargenDerecho - fraccionMargenIzquierdo);
            var desplazamientoVertical = tamanoOrtografico * (fraccionMargenSuperior - fraccionMargenInferior);

            return new ResultadoEncuadre(tamanoOrtografico, desplazamientoHorizontal, desplazamientoVertical);
        }

        /// <summary>
        /// Projects the four outer edges of the map into top-left normalized screen coordinates (0..1)
        /// for a given framing result and viewport aspect ratio.
        /// </summary>
        public static BordesProyectados ProyectarBordes(
            float anchoMapa,
            float altoMapa,
            float aspectoViewport,
            ResultadoEncuadre encuadre)
        {
            ValidarPositivoFinito(anchoMapa, nameof(anchoMapa));
            ValidarPositivoFinito(altoMapa, nameof(altoMapa));
            ValidarPositivoFinito(aspectoViewport, nameof(aspectoViewport));
            ValidarPositivoFinito(encuadre.TamanoOrtografico, nameof(encuadre));

            var anchoVisible = 2f * encuadre.TamanoOrtografico * aspectoViewport;
            var altoVisible = 2f * encuadre.TamanoOrtografico;

            var izquierda = 0.5f - (((anchoMapa * 0.5f) + encuadre.DesplazamientoHorizontal) / anchoVisible);
            var derecha = 0.5f + (((anchoMapa * 0.5f) - encuadre.DesplazamientoHorizontal) / anchoVisible);
            var superior = 0.5f + ((encuadre.DesplazamientoVertical - (altoMapa * 0.5f)) / altoVisible);
            var inferior = 0.5f + ((encuadre.DesplazamientoVertical + (altoMapa * 0.5f)) / altoVisible);

            return new BordesProyectados(izquierda, derecha, superior, inferior);
        }

        /// <summary>Converts a virtual-pixel margin into a viewport fraction clamped safely below half the axis.</summary>
        public static float FraccionDeMargen(float pixelesVirtuales, float tamanoVirtual, float maximo = 0.45f)
        {
            ValidarPositivoFinito(tamanoVirtual, nameof(tamanoVirtual));
            if (float.IsNaN(pixelesVirtuales) || float.IsInfinity(pixelesVirtuales) || pixelesVirtuales < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(pixelesVirtuales), "Margin pixels must be finite and non-negative.");
            }

            if (float.IsNaN(maximo) || float.IsInfinity(maximo) || maximo <= 0f || maximo >= 0.5f)
            {
                throw new ArgumentOutOfRangeException(nameof(maximo), "Maximum margin fraction must be strictly between 0 and 0.5.");
            }

            var fraccion = pixelesVirtuales / tamanoVirtual;
            return fraccion > maximo ? maximo : fraccion;
        }

        private static void ValidarPositivoFinito(float valor, string nombreParametro)
        {
            if (float.IsNaN(valor) || float.IsInfinity(valor) || valor <= 0f)
            {
                throw new ArgumentOutOfRangeException(nombreParametro, "Value must be finite and greater than zero.");
            }
        }

        private static void ValidarMargen(float valor, string nombreParametro)
        {
            if (float.IsNaN(valor) || float.IsInfinity(valor) || valor < 0f || valor >= 1f)
            {
                throw new ArgumentOutOfRangeException(nombreParametro, "Margin fraction must be finite and in [0, 1).");
            }
        }
    }
}
