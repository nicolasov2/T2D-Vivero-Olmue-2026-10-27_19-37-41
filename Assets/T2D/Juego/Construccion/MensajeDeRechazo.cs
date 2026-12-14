using UnityEngine;

namespace T2D.Juego
{
    /// <summary>UT 1678. Styled dark-crimson bordered toast pill above the build bar for rejections and notices.</summary>
    [RequireComponent(typeof(ZonasDeInterfaz))]
    public sealed class MensajeDeRechazo : MonoBehaviour
    {
        private const float AnchoMaximo = 460f;
        private const float AnchoMinimo = 260f;
        private const float Alto = 36f;
        private const float MargenSobreBarra = 14f;

        [SerializeField, Min(0.5f)] private float segundosVisible = 2.5f;

        private string _texto = string.Empty;
        private float _ocultarEn;

        /// <summary>Shows the text for a few seconds, replacing any previous one.</summary>
        public void Mostrar(string texto)
        {
            _texto = texto;
            // Unscaled time lets notices expire cleanly even while the match is paused.
            _ocultarEn = Time.unscaledTime + segundosVisible;
        }

        private void OnGUI()
        {
            if (Time.unscaledTime >= _ocultarEn || string.IsNullOrEmpty(_texto))
            {
                return;
            }

            EstiloInterfaz.AplicarEscala();
            var contenido = new GUIContent(_texto);
            var estilo = EstiloInterfaz.ToastRechazo;
            var anchoDeseado = estilo.CalcSize(contenido).x + 28f;
            var ancho = Mathf.Clamp(anchoDeseado, AnchoMinimo, Mathf.Min(AnchoMaximo, EstiloInterfaz.AnchoVirtual - 32f));
            var y = EstiloInterfaz.AltoReferencia - EstiloInterfaz.AltoPanelConstruccion - MargenSobreBarra - Alto;
            var rect = new Rect((EstiloInterfaz.AnchoVirtual - ancho) * 0.5f, y, ancho, Alto);

            GetComponent<ZonasDeInterfaz>().Registrar(rect);
            GUI.Box(rect, contenido, estilo);
        }
    }
}
