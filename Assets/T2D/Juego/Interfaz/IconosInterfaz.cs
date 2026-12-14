using System;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Lazily generated, cached 32x32 antialiased procedural icons for the botanical HUD, build bar,
    /// control dock, and stress event indicators.
    /// </summary>
    public static class IconosInterfaz
    {
        private const int Lado = 32;
        private const float Suavidad = 1.15f / Lado;

        private static readonly Color Transparente = new Color(0f, 0f, 0f, 0f);
        private static readonly Color AzulAgua = new Color(0.28f, 0.74f, 0.96f, 1f);
        private static readonly Color AzulAguaBorde = new Color(0.14f, 0.49f, 0.74f, 1f);
        private static readonly Color BrilloBlanco = new Color(0.95f, 0.98f, 1f, 0.85f);
        private static readonly Color AmbarEnergia = new Color(0.96f, 0.74f, 0.24f, 1f);
        private static readonly Color AmbarEnergiaCentro = new Color(1f, 0.92f, 0.62f, 1f);
        private static readonly Color EsmeraldaEscudo = new Color(0.22f, 0.72f, 0.44f, 1f);
        private static readonly Color EsmeraldaBorde = new Color(0.45f, 0.88f, 0.62f, 1f);
        private static readonly Color BlancoSuave = new Color(0.93f, 0.96f, 0.94f, 1f);
        private static readonly Color MetalSilo = new Color(0.58f, 0.69f, 0.63f, 1f);
        private static readonly Color FondoSilo = new Color(0.14f, 0.22f, 0.18f, 1f);
        private static readonly Color CuerpoCamara = new Color(0.20f, 0.36f, 0.28f, 1f);
        private static readonly Color AroCamara = new Color(0.68f, 0.84f, 0.75f, 1f);
        private static readonly Color LenteCamara = new Color(0.11f, 0.20f, 0.24f, 1f);
        private static readonly Color LedCamara = new Color(0.36f, 0.88f, 0.54f, 1f);
        private static readonly Color CoralSilencio = new Color(0.88f, 0.38f, 0.31f, 1f);
        private static readonly Color FuegoExterior = new Color(0.94f, 0.38f, 0.18f, 1f);
        private static readonly Color FuegoInterior = new Color(1f, 0.82f, 0.34f, 1f);
        private static readonly Color VientoCeleste = new Color(0.48f, 0.85f, 0.92f, 1f);
        private static readonly Color DeshidratacionOcre = new Color(0.86f, 0.54f, 0.22f, 1f);
        private static readonly Color DeshidratacionGrieta = new Color(0.22f, 0.12f, 0.08f, 1f);

        private static Texture2D _agua;
        private static Texture2D _energia;
        private static Texture2D _neutralizados;
        private static Texture2D _silo;
        private static Texture2D _camara;
        private static Texture2D _pausa;
        private static Texture2D _velocidad;
        private static Texture2D _sonidoOn;
        private static Texture2D _sonidoOff;
        private static Texture2D _eventoCalor;
        private static Texture2D _eventoViento;
        private static Texture2D _eventoDeshidratacion;
        private static Texture2D _eventoGenerico;

        /// <summary>Clean blue water droplet icon.</summary>
        public static Texture2D Agua => Asegurar(ref _agua, "Icono_Agua", PixelAgua);

        /// <summary>Crisp amber lightning bolt icon.</summary>
        public static Texture2D Energia => Asegurar(ref _energia, "Icono_Energia", PixelEnergia);

        /// <summary>Emerald shield with checkmark badge.</summary>
        public static Texture2D Neutralizados => Asegurar(ref _neutralizados, "Icono_Neutralizados", PixelNeutralizados);

        /// <summary>Cylindrical water tank icon.</summary>
        public static Texture2D Silo => Asegurar(ref _silo, "Icono_Silo", PixelSilo);

        /// <summary>SBC camera lens badge icon.</summary>
        public static Texture2D Camara => Asegurar(ref _camara, "Icono_Camara", PixelCamara);

        /// <summary>Pause bars icon.</summary>
        public static Texture2D Pausa => Asegurar(ref _pausa, "Icono_Pausa", PixelPausa);

        /// <summary>Double chevron playback speed icon.</summary>
        public static Texture2D Velocidad => Asegurar(ref _velocidad, "Icono_Velocidad", PixelVelocidad);

        /// <summary>Speaker with active sound waves icon.</summary>
        public static Texture2D SonidoOn => Asegurar(ref _sonidoOn, "Icono_SonidoOn", PixelSonidoOn);

        /// <summary>Muted speaker with terracotta cross icon.</summary>
        public static Texture2D SonidoOff => Asegurar(ref _sonidoOff, "Icono_SonidoOff", PixelSonidoOff);

        /// <summary>Heat wave flame glyph.</summary>
        public static Texture2D EventoCalor => Asegurar(ref _eventoCalor, "Icono_EventoCalor", PixelEventoCalor);

        /// <summary>Strong wind swirl glyph.</summary>
        public static Texture2D EventoViento => Asegurar(ref _eventoViento, "Icono_EventoViento", PixelEventoViento);

        /// <summary>Dehydration arid droplet glyph.</summary>
        public static Texture2D EventoDeshidratacion => Asegurar(ref _eventoDeshidratacion, "Icono_EventoDeshidratacion", PixelEventoDeshidratacion);

        /// <summary>Fallback tinted dot glyph for custom stress events.</summary>
        public static Texture2D EventoGenerico => Asegurar(ref _eventoGenerico, "Icono_EventoGenerico", PixelEventoGenerico);

        /// <summary>Returns the matching procedural glyph for a stress event asset.</summary>
        public static Texture2D ParaEvento(EventoDefinicionSO evento) => evento switch
        {
            OlaDeCalorDefinicion => EventoCalor,
            VientoDefinicion => EventoViento,
            DeshidratacionDefinicion => EventoDeshidratacion,
            _ => EventoGenerico,
        };

        /// <summary>Returns a matching procedural icon when an achievement has no custom sprite.</summary>
        public static Texture2D ParaLogro(TipoCondicionLogro condicion) => condicion switch
        {
            TipoCondicionLogro.EstacionesConstruidas => Camara,
            TipoCondicionLogro.EventosNeutralizados => Neutralizados,
            _ => Neutralizados,
        };

        private static Texture2D Asegurar(ref Texture2D cache, string nombre, Func<float, float, Color> pixel)
        {
            if (cache != null)
            {
                return cache;
            }

            var textura = new Texture2D(Lado, Lado, TextureFormat.RGBA32, false)
            {
                name = nombre,
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };

            // 2x2 supersampling keeps diagonals and small badges crisp at 14-32px HUD scales.
            var pixeles = new Color[Lado * Lado];
            const float pasoSub = 0.25f / Lado;
            for (var y = 0; y < Lado; y++)
            {
                var vCentro = (y + 0.5f) / Lado;
                for (var x = 0; x < Lado; x++)
                {
                    var uCentro = (x + 0.5f) / Lado;
                    pixeles[(y * Lado) + x] = Muestrear2x2(uCentro, vCentro, pasoSub, pixel);
                }
            }

            textura.SetPixels(pixeles);
            textura.Apply();
            cache = textura;
            return cache;
        }

        private static Color Muestrear2x2(float u, float v, float paso, Func<float, float, Color> pixel)
        {
            var c0 = pixel(u - paso, v - paso);
            var c1 = pixel(u + paso, v - paso);
            var c2 = pixel(u - paso, v + paso);
            var c3 = pixel(u + paso, v + paso);

            var a = (c0.a + c1.a + c2.a + c3.a) * 0.25f;
            if (a <= 0.0001f)
            {
                return Transparente;
            }

            var r = ((c0.r * c0.a) + (c1.r * c1.a) + (c2.r * c2.a) + (c3.r * c3.a)) / (4f * a);
            var g = ((c0.g * c0.a) + (c1.g * c1.a) + (c2.g * c2.a) + (c3.g * c3.a)) / (4f * a);
            var b = ((c0.b * c0.a) + (c1.b * c1.a) + (c2.b * c2.a) + (c3.b * c3.a)) / (4f * a);
            return new Color(r, g, b, a);
        }

        private static Color PixelAgua(float u, float v)
        {
            var sdf = DistanciaGota(u, v, 0.5f, 0.37f, 0.26f, 0.88f);
            var color = Sobre(Transparente, AzulAguaBorde, Cobertura(sdf));
            color = Sobre(color, AzulAgua, Cobertura(sdf + 0.045f));

            var brillo = DistanciaElipse(u, v, 0.40f, 0.45f, 0.055f, 0.11f, -22f);
            color = Sobre(color, BrilloBlanco, Cobertura(brillo) * 0.72f);
            return color;
        }

        private static Color PixelEnergia(float u, float v)
        {
            var superior = DistanciaTriangulo(u, v, 0.58f, 0.90f, 0.24f, 0.46f, 0.55f, 0.50f);
            var inferior = DistanciaTriangulo(u, v, 0.42f, 0.10f, 0.76f, 0.54f, 0.45f, 0.50f);
            var sdf = Mathf.Min(superior, inferior);
            var color = Sobre(Transparente, AmbarEnergia, Cobertura(sdf));
            color = Sobre(color, AmbarEnergiaCentro, Cobertura(sdf + 0.055f) * 0.75f);
            return color;
        }

        private static Color PixelNeutralizados(float u, float v)
        {
            var dx = Mathf.Abs(u - 0.5f);
            var bordeSuperior = 0.84f - (0.06f * (dx / 0.34f));
            var bordeLateral = v >= 0.44f ? 0.34f : 0.34f * Mathf.Pow(Mathf.Clamp01((v - 0.10f) / 0.34f), 0.72f);
            var sdf = Mathf.Max(dx - bordeLateral, Mathf.Max(v - bordeSuperior, 0.10f - v));

            var color = Sobre(Transparente, EsmeraldaBorde, Cobertura(sdf));
            color = Sobre(color, EsmeraldaEscudo, Cobertura(sdf + 0.045f));

            var trazo1 = DistanciaSegmento(u, v, 0.33f, 0.48f, 0.46f, 0.34f, 0.055f);
            var trazo2 = DistanciaSegmento(u, v, 0.46f, 0.34f, 0.69f, 0.62f, 0.055f);
            var check = Mathf.Min(trazo1, trazo2);
            color = Sobre(color, BlancoSuave, Cobertura(check));
            return color;
        }

        private static Color PixelSilo(float u, float v)
        {
            var cuerpo = DistanciaCajaRedondeada(u, v, 0.5f, 0.48f, 0.28f, 0.34f, 0.10f);
            var color = Sobre(Transparente, MetalSilo, Cobertura(cuerpo));
            color = Sobre(color, FondoSilo, Cobertura(cuerpo + 0.055f));

            // Water level inside the cylindrical tank.
            var interior = cuerpo + 0.065f;
            var agua = Mathf.Max(interior, v - 0.54f);
            color = Sobre(color, AzulAgua, Cobertura(agua));

            // Subtle metallic top rim and water surface highlight.
            var tapa = DistanciaElipse(u, v, 0.5f, 0.76f, 0.24f, 0.06f, 0f);
            color = Sobre(color, MetalSilo, Cobertura(tapa));
            var superficie = DistanciaSegmento(u, v, 0.30f, 0.53f, 0.70f, 0.53f, 0.024f);
            color = Sobre(color, BrilloBlanco, Cobertura(superficie) * 0.65f);
            return color;
        }

        private static Color PixelCamara(float u, float v)
        {
            var cuerpo = DistanciaCajaRedondeada(u, v, 0.5f, 0.47f, 0.36f, 0.25f, 0.09f);
            var visor = DistanciaCajaRedondeada(u, v, 0.38f, 0.74f, 0.11f, 0.06f, 0.03f);
            var carcasa = Mathf.Min(cuerpo, visor);

            var color = Sobre(Transparente, AroCamara, Cobertura(carcasa));
            color = Sobre(color, CuerpoCamara, Cobertura(carcasa + 0.045f));

            var aroLente = DistanciaCirculo(u, v, 0.52f, 0.47f, 0.17f);
            var vidrio = DistanciaCirculo(u, v, 0.52f, 0.47f, 0.115f);
            var reflejo = DistanciaCirculo(u, v, 0.47f, 0.52f, 0.036f);
            var led = DistanciaCirculo(u, v, 0.75f, 0.62f, 0.042f);

            color = Sobre(color, AroCamara, Cobertura(aroLente));
            color = Sobre(color, LenteCamara, Cobertura(vidrio));
            color = Sobre(color, BrilloBlanco, Cobertura(reflejo));
            color = Sobre(color, LedCamara, Cobertura(led));
            return color;
        }

        private static Color PixelPausa(float u, float v)
        {
            var izq = DistanciaCajaRedondeada(u, v, 0.34f, 0.5f, 0.085f, 0.28f, 0.04f);
            var der = DistanciaCajaRedondeada(u, v, 0.66f, 0.5f, 0.085f, 0.28f, 0.04f);
            return Sobre(Transparente, BlancoSuave, Cobertura(Mathf.Min(izq, der)));
        }

        private static Color PixelVelocidad(float u, float v)
        {
            var tri1 = DistanciaTriangulo(u, v, 0.18f, 0.22f, 0.18f, 0.78f, 0.52f, 0.50f);
            var tri2 = DistanciaTriangulo(u, v, 0.50f, 0.22f, 0.50f, 0.78f, 0.84f, 0.50f);
            return Sobre(Transparente, BlancoSuave, Cobertura(Mathf.Min(tri1, tri2)));
        }

        private static Color PixelSonidoOn(float u, float v)
        {
            var color = DibujarParlante(u, v, BlancoSuave);
            var onda1 = DistanciaArcoDerecho(u, v, 0.48f, 0.5f, 0.17f, 0.72f, 0.038f);
            var onda2 = DistanciaArcoDerecho(u, v, 0.48f, 0.5f, 0.30f, 0.80f, 0.038f);
            color = Sobre(color, EsmeraldaBorde, Cobertura(Mathf.Min(onda1, onda2)));
            return color;
        }

        private static Color PixelSonidoOff(float u, float v)
        {
            var color = DibujarParlante(u, v, new Color(0.75f, 0.80f, 0.77f, 1f));
            var cruz1 = DistanciaSegmento(u, v, 0.62f, 0.36f, 0.86f, 0.64f, 0.044f);
            var cruz2 = DistanciaSegmento(u, v, 0.62f, 0.64f, 0.86f, 0.36f, 0.044f);
            color = Sobre(color, CoralSilencio, Cobertura(Mathf.Min(cruz1, cruz2)));
            return color;
        }

        private static Color PixelEventoCalor(float u, float v)
        {
            var llama = DistanciaGota(u, v, 0.5f, 0.36f, 0.26f, 0.88f);
            var lengua = DistanciaGota(u + 0.05f, v, 0.44f, 0.42f, 0.15f, 0.76f);
            var exterior = Mathf.Min(llama, lengua);
            var interior = DistanciaGota(u, v, 0.5f, 0.32f, 0.14f, 0.64f);

            var color = Sobre(Transparente, FuegoExterior, Cobertura(exterior));
            color = Sobre(color, FuegoInterior, Cobertura(interior));
            return color;
        }

        private static Color PixelEventoViento(float u, float v)
        {
            var linea1 = DistanciaSegmento(u, v, 0.14f, 0.68f, 0.68f, 0.68f, 0.042f);
            var rizo1 = DistanciaArcoSuperior(u, v, 0.68f, 0.76f, 0.085f, 0.038f);
            var linea2 = DistanciaSegmento(u, v, 0.18f, 0.48f, 0.78f, 0.48f, 0.044f);
            var linea3 = DistanciaSegmento(u, v, 0.22f, 0.28f, 0.64f, 0.28f, 0.040f);
            var rizo3 = DistanciaArcoInferior(u, v, 0.64f, 0.20f, 0.080f, 0.036f);

            var sdf = Mathf.Min(Mathf.Min(linea1, rizo1), Mathf.Min(linea2, Mathf.Min(linea3, rizo3)));
            return Sobre(Transparente, VientoCeleste, Cobertura(sdf));
        }

        private static Color PixelEventoDeshidratacion(float u, float v)
        {
            var gota = DistanciaGota(u, v, 0.5f, 0.37f, 0.26f, 0.88f);
            var color = Sobre(Transparente, DeshidratacionOcre, Cobertura(gota));

            // Dry crack lightning mark inside the amber drop to distinguish from healthy water.
            var grieta1 = DistanciaSegmento(u, v, 0.54f, 0.62f, 0.45f, 0.44f, 0.035f);
            var grieta2 = DistanciaSegmento(u, v, 0.45f, 0.44f, 0.56f, 0.41f, 0.035f);
            var grieta3 = DistanciaSegmento(u, v, 0.56f, 0.41f, 0.47f, 0.23f, 0.035f);
            var grieta = Mathf.Min(grieta1, Mathf.Min(grieta2, grieta3));
            color = Sobre(color, DeshidratacionGrieta, Cobertura(grieta));
            return color;
        }

        private static Color PixelEventoGenerico(float u, float v)
        {
            var circulo = DistanciaCirculo(u, v, 0.5f, 0.5f, 0.30f);
            return Sobre(Transparente, Color.white, Cobertura(circulo));
        }

        private static Color DibujarParlante(float u, float v, Color tono)
        {
            var caja = DistanciaCajaRedondeada(u, v, 0.24f, 0.5f, 0.09f, 0.13f, 0.03f);
            var cono = DistanciaTriangulo(u, v, 0.24f, 0.5f, 0.50f, 0.78f, 0.50f, 0.22f);
            return Sobre(Transparente, tono, Cobertura(Mathf.Min(caja, cono)));
        }

        private static float DistanciaGota(float u, float v, float cx, float cyBase, float radioBase, float puntaY)
        {
            var circulo = DistanciaCirculo(u, v, cx, cyBase, radioBase);
            var triangulo = DistanciaTriangulo(u, v, cx - radioBase * 0.94f, cyBase + radioBase * 0.24f, cx + radioBase * 0.94f, cyBase + radioBase * 0.24f, cx, puntaY);
            return Mathf.Min(circulo, triangulo);
        }

        private static float DistanciaCirculo(float u, float v, float cx, float cy, float r)
        {
            var dx = u - cx;
            var dy = v - cy;
            return Mathf.Sqrt((dx * dx) + (dy * dy)) - r;
        }

        private static float DistanciaElipse(float u, float v, float cx, float cy, float rx, float ry, float grados)
        {
            var rad = grados * Mathf.Deg2Rad;
            var dx = u - cx;
            var dy = v - cy;
            var lx = (dx * Mathf.Cos(rad)) + (dy * Mathf.Sin(rad));
            var ly = (-dx * Mathf.Sin(rad)) + (dy * Mathf.Cos(rad));
            var d = Mathf.Sqrt(((lx / rx) * (lx / rx)) + ((ly / ry) * (ly / ry)));
            return (d - 1f) * Mathf.Min(rx, ry);
        }

        private static float DistanciaCajaRedondeada(float u, float v, float cx, float cy, float hx, float hy, float r)
        {
            var qx = Mathf.Abs(u - cx) - hx + r;
            var qy = Mathf.Abs(v - cy) - hy + r;
            var fuera = Mathf.Sqrt((Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f)) + (Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)));
            var dentro = Mathf.Min(Mathf.Max(qx, qy), 0f);
            return fuera + dentro - r;
        }

        private static float DistanciaSegmento(float u, float v, float ax, float ay, float bx, float by, float grosor)
        {
            var pax = u - ax;
            var pay = v - ay;
            var bax = bx - ax;
            var bay = by - ay;
            var denom = (bax * bax) + (bay * bay);
            var h = denom > 0.00001f ? Mathf.Clamp01(((pax * bax) + (pay * bay)) / denom) : 0f;
            var dx = pax - (bax * h);
            var dy = pay - (bay * h);
            return Mathf.Sqrt((dx * dx) + (dy * dy)) - grosor;
        }

        private static float DistanciaTriangulo(float u, float v, float ax, float ay, float bx, float by, float cx, float cy)
        {
            var e0x = bx - ax;
            var e0y = by - ay;
            var e1x = cx - bx;
            var e1y = cy - by;
            var e2x = ax - cx;
            var e2y = ay - cy;

            var d0 = DistanciaSegmentoSinGrosor(u, v, ax, ay, bx, by);
            var d1 = DistanciaSegmentoSinGrosor(u, v, bx, by, cx, cy);
            var d2 = DistanciaSegmentoSinGrosor(u, v, cx, cy, ax, ay);
            var dist = Mathf.Min(d0, Mathf.Min(d1, d2));

            var signo = Mathf.Sign((e0x * e2y) - (e0y * e2x));
            var s0 = signo * (((u - ax) * e0y) - ((v - ay) * e0x));
            var s1 = signo * (((u - bx) * e1y) - ((v - by) * e1x));
            var s2 = signo * (((u - cx) * e2y) - ((v - cy) * e2x));
            var dentro = s0 <= 0f && s1 <= 0f && s2 <= 0f;
            return dentro ? -dist : dist;
        }

        private static float DistanciaSegmentoSinGrosor(float u, float v, float ax, float ay, float bx, float by) =>
            DistanciaSegmento(u, v, ax, ay, bx, by, 0f);

        private static float DistanciaArcoDerecho(float u, float v, float cx, float cy, float radio, float medioAnguloRad, float grosor)
        {
            var dx = u - cx;
            var dy = v - cy;
            var angulo = Mathf.Atan2(dy, dx);
            var anguloClampeado = Mathf.Clamp(angulo, -medioAnguloRad, medioAnguloRad);
            var px = cx + (Mathf.Cos(anguloClampeado) * radio);
            var py = cy + (Mathf.Sin(anguloClampeado) * radio);
            var ex = u - px;
            var ey = v - py;
            return Mathf.Sqrt((ex * ex) + (ey * ey)) - grosor;
        }

        private static float DistanciaArcoSuperior(float u, float v, float cx, float cy, float radio, float grosor)
        {
            var dx = u - cx;
            var dy = v - cy;
            var angulo = Mathf.Atan2(dy, dx);
            var anguloClampeado = Mathf.Clamp(angulo, -Mathf.PI * 0.5f, Mathf.PI * 0.65f);
            var px = cx + (Mathf.Cos(anguloClampeado) * radio);
            var py = cy + (Mathf.Sin(anguloClampeado) * radio);
            var ex = u - px;
            var ey = v - py;
            return Mathf.Sqrt((ex * ex) + (ey * ey)) - grosor;
        }

        private static float DistanciaArcoInferior(float u, float v, float cx, float cy, float radio, float grosor)
        {
            var dx = u - cx;
            var dy = v - cy;
            var angulo = Mathf.Atan2(dy, dx);
            var anguloClampeado = Mathf.Clamp(angulo, -Mathf.PI * 0.65f, Mathf.PI * 0.5f);
            var px = cx + (Mathf.Cos(anguloClampeado) * radio);
            var py = cy + (Mathf.Sin(anguloClampeado) * radio);
            var ex = u - px;
            var ey = v - py;
            return Mathf.Sqrt((ex * ex) + (ey * ey)) - grosor;
        }

        private static float Cobertura(float sdf) => Mathf.Clamp01(0.5f - (sdf / Suavidad));

        private static Color Sobre(Color fondo, Color encima, float cobertura)
        {
            var alpha = Mathf.Clamp01(cobertura * encima.a);
            if (alpha <= 0.0001f)
            {
                return fondo;
            }

            var outA = alpha + (fondo.a * (1f - alpha));
            if (outA <= 0.0001f)
            {
                return Transparente;
            }

            var r = ((encima.r * alpha) + (fondo.r * fondo.a * (1f - alpha))) / outA;
            var g = ((encima.g * alpha) + (fondo.g * fondo.a * (1f - alpha))) / outA;
            var b = ((encima.b * alpha) + (fondo.b * fondo.a * (1f - alpha))) / outA;
            return new Color(r, g, b, outA);
        }
    }
}
