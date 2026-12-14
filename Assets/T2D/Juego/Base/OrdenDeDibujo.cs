namespace T2D.Juego
{
    /// <summary>Sorting orders shared by every sprite, from back to front.</summary>
    public static class OrdenDeDibujo
    {
        /// <summary>Fase 6. Wooden frame around the board, behind the tilemap; its lath and posts use the next two orders.</summary>
        public const int MarcoTablero = -3;

        /// <summary>Fase 6. Dry dust over a planter bed, between its tile and its seedling.</summary>
        public const int CostraSustrato = 1;

        /// <summary>Seedlings drawn on their row (1686).</summary>
        public const int Plantin = 2;

        /// <summary>Fase 6. Water shimmer or low-water alarm pulse over the silo.</summary>
        public const int IndicadorSilo = 7;

        /// <summary>Fase 6. Drifting sunlight motes, below stations and events.</summary>
        public const int Ambiente = 9;

        /// <summary>Active camera coverage behind the seedlings (1752).</summary>
        public const int Cobertura = 1;

        /// <summary>Irrigation drops drawn above the seedlings.</summary>
        public const int GotaRiego = 8;

        /// <summary>Arrows that show where each route goes (1680).</summary>
        public const int Flecha = 3;

        /// <summary>Marker on the entrance of each route (1680).</summary>
        public const int Entrada = 4;

        /// <summary>Highlight of the selected cell.</summary>
        public const int Marco = 5;

        /// <summary>Coverage radius of the selected station.</summary>
        public const int Radio = 6;

        /// <summary>Stations on the map.</summary>
        public const int Estacion = 10;

        /// <summary>Preview of the station being placed.</summary>
        public const int Previsualizacion = 12;

        /// <summary>Background of the integrity bar above a station (1689).</summary>
        public const int BarraFondo = 15;

        /// <summary>Fill of the integrity bar above a station (1689).</summary>
        public const int BarraRelleno = 16;

        /// <summary>Fase 6. Embers, wind streaks and dust left behind by stress events.</summary>
        public const int EstelaEvento = 17;

        /// <summary>Fase 6. Glow ring that pulses around a heat wave.</summary>
        public const int HaloEvento = 18;

        /// <summary>Reach of a stress event around it (1688, 1689, 1690).</summary>
        public const int Alcance = 19;

        /// <summary>Stress events walking the routes.</summary>
        public const int Evento = 20;

        /// <summary>Animated irrigation droplets flying from stations to targets.</summary>
        public const int EfectoRiego = 22;

        /// <summary>Splash rings and neutralization burst sprites.</summary>
        public const int EfectoImpacto = 23;
    }
}
