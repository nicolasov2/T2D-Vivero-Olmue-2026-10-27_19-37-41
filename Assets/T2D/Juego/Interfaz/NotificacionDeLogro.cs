using System;
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>Non-blocking, unscaled-time toast queue for newly unlocked achievements.</summary>
    internal sealed class NotificacionDeLogro
    {
        private const float DuracionSegundos = 3.5f;
        private const float Ancho = 380f;
        private const float Alto = 64f;

        private readonly Queue<Logro> _pendientes = new Queue<Logro>();
        private readonly HashSet<string> _notificados = new HashSet<string>(StringComparer.Ordinal);
        private Logro _actual;
        private float _venceEn;

        public void MostrarNotificacion(Logro logro)
        {
            if (_notificados.Add(logro.Identificador))
            {
                _pendientes.Enqueue(logro);
            }
        }

        public void Dibujar(Func<Logro, Sprite> obtenerIcono)
        {
            if (_actual == null && _pendientes.Count > 0)
            {
                _actual = _pendientes.Dequeue();
                _venceEn = Time.unscaledTime + DuracionSegundos;
            }

            if (_actual == null)
            {
                return;
            }

            if (Time.unscaledTime >= _venceEn)
            {
                _actual = null;
                return;
            }

            var rect = new Rect((EstiloInterfaz.AnchoVirtual - Ancho) / 2f, 56f, Ancho, Alto);
            GUI.Box(rect, GUIContent.none, EstiloInterfaz.Caja);
            DibujarIcono(new Rect(rect.x + 12f, rect.y + 12f, 40f, 40f), _actual, obtenerIcono(_actual));
            GUI.Label(new Rect(rect.x + 62f, rect.y + 18f, rect.width - 74f, 30f),
                $"¡Logro desbloqueado! {_actual.Nombre}", EstiloInterfaz.Titulo);
        }

        private static void DibujarIcono(Rect rect, Logro logro, Sprite icono)
        {
            if (icono != null)
            {
                GUI.DrawTexture(rect, icono.texture, ScaleMode.ScaleToFit, true);
                return;
            }

            var etiqueta = logro.Condicion == TipoCondicionLogro.EstacionesConstruidas ? "C" : "R";
            GUI.Box(rect, etiqueta, EstiloInterfaz.Titulo);
        }
    }
}
