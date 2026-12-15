using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>In-game access button, achievement panel and unlock notifications.</summary>
    [RequireComponent(typeof(GestorDeLogrosPartida), typeof(ZonasDeInterfaz))]
    public sealed class PanelDeLogros : MonoBehaviour, IParteDePartida
    {
        private const float AnchoAcceso = EstiloInterfaz.AnchoColumnaLateral;
        private const float AltoAcceso = 38f;
        private const float AltoFila = 104f;
        private const float SeparacionFilas = 8f;

        private readonly NotificacionDeLogro _notificacion = new NotificacionDeLogro();
        private GestorDeLogrosPartida _gestor;
        private ZonasDeInterfaz _zonas;
        private Vector2 _desplazamiento;
        private bool _abierto;

        /// <summary>Opens the achievement panel.</summary>
        public void AbrirPanelLogros() => _abierto = true;

        /// <summary>Closes the panel when open and returns whether it handled the request.</summary>
        public bool CerrarSiEstaAbierto()
        {
            if (!_abierto)
            {
                return false;
            }

            CerrarPanelLogros();
            return true;
        }

        public void Inicializar(Partida partida)
        {
            _gestor = GetComponent<GestorDeLogrosPartida>();
            _zonas = GetComponent<ZonasDeInterfaz>();
            if (_gestor == null)
            {
                Debug.LogError("[T2D] PanelDeLogros requiere un GestorDeLogrosPartida.", this);
                enabled = false;
                return;
            }

            _gestor.LogroDesbloqueado += _notificacion.MostrarNotificacion;
        }

        private void OnGUI()
        {
            if (_gestor == null)
            {
                return;
            }

            var profundidadAnterior = GUI.depth;
            GUI.depth = -15;
            EstiloInterfaz.AplicarEscala();
            DibujarAcceso();
            if (_abierto)
            {
                DibujarPanel();
            }

            _notificacion.Dibujar(_gestor.IconoDe);
            GUI.depth = profundidadAnterior;
        }

        private void DibujarAcceso()
        {
            var x = EstiloInterfaz.AnchoVirtual - EstiloInterfaz.MargenLateral - AnchoAcceso;
            var y = EstiloInterfaz.AltoBarraSuperior + EstiloInterfaz.SeparacionPaneles +
                ControlDeVelocidad.Alto + EstiloInterfaz.SeparacionPaneles;
            var boton = new Rect(x, y, AnchoAcceso, AltoAcceso);
            _zonas.Registrar(boton);
            if (GUI.Button(boton, new GUIContent("Logros", IconosInterfaz.Neutralizados), EstiloInterfaz.BotonPrimario))
            {
                AbrirPanelLogros();
            }
        }

        private void DibujarPanel()
        {
            var ancho = Mathf.Min(680f, EstiloInterfaz.AnchoVirtual - 32f);
            var alto = Mathf.Min(520f, 640f);
            var panel = new Rect((EstiloInterfaz.AnchoVirtual - ancho) / 2f, (720f - alto) / 2f, ancho, alto);
            var pantalla = new Rect(0f, 0f, EstiloInterfaz.AnchoVirtual, 720f);
            _zonas.Registrar(pantalla);

            var colorAnterior = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.62f);
            GUI.DrawTexture(pantalla, Texture2D.whiteTexture);
            GUI.color = colorAnterior;

            GUI.Box(panel, GUIContent.none, EstiloInterfaz.Caja);
            var desbloqueados = 0;
            foreach (var logro in _gestor.Logros)
            {
                if (logro.Desbloqueado)
                {
                    desbloqueados++;
                }
            }

            GUI.Label(new Rect(panel.x + 18f, panel.y + 12f, panel.width - 100f, 32f),
                $"Logros · {desbloqueados}/{_gestor.Logros.Count} desbloqueados", EstiloInterfaz.Titulo);
            if (GUI.Button(new Rect(panel.xMax - 82f, panel.y + 12f, 64f, 32f), "Cerrar", EstiloInterfaz.Boton))
            {
                CerrarPanelLogros();
            }

            var lista = new Rect(panel.x + 14f, panel.y + 54f, panel.width - 28f, panel.height - 68f);
            var contenidoAlto = _gestor.Logros.Count * (AltoFila + SeparacionFilas);
            var contenido = new Rect(0f, 0f, lista.width - 18f, Mathf.Max(lista.height, contenidoAlto));
            _desplazamiento = GUI.BeginScrollView(lista, _desplazamiento, contenido);
            if (_gestor.Logros.Count == 0)
            {
                GUI.Label(new Rect(8f, 8f, contenido.width - 16f, 32f), "No hay logros configurados.", EstiloInterfaz.Texto);
            }
            else
            {
                for (var i = 0; i < _gestor.Logros.Count; i++)
                {
                    DibujarLogro(_gestor.Logros[i], new Rect(4f, i * (AltoFila + SeparacionFilas), contenido.width - 8f, AltoFila));
                }
            }

            GUI.EndScrollView();
        }

        private void DibujarLogro(Logro logro, Rect fila)
        {
            GUI.Box(fila, GUIContent.none, EstiloInterfaz.Caja);
            var colorAnterior = GUI.color;
            if (!logro.Desbloqueado)
            {
                GUI.color = new Color(0.7f, 0.7f, 0.7f);
            }

            var icono = _gestor.IconoDe(logro);
            var rectIcono = new Rect(fila.x + 8f, fila.y + 16f, 48f, 48f);
            var textura = icono != null ? icono.texture : IconosInterfaz.ParaLogro(logro.Condicion);
            GUI.DrawTexture(rectIcono, textura, ScaleMode.ScaleToFit, true);

            var xTexto = fila.x + 68f;
            var anchoTexto = fila.width - 82f;
            GUI.Label(new Rect(xTexto, fila.y + 8f, anchoTexto, 24f), logro.Nombre, EstiloInterfaz.Titulo);
            GUI.Label(new Rect(xTexto, fila.y + 32f, anchoTexto, 34f), logro.Descripcion, EstiloInterfaz.TextoChico);

            if (logro.Desbloqueado)
            {
                GUI.Label(new Rect(xTexto, fila.y + 72f, anchoTexto, 22f), "Desbloqueado", EstiloInterfaz.TextoChico);
            }
            else
            {
                GUI.Label(new Rect(xTexto, fila.y + 68f, 104f, 22f), $"Progreso {logro.Progreso}/{logro.Objetivo}", EstiloInterfaz.TextoChico);
                var barra = new Rect(xTexto + 112f, fila.y + 73f, Mathf.Max(40f, anchoTexto - 116f), 12f);
                GUI.Box(barra, GUIContent.none);
                var progreso = new Rect(barra.x, barra.y, barra.width * (logro.Progreso / (float)logro.Objetivo), barra.height);
                var colorBarra = GUI.color;
                GUI.color = new Color(0.32f, 0.68f, 0.38f);
                GUI.DrawTexture(progreso, Texture2D.whiteTexture);
                GUI.color = colorBarra;
            }

            GUI.color = colorAnterior;
        }

        private void CerrarPanelLogros() => _abierto = false;

        private void OnDestroy()
        {
            if (_gestor != null)
            {
                _gestor.LogroDesbloqueado -= _notificacion.MostrarNotificacion;
            }
        }
    }
}
