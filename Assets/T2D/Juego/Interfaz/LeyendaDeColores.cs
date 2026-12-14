using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace T2D.Juego
{
    /// <summary>
    /// Compact collapsible legend drawer (collapsed by default) showing 2-column color swatches for
    /// map cells, stress monitoring states, and stress events with descriptive hover tooltips.
    /// </summary>
    public sealed class LeyendaDeColores
    {
        private const float AltoEncabezado = 30f;
        private const float SeparacionCuerpo = 4f;
        private const float Margen = 8f;
        private const float SeparacionColumnas = 6f;
        private const float AltoSeccion = 17f;
        private const float AltoItem = 20f;
        private const float LadoMuestra = 10f;

        private static readonly (string Corto, string Titulo, string Descripcion, TipoCasilla Tipo, Especie Especie)[] Casillas =
        {
            ("Edificable", "Suelo edificable", "Casilla libre donde puedes instalar cámaras SBC de monitoreo y riego.", TipoCasilla.SueloEdificable, Especie.Palto),
            ("Ruta", "Ruta de los eventos", "Trayectoria que siguen los eventos de estrés hasta alcanzar el silo de agua.", TipoCasilla.Ruta, Especie.Palto),
            ("Paltos", "Pasillo de paltos", "Plantines de palto. Vigila su hidratación para evitar marchitamiento.", TipoCasilla.Plantines, Especie.Palto),
            ("Cítricos", "Pasillo de cítricos", "Plantines de cítricos. Mantén cámaras cercanas para regarlos ante focos críticos.", TipoCasilla.Plantines, Especie.Citrico),
            ("Bloqueada", "Casilla bloqueada", "Terreno ocupado o no edificable del vivero.", TipoCasilla.Bloqueada, Especie.Palto),
            ("Silo", "Silo de agua", "Reserva central del vivero. Si su agua llega a 0 pierdes la partida.", TipoCasilla.Silo, Especie.Palto),
        };

        private bool _expandida;
        private GUIStyle _estiloItem;
        private GUIStyle _estiloSeccion;

        /// <summary>Draws a solid colour swatch.</summary>
        public static void DibujarMuestra(Rect muestra, Color color)
        {
            var colorAnterior = GUI.color;
            GUI.color = ComoEnElMapa(color);
            GUI.DrawTexture(muestra, Texture2D.whiteTexture);
            GUI.color = colorAnterior;
        }

        /// <summary>Draws the collapsible legend drawer at <paramref name="origen"/> and returns its occupied rectangle.</summary>
        public Rect Dibujar(Vector2 origen, float ancho, PaletaDeTiles paleta, IReadOnlyList<EventoDefinicionSO> eventos)
        {
            AsegurarEstilos();

            var encabezado = new Rect(origen.x, origen.y, ancho, AltoEncabezado);
            var textoBoton = _expandida ? "Leyenda ▴" : "Leyenda ▾";
            var estiloBoton = _expandida ? EstiloInterfaz.BotonCompactoActivo : EstiloInterfaz.BotonCompacto;

            if (GUI.Button(encabezado, textoBoton, estiloBoton))
            {
                _expandida = !_expandida;
                GestorDeAudio.InstanciaActual?.ReproducirSfx(TipoSfx.ClicUi);
            }

            if (!_expandida)
            {
                TooltipInterfaz.Mostrar(
                    encabezado,
                    "Leyenda del mapa",
                    "Haz clic para desplegar los colores de casillas, estados de estrés hídrico y eventos.");
                return encabezado;
            }

            var filasCasillas = (Casillas.Length + 1) / 2;
            var filasEventos = (eventos.Count + 1) / 2;
            var altoCuerpo = (2f * Margen)
                + AltoSeccion + (filasCasillas * AltoItem)
                + 5f + AltoSeccion + AltoItem
                + (eventos.Count > 0 ? 5f + AltoSeccion + (filasEventos * AltoItem) : 0f);

            var cuerpo = new Rect(origen.x, encabezado.yMax + SeparacionCuerpo, ancho, altoCuerpo);
            GUI.Box(cuerpo, GUIContent.none, EstiloInterfaz.Caja);

            var anchoColumna = (ancho - (2f * Margen) - SeparacionColumnas) * 0.5f;
            var xIzq = cuerpo.x + Margen;
            var xDer = xIzq + anchoColumna + SeparacionColumnas;
            var y = cuerpo.y + Margen;

            GUI.Label(new Rect(xIzq, y, ancho - (2f * Margen), AltoSeccion), "TERRENO", _estiloSeccion);
            y += AltoSeccion;

            for (var i = 0; i < Casillas.Length; i++)
            {
                var casilla = Casillas[i];
                var col = i % 2;
                var fila = i / 2;
                var rect = new Rect(col == 0 ? xIzq : xDer, y + (fila * AltoItem), anchoColumna, AltoItem);
                var color = ColorDe(paleta, casilla.Tipo, casilla.Especie);
                DibujarItemMuestra(rect, casilla.Corto, color, casilla.Titulo, casilla.Descripcion);
            }

            y += (filasCasillas * AltoItem) + 5f;
            GUI.Label(new Rect(xIzq, y, ancho - (2f * Margen), AltoSeccion), "MONITOREO", _estiloSeccion);
            y += AltoSeccion;

            DibujarItemEstres(new Rect(xIzq, y, anchoColumna, AltoItem));
            DibujarItemMuestra(
                new Rect(xDer, y, anchoColumna, AltoItem),
                "Crítico (!)",
                VistaCobertura.ColorEstresCritico,
                "Foco crítico (!)",
                "Pasillo con hidratación crítica bajo cobertura de cámara; recibe ráfagas prioritarias de riego.");
            y += AltoItem;

            if (eventos.Count > 0)
            {
                y += 5f;
                GUI.Label(new Rect(xIzq, y, ancho - (2f * Margen), AltoSeccion), "EVENTOS", _estiloSeccion);
                y += AltoSeccion;

                for (var i = 0; i < eventos.Count; i++)
                {
                    var evento = eventos[i];
                    var col = i % 2;
                    var fila = i / 2;
                    var rect = new Rect(col == 0 ? xIzq : xDer, y + (fila * AltoItem), anchoColumna, AltoItem);
                    DibujarItemEvento(rect, evento);
                }
            }

            return new Rect(origen.x, origen.y, ancho, cuerpo.yMax - origen.y);
        }

        private void DibujarItemMuestra(Rect rect, string etiqueta, Color color, string tituloTooltip, string descTooltip)
        {
            var muestra = new Rect(rect.x, rect.y + ((rect.height - LadoMuestra) * 0.5f), LadoMuestra, LadoMuestra);
            EstiloInterfaz.DibujarRectSolido(new Rect(muestra.x - 1f, muestra.y - 1f, muestra.width + 2f, muestra.height + 2f), EstiloInterfaz.ColorBorde);
            DibujarMuestra(muestra, color);

            var textoRect = new Rect(muestra.xMax + 5f, rect.y, Mathf.Max(10f, rect.xMax - muestra.xMax - 5f), rect.height);
            GUI.Label(textoRect, etiqueta, _estiloItem);
            TooltipInterfaz.Mostrar(rect, tituloTooltip, descTooltip);
        }

        private void DibujarItemEstres(Rect rect)
        {
            const float anchoSeg = 4f;
            var yMuestra = rect.y + ((rect.height - LadoMuestra) * 0.5f);
            var medio = Color.Lerp(VistaCobertura.ColorEstresSaludable, VistaCobertura.ColorEstresCritico, 0.5f);
            EstiloInterfaz.DibujarRectSolido(new Rect(rect.x - 1f, yMuestra - 1f, (3f * anchoSeg) + 2f, LadoMuestra + 2f), EstiloInterfaz.ColorBorde);
            DibujarMuestra(new Rect(rect.x, yMuestra, anchoSeg, LadoMuestra), VistaCobertura.ColorEstresSaludable);
            DibujarMuestra(new Rect(rect.x + anchoSeg, yMuestra, anchoSeg, LadoMuestra), medio);
            DibujarMuestra(new Rect(rect.x + (2f * anchoSeg), yMuestra, anchoSeg, LadoMuestra), VistaCobertura.ColorEstresCritico);

            var xTexto = rect.x + (3f * anchoSeg) + 5f;
            GUI.Label(new Rect(xTexto, rect.y, Mathf.Max(10f, rect.xMax - xTexto), rect.height), "Estrés", _estiloItem);
            TooltipInterfaz.Mostrar(
                rect,
                "Estrés hídrico",
                "Escala visual de hidratación sobre pasillos monitoreados por cámaras (verde saludable a rojo crítico).");
        }

        private void DibujarItemEvento(Rect rect, EventoDefinicionSO evento)
        {
            var icono = IconosInterfaz.ParaEvento(evento);
            var iconoRect = new Rect(rect.x, rect.y + ((rect.height - 14f) * 0.5f), 14f, 14f);
            if (icono == IconosInterfaz.EventoGenerico)
            {
                DibujarMuestra(new Rect(rect.x + 2f, rect.y + ((rect.height - LadoMuestra) * 0.5f), LadoMuestra, LadoMuestra), evento.Color);
            }
            else
            {
                GUI.DrawTexture(iconoRect, icono, ScaleMode.ScaleToFit);
            }

            var nombreCorto = NombreCortoDeEvento(evento);
            GUI.Label(new Rect(iconoRect.xMax + 4f, rect.y, Mathf.Max(10f, rect.xMax - iconoRect.xMax - 4f), rect.height), nombreCorto, _estiloItem);
            TooltipInterfaz.Mostrar(rect, evento.Nombre, DescripcionDeEvento(evento));
        }

        private static string NombreCortoDeEvento(EventoDefinicionSO evento) => evento switch
        {
            OlaDeCalorDefinicion => "Calor",
            VientoDefinicion => "Viento",
            DeshidratacionDefinicion => "Sequía",
            _ => evento.Nombre,
        };

        private static string DescripcionDeEvento(EventoDefinicionSO evento) => evento switch
        {
            OlaDeCalorDefinicion => "Ola de calor: drena el agua del silo al completar la ruta.",
            VientoDefinicion => "Viento fuerte: daña la integridad de las cámaras cercanas a la ruta.",
            DeshidratacionDefinicion => "Vector de deshidratación: reduce la hidratación de los pasillos cercanos.",
            _ => "Evento climático de estrés que amenaza el vivero.",
        };

        private void AsegurarEstilos()
        {
            if (_estiloItem != null)
            {
                return;
            }

            _estiloItem = new GUIStyle(EstiloInterfaz.TextoChico)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = false,
                clipping = TextClipping.Clip,
            };

            _estiloSeccion = new GUIStyle(EstiloInterfaz.EtiquetaAcento)
            {
                fontSize = 10,
                alignment = TextAnchor.MiddleLeft,
            };
        }

        // IMGUI in a linear colour space project shows colours lighter than the sprites on the map.
        // Converting them first keeps each swatch equal to the tile or event it explains.
        private static Color ComoEnElMapa(Color color) =>
            QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color;

        // Tilemap tiles carry their colour in Tile.color; any other tile type is shown as white.
        private static Color ColorDe(PaletaDeTiles paleta, TipoCasilla tipo, Especie especie) =>
            paleta.TileDe(tipo, especie) is Tile tile ? tile.color : Color.white;
    }
}
