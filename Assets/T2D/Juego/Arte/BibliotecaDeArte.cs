#nullable enable
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>Visual family of a stress event, used to pick its illustration, motion and trail.</summary>
    public enum EstiloDeEvento
    {
        /// <summary>Unknown kind: keeps the tinted disc of the prefab.</summary>
        Generico,

        /// <summary>Heat wave (1688).</summary>
        OlaDeCalor,

        /// <summary>Strong wind (1689).</summary>
        Viento,

        /// <summary>Dehydration vector (1690).</summary>
        Deshidratacion,
    }

    /// <summary>
    /// Fase 6. Cached loader for the illustrated nursery sprites in Assets/T2D/Arte/Resources/T2DArte.
    /// Every lookup is optional: a missing sprite returns null so callers keep their procedural or prefab visuals.
    /// </summary>
    public static class BibliotecaDeArte
    {
        /// <summary>Folder inside Resources that holds the art.</summary>
        public const string Carpeta = "T2DArte";

        /// <summary>Buildable meadow plot tile.</summary>
        public const string SueloEdificable = "Suelo_Edificable";

        /// <summary>Terracotta gravel lane tile.</summary>
        public const string RutaTierra = "Ruta_Tierra";

        /// <summary>Planter-bed substrate tile under the seedlings.</summary>
        public const string PasilloSustrato = "Pasillo_Sustrato";

        /// <summary>Stone and timber planter obstacle tile.</summary>
        public const string CasillaBloqueada = "Casilla_Bloqueada";

        /// <summary>Water tank silo tile.</summary>
        public const string SiloAgua = "Silo_Agua";

        /// <summary>Avocado seedling in its pot.</summary>
        public const string PlantinPalto = "Plantin_Palto";

        /// <summary>Citrus seedling in its pot.</summary>
        public const string PlantinCitrico = "Plantin_Citrico";

        /// <summary>Wilted seedling, shared by every species.</summary>
        public const string PlantinMarchito = "Plantin_Marchito";

        /// <summary>Irrigation droplet, narrow tail up.</summary>
        public const string GotaRiego = "Gota_Riego";

        /// <summary>Route chevron pointing right.</summary>
        public const string FlechaRuta = "Flecha_Ruta";

        /// <summary>Base of the SBC camera station.</summary>
        public const string CamaraBase = "Camara_SBC";

        /// <summary>Rotating head of the SBC camera station, lens facing right.</summary>
        public const string CamaraCabeza = "Camara_SBC_Cabeza";

        /// <summary>Heat wave emblem.</summary>
        public const string EventoOlaCalor = "Evento_OlaCalor";

        /// <summary>Strong wind emblem.</summary>
        public const string EventoViento = "Evento_Viento";

        /// <summary>Dehydration vector emblem.</summary>
        public const string EventoDeshidratacion = "Evento_Deshidratacion";

        /// <summary>Every sprite the game looks for, in a stable order.</summary>
        public static readonly IReadOnlyList<string> Todos = new[]
        {
            SueloEdificable, RutaTierra, PasilloSustrato, CasillaBloqueada, SiloAgua,
            PlantinPalto, PlantinCitrico, PlantinMarchito, GotaRiego, FlechaRuta,
            CamaraBase, CamaraCabeza, EventoOlaCalor, EventoViento, EventoDeshidratacion,
        };

        private static readonly Dictionary<string, Sprite> Encontrados = new Dictionary<string, Sprite>();
        private static readonly HashSet<string> Faltantes = new HashSet<string>();

        /// <summary>Sprite T2DArte/<paramref name="nombre"/>, or null when it is not in the build.</summary>
        public static Sprite? ObtenerSprite(string nombre)
        {
            if (Encontrados.TryGetValue(nombre, out var guardado) && guardado != null)
            {
                return guardado;
            }

            if (Faltantes.Contains(nombre))
            {
                return null;
            }

            var sprite = Resources.Load<Sprite>($"{Carpeta}/{nombre}");
            if (sprite == null)
            {
                Faltantes.Add(nombre);
                return null;
            }

            Encontrados[nombre] = sprite;
            return sprite;
        }

        /// <summary>True when the illustrated sprite is available.</summary>
        public static bool Existe(string nombre) => ObtenerSprite(nombre) != null;

        /// <summary>Visual family of a domain effect.</summary>
        public static EstiloDeEvento EstiloDe(IEfectoDeEvento efecto) => efecto switch
        {
            EfectoOlaDeCalor _ => EstiloDeEvento.OlaDeCalor,
            EfectoViento _ => EstiloDeEvento.Viento,
            EfectoDeshidratacion _ => EstiloDeEvento.Deshidratacion,
            _ => EstiloDeEvento.Generico,
        };

        /// <summary>Visual family of an event asset, without building its effect.</summary>
        public static EstiloDeEvento EstiloDe(EventoDefinicionSO definicion) => definicion switch
        {
            OlaDeCalorDefinicion _ => EstiloDeEvento.OlaDeCalor,
            VientoDefinicion _ => EstiloDeEvento.Viento,
            DeshidratacionDefinicion _ => EstiloDeEvento.Deshidratacion,
            _ => EstiloDeEvento.Generico,
        };

        /// <summary>Illustration of a kind of event, or null to keep the tinted disc.</summary>
        public static Sprite? SpriteDeEvento(EstiloDeEvento estilo) => estilo switch
        {
            EstiloDeEvento.OlaDeCalor => ObtenerSprite(EventoOlaCalor),
            EstiloDeEvento.Viento => ObtenerSprite(EventoViento),
            EstiloDeEvento.Deshidratacion => ObtenerSprite(EventoDeshidratacion),
            _ => null,
        };

        // Static caches survive between Play sessions when domain reload is disabled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar()
        {
            Encontrados.Clear();
            Faltantes.Clear();
        }
    }
}
