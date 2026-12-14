#nullable enable
using System;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Procedural mono 44.1 kHz synthesizer generating warm, non-fatiguing gameplay SFX and a
    /// seamlessly loopable botanical ambient background track with smooth click-free envelopes.
    /// </summary>
    public static class SintetizadorDeAudio
    {
        /// <summary>Output sample rate in Hz for all procedural clips.</summary>
        public const int FrecuenciaMuestreo = 44100;

        /// <summary>Optional Resources subpath checked before procedural fallback for custom audio assets.</summary>
        public const string RutaRecursosAudio = "T2D/Audio/";

        /// <summary>Optional Resources clip name for overriding the background loop.</summary>
        public const string NombreRecursoMusica = "MusicaVivero";

        private const float DosPi = Mathf.PI * 2f;
        private const float DuracionMusicaSegundos = 16f;

        /// <summary>Returns the conventional resource name for a given SFX type.</summary>
        public static string NombreRecurso(TipoSfx tipo) => tipo.ToString();

        /// <summary>Synthesizes a procedural <see cref="AudioClip"/> for the requested SFX type.</summary>
        public static AudioClip CrearSfx(TipoSfx tipo) => tipo switch
        {
            TipoSfx.ColocarEstacion => CrearColocarEstacion(),
            TipoSfx.DesmantelarEstacion => CrearDesmantelarEstacion(),
            TipoSfx.RepararEstacion => CrearRepararEstacion(),
            TipoSfx.Riego => CrearRiego(),
            TipoSfx.EventoNeutralizado => CrearEventoNeutralizado(),
            TipoSfx.DanioAlSilo => CrearDanioAlSilo(),
            TipoSfx.Victoria => CrearVictoria(),
            TipoSfx.Derrota => CrearDerrota(),
            TipoSfx.ClicUi => CrearClicUi(),
            _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de SFX no soportado."),
        };

        /// <summary>
        /// Synthesizes a 16-second seamlessly loopable ambient botanical background loop in C major
        /// using cycle-aligned warm pad chords and soft Rhodes-like pentatonic arpeggio notes.
        /// </summary>
        public static AudioClip CrearMusicaVivero()
        {
            var totalMuestras = Mathf.RoundToInt(FrecuenciaMuestreo * DuracionMusicaSegundos);
            var muestras = new float[totalMuestras];

            // Four gentle 4-second bars in C major (Cmaj7 -> Am7 -> Fmaj7 -> G6) with overlap-add wraparound.
            float[][] acordes =
            {
                new[] { 130.81f, 196.00f, 246.94f, 329.63f },
                new[] { 110.00f, 164.81f, 196.00f, 261.63f },
                new[] { 174.61f, 220.00f, 261.63f, 329.63f },
                new[] { 196.00f, 246.94f, 293.66f, 329.63f },
            };

            for (var compas = 0; compas < acordes.Length; compas++)
            {
                var inicioCompas = compas * 4f;
                var notas = acordes[compas];
                for (var n = 0; n < notas.Length; n++)
                {
                    // Snap pad frequencies to exact integer cycles over the 16 s loop to eliminate boundary phase jumps.
                    var frecuenciaAlineada = Mathf.Round(notas[n] * DuracionMusicaSegundos) / DuracionMusicaSegundos;
                    var gananciaNota = n == 0 ? 0.13f : 0.085f;
                    SumarPadCircular(muestras, inicioCompas, 4.9f, frecuenciaAlineada, gananciaNota, 0.85f, 1.05f);
                }
            }

            // Sparse C-major pentatonic Rhodes-like plucks wrapped smoothly around the 16 s loop boundary.
            (float inicio, float frecuencia, float duracion, float ganancia)[] arpegio =
            {
                (0.25f, 523.25f, 1.35f, 0.16f), // C5
                (1.25f, 392.00f, 1.25f, 0.12f), // G4
                (2.00f, 659.25f, 1.50f, 0.15f), // E5
                (3.00f, 587.33f, 1.25f, 0.12f), // D5

                (4.25f, 440.00f, 1.40f, 0.15f), // A4
                (5.25f, 523.25f, 1.30f, 0.13f), // C5
                (6.00f, 659.25f, 1.45f, 0.15f), // E5
                (7.25f, 392.00f, 1.20f, 0.11f), // G4

                (8.25f, 523.25f, 1.40f, 0.15f), // C5
                (9.00f, 440.00f, 1.30f, 0.12f), // A4
                (10.00f, 659.25f, 1.45f, 0.15f), // E5
                (11.25f, 587.33f, 1.25f, 0.12f), // D5

                (12.25f, 587.33f, 1.40f, 0.15f), // D5
                (13.25f, 392.00f, 1.30f, 0.12f), // G4
                (14.00f, 523.25f, 1.45f, 0.14f), // C5
                (15.00f, 440.00f, 1.45f, 0.13f), // A4 (tail wraps seamlessly into bar 1)
            };

            for (var i = 0; i < arpegio.Length; i++)
            {
                var nota = arpegio[i];
                SumarNotaRhodesCircular(muestras, nota.inicio, nota.duracion, nota.frecuencia, nota.ganancia);
            }

            // Very gentle crossfade safety blend across the seam (first/last 64 samples) and soft headroom normalization.
            SuavizarEmpalmeDeBucle(muestras, 96);
            NormalizarConTecho(muestras, 0.52f);
            return CrearClip("MusicaVivero_Procedural", muestras);
        }

        private static AudioClip CrearColocarEstacion()
        {
            const float duracion = 0.145f;
            var muestras = new float[Mathf.RoundToInt(FrecuenciaMuestreo * duracion)];

            // Soft wooden mechanical pop (185 -> 115 Hz) at impact.
            SumarBarridoSeno(muestras, 0f, 0.048f, 185f, 115f, 0.42f, 0.004f, 0.032f);

            // Warm rising fifth (220 -> 330 Hz) for positive placement confirmation.
            SumarTonoCalido(muestras, 0.012f, 0.068f, 220f, 0.34f, 0.006f, 0.024f, 0.18f);
            SumarTonoCalido(muestras, 0.056f, 0.088f, 330f, 0.40f, 0.006f, 0.044f, 0.16f);

            AplicarFundidoExtremos(muestras, 0.003f, 0.010f);
            NormalizarConTecho(muestras, 0.72f);
            return CrearClip("Sfx_ColocarEstacion", muestras);
        }

        private static AudioClip CrearDesmantelarEstacion()
        {
            const float duracion = 0.165f;
            var muestras = new float[Mathf.RoundToInt(FrecuenciaMuestreo * duracion)];

            // Soft descending two-tone chime (440 Hz -> 311.13 Hz).
            SumarTonoCalido(muestras, 0.000f, 0.085f, 440.00f, 0.36f, 0.007f, 0.038f, 0.14f);
            SumarTonoCalido(muestras, 0.062f, 0.102f, 311.13f, 0.38f, 0.008f, 0.058f, 0.12f);

            AplicarFundidoExtremos(muestras, 0.003f, 0.012f);
            NormalizarConTecho(muestras, 0.65f);
            return CrearClip("Sfx_DesmantelarEstacion", muestras);
        }

        private static AudioClip CrearRepararEstacion()
        {
            const float duracion = 0.23f;
            var muestras = new float[Mathf.RoundToInt(FrecuenciaMuestreo * duracion)];

            // Bright ascending G4 -> C5 -> E5 arpeggio.
            SumarTonoBrillante(muestras, 0.000f, 0.095f, 392.00f, 0.34f, 0.005f);
            SumarTonoBrillante(muestras, 0.062f, 0.105f, 523.25f, 0.38f, 0.005f);
            SumarTonoBrillante(muestras, 0.124f, 0.106f, 659.25f, 0.42f, 0.006f);

            AplicarFundidoExtremos(muestras, 0.003f, 0.014f);
            NormalizarConTecho(muestras, 0.70f);
            return CrearClip("Sfx_RepararEstacion", muestras);
        }

        private static AudioClip CrearRiego()
        {
            const float duracion = 0.145f;
            var total = Mathf.RoundToInt(FrecuenciaMuestreo * duracion);
            var muestras = new float[total];

            // Deterministic two-stage low-pass filtered mist burst (~1350 Hz cutoff).
            uint estadoRng = 0x51A7C3D1u;
            var rc = 1f / (DosPi * 1350f);
            var dt = 1f / FrecuenciaMuestreo;
            var alfa = dt / (rc + dt);
            var filtro1 = 0f;
            var filtro2 = 0f;

            for (var i = 0; i < total; i++)
            {
                var t = (float)i / FrecuenciaMuestreo;
                var ruido = SiguienteRuido(ref estadoRng);
                filtro1 += alfa * (ruido - filtro1);
                filtro2 += alfa * (filtro1 - filtro2);

                var env = EnvolventeSuave(t, duracion, 0.016f, 0.075f);
                muestras[i] += filtro2 * env * 0.62f;
            }

            // Subtle upward water droplet ping blended gently inside the mist.
            SumarBarridoSeno(muestras, 0.026f, 0.062f, 740f, 1140f, 0.16f, 0.004f, 0.042f);

            AplicarFundidoExtremos(muestras, 0.004f, 0.014f);
            NormalizarConTecho(muestras, 0.56f);
            return CrearClip("Sfx_Riego", muestras);
        }

        private static AudioClip CrearEventoNeutralizado()
        {
            const float duracion = 0.29f;
            var muestras = new float[Mathf.RoundToInt(FrecuenciaMuestreo * duracion)];

            // Sparkling C5 -> E5 -> G5 major triad chime with gentle crystalline overtone.
            SumarTonoBrillante(muestras, 0.000f, 0.145f, 523.25f, 0.34f, 0.005f);
            SumarTonoBrillante(muestras, 0.055f, 0.165f, 659.25f, 0.36f, 0.005f);
            SumarTonoBrillante(muestras, 0.110f, 0.180f, 783.99f, 0.42f, 0.006f);

            AplicarFundidoExtremos(muestras, 0.003f, 0.020f);
            NormalizarConTecho(muestras, 0.72f);
            return CrearClip("Sfx_EventoNeutralizado", muestras);
        }

        private static AudioClip CrearDanioAlSilo()
        {
            const float duracion = 0.265f;
            var total = Mathf.RoundToInt(FrecuenciaMuestreo * duracion);
            var muestras = new float[total];

            // Resonant deep water-tank thump (110 -> 55 Hz) plus subtle hollow overtone.
            SumarBarridoSeno(muestras, 0f, duracion, 110f, 55f, 0.72f, 0.006f, 0.19f);
            SumarBarridoSeno(muestras, 0f, 0.17f, 165f, 118f, 0.18f, 0.005f, 0.12f);

            // Soft low-passed impact noise (~320 Hz cutoff) for physical tank weight.
            uint estadoRng = 0x2F9B4E73u;
            var rc = 1f / (DosPi * 320f);
            var dt = 1f / FrecuenciaMuestreo;
            var alfa = dt / (rc + dt);
            var filtro = 0f;
            var muestrasRuido = Mathf.RoundToInt(FrecuenciaMuestreo * 0.12f);

            for (var i = 0; i < muestrasRuido && i < total; i++)
            {
                var t = (float)i / FrecuenciaMuestreo;
                var ruido = SiguienteRuido(ref estadoRng);
                filtro += alfa * (ruido - filtro);
                var env = EnvolventeSuave(t, 0.12f, 0.004f, 0.095f);
                muestras[i] += filtro * env * 0.42f;
            }

            AplicarFundidoExtremos(muestras, 0.003f, 0.018f);
            NormalizarConTecho(muestras, 0.78f);
            return CrearClip("Sfx_DanioAlSilo", muestras);
        }

        private static AudioClip CrearVictoria()
        {
            const float duracion = 1.22f;
            var muestras = new float[Mathf.RoundToInt(FrecuenciaMuestreo * duracion)];

            // Uplifting warm botanical progression: C major -> G major -> luminous Cmaj9 resolution.
            SumarAcordeCalido(muestras, 0.00f, 0.42f, new[] { 261.63f, 329.63f, 392.00f }, 0.24f, 0.025f);
            SumarAcordeCalido(muestras, 0.30f, 0.44f, new[] { 293.66f, 392.00f, 493.88f }, 0.25f, 0.025f);
            SumarAcordeCalido(muestras, 0.58f, 0.64f, new[] { 261.63f, 329.63f, 392.00f, 523.25f }, 0.27f, 0.030f);

            // Delicate top melody bloom into E5 -> G5.
            SumarTonoBrillante(muestras, 0.64f, 0.42f, 659.25f, 0.22f, 0.015f);
            SumarTonoBrillante(muestras, 0.78f, 0.44f, 783.99f, 0.24f, 0.018f);

            AplicarFundidoExtremos(muestras, 0.008f, 0.080f);
            NormalizarConTecho(muestras, 0.76f);
            return CrearClip("Sfx_Victoria", muestras);
        }

        private static AudioClip CrearDerrota()
        {
            const float duracion = 1.02f;
            var muestras = new float[Mathf.RoundToInt(FrecuenciaMuestreo * duracion)];

            // Gentle somber minor descent: Em -> Dm -> Am resolution.
            SumarAcordeCalido(muestras, 0.00f, 0.38f, new[] { 220.00f, 329.63f }, 0.28f, 0.022f);
            SumarAcordeCalido(muestras, 0.30f, 0.38f, new[] { 196.00f, 293.66f }, 0.26f, 0.022f);
            SumarAcordeCalido(muestras, 0.56f, 0.46f, new[] { 110.00f, 220.00f, 261.63f }, 0.26f, 0.026f);

            AplicarFundidoExtremos(muestras, 0.008f, 0.085f);
            NormalizarConTecho(muestras, 0.70f);
            return CrearClip("Sfx_Derrota", muestras);
        }

        private static AudioClip CrearClicUi()
        {
            const float duracion = 0.036f;
            var muestras = new float[Mathf.RoundToInt(FrecuenciaMuestreo * duracion)];

            // Crisp, subtle soft wooden UI tick at 660 Hz with low gain so repeated clicks stay pleasant.
            SumarTonoCalido(muestras, 0f, duracion, 660f, 0.36f, 0.002f, 0.026f, 0.14f);

            AplicarFundidoExtremos(muestras, 0.0015f, 0.005f);
            NormalizarConTecho(muestras, 0.38f);
            return CrearClip("Sfx_ClicUi", muestras);
        }

        private static void SumarPadCircular(
            float[] destino,
            float inicioSeg,
            float duracionSeg,
            float frecuenciaHz,
            float ganancia,
            float ataqueSeg,
            float liberacionSeg)
        {
            var total = destino.Length;
            var muestraInicio = Mathf.RoundToInt(inicioSeg * FrecuenciaMuestreo);
            var cantidad = Mathf.RoundToInt(duracionSeg * FrecuenciaMuestreo);

            for (var i = 0; i < cantidad; i++)
            {
                var indice = (muestraInicio + i) % total;
                var tiempoGlobal = (float)indice / FrecuenciaMuestreo;
                var tiempoLocal = (float)i / FrecuenciaMuestreo;
                var env = EnvolventeSuave(tiempoLocal, duracionSeg, ataqueSeg, liberacionSeg);
                // Slow 0.25 Hz breathing modulation completes exact 4 cycles in 16 s.
                var respiracion = 0.90f + (0.10f * Mathf.Sin(DosPi * 0.25f * tiempoGlobal));
                var onda = Mathf.Sin(DosPi * frecuenciaHz * tiempoGlobal)
                    + (0.08f * Mathf.Sin(DosPi * frecuenciaHz * 2f * tiempoGlobal));
                destino[indice] += onda * env * respiracion * ganancia;
            }
        }

        private static void SumarNotaRhodesCircular(
            float[] destino,
            float inicioSeg,
            float duracionSeg,
            float frecuenciaHz,
            float ganancia)
        {
            var total = destino.Length;
            var muestraInicio = Mathf.RoundToInt(inicioSeg * FrecuenciaMuestreo);
            var cantidad = Mathf.RoundToInt(duracionSeg * FrecuenciaMuestreo);
            const float ataque = 0.018f;

            for (var i = 0; i < cantidad; i++)
            {
                var t = (float)i / FrecuenciaMuestreo;
                var subida = t < ataque ? 0.5f * (1f - Mathf.Cos(Mathf.PI * (t / ataque))) : 1f;
                var caidaFundamental = Mathf.Exp(-2.8f * t);
                var caidaArmonico = Mathf.Exp(-7.5f * t);
                var colaFinal = EnvolventeCola(t, duracionSeg, 0.08f);

                var fase = DosPi * frecuenciaHz * t;
                var muestra = (Mathf.Sin(fase) * caidaFundamental)
                    + (0.14f * Mathf.Sin(fase * 2f) * caidaArmonico);

                var indice = (muestraInicio + i) % total;
                destino[indice] += muestra * subida * colaFinal * ganancia;
            }
        }

        private static void SumarTonoCalido(
            float[] destino,
            float inicioSeg,
            float duracionSeg,
            float frecuenciaHz,
            float ganancia,
            float ataqueSeg,
            float liberacionSeg,
            float segundoArmonico)
        {
            var inicio = Mathf.RoundToInt(inicioSeg * FrecuenciaMuestreo);
            var cantidad = Mathf.RoundToInt(duracionSeg * FrecuenciaMuestreo);
            var limite = Mathf.Min(destino.Length, inicio + cantidad);

            for (var idx = inicio; idx < limite; idx++)
            {
                var t = (float)(idx - inicio) / FrecuenciaMuestreo;
                var env = EnvolventeSuave(t, duracionSeg, ataqueSeg, liberacionSeg);
                var fase = DosPi * frecuenciaHz * t;
                var onda = Mathf.Sin(fase) + (segundoArmonico * Mathf.Sin(fase * 2f) * Mathf.Exp(-12f * t));
                destino[idx] += onda * env * ganancia;
            }
        }

        private static void SumarTonoBrillante(
            float[] destino,
            float inicioSeg,
            float duracionSeg,
            float frecuenciaHz,
            float ganancia,
            float ataqueSeg)
        {
            var inicio = Mathf.RoundToInt(inicioSeg * FrecuenciaMuestreo);
            var cantidad = Mathf.RoundToInt(duracionSeg * FrecuenciaMuestreo);
            var limite = Mathf.Min(destino.Length, inicio + cantidad);

            for (var idx = inicio; idx < limite; idx++)
            {
                var t = (float)(idx - inicio) / FrecuenciaMuestreo;
                var subida = t < ataqueSeg ? 0.5f * (1f - Mathf.Cos(Mathf.PI * (t / ataqueSeg))) : 1f;
                var decaimiento = Mathf.Exp(-11f * (t / Mathf.Max(0.05f, duracionSeg)) * 0.38f);
                var cola = EnvolventeCola(t, duracionSeg, Mathf.Min(0.035f, duracionSeg * 0.35f));

                var fase = DosPi * frecuenciaHz * t;
                var onda = Mathf.Sin(fase)
                    + (0.18f * Mathf.Sin(fase * 2f) * Mathf.Exp(-14f * t))
                    + (0.08f * Mathf.Sin(fase * 3f) * Mathf.Exp(-24f * t));
                destino[idx] += onda * subida * decaimiento * cola * ganancia;
            }
        }

        private static void SumarAcordeCalido(
            float[] destino,
            float inicioSeg,
            float duracionSeg,
            float[] frecuenciasHz,
            float gananciaTotal,
            float ataqueSeg)
        {
            var gananciaPorNota = gananciaTotal / Mathf.Max(1, frecuenciasHz.Length);
            var liberacion = duracionSeg * 0.55f;
            for (var i = 0; i < frecuenciasHz.Length; i++)
            {
                SumarTonoCalido(destino, inicioSeg, duracionSeg, frecuenciasHz[i], gananciaPorNota, ataqueSeg, liberacion, 0.14f);
            }
        }

        private static void SumarBarridoSeno(
            float[] destino,
            float inicioSeg,
            float duracionSeg,
            float frecuenciaInicioHz,
            float frecuenciaFinHz,
            float ganancia,
            float ataqueSeg,
            float liberacionSeg)
        {
            var inicio = Mathf.RoundToInt(inicioSeg * FrecuenciaMuestreo);
            var cantidad = Mathf.RoundToInt(duracionSeg * FrecuenciaMuestreo);
            var limite = Mathf.Min(destino.Length, inicio + cantidad);
            var fase = 0f;
            var dt = 1f / FrecuenciaMuestreo;

            for (var idx = inicio; idx < limite; idx++)
            {
                var t = (float)(idx - inicio) / FrecuenciaMuestreo;
                var progreso = Mathf.Clamp01(t / Mathf.Max(0.001f, duracionSeg));
                var frecuencia = frecuenciaInicioHz * Mathf.Pow(frecuenciaFinHz / frecuenciaInicioHz, progreso);
                fase += DosPi * frecuencia * dt;

                var env = EnvolventeSuave(t, duracionSeg, ataqueSeg, liberacionSeg);
                destino[idx] += Mathf.Sin(fase) * env * ganancia;
            }
        }

        private static float EnvolventeSuave(float t, float duracion, float ataque, float liberacion)
        {
            var factor = 1f;
            if (ataque > 0f && t < ataque)
            {
                factor *= 0.5f * (1f - Mathf.Cos(Mathf.PI * (t / ataque)));
            }

            if (liberacion > 0f && t > duracion - liberacion)
            {
                var restante = Mathf.Clamp01((duracion - t) / liberacion);
                factor *= 0.5f * (1f - Mathf.Cos(Mathf.PI * restante));
            }

            return factor;
        }

        private static float EnvolventeCola(float t, float duracion, float cola)
        {
            if (cola <= 0f || t <= duracion - cola)
            {
                return 1f;
            }

            var restante = Mathf.Clamp01((duracion - t) / cola);
            return 0.5f * (1f - Mathf.Cos(Mathf.PI * restante));
        }

        private static void AplicarFundidoExtremos(float[] muestras, float ataqueSeg, float salidaSeg)
        {
            var nAtaque = Mathf.Min(muestras.Length / 2, Mathf.RoundToInt(ataqueSeg * FrecuenciaMuestreo));
            for (var i = 0; i < nAtaque; i++)
            {
                var f = 0.5f * (1f - Mathf.Cos(Mathf.PI * ((float)i / nAtaque)));
                muestras[i] *= f;
            }

            var nSalida = Mathf.Min(muestras.Length / 2, Mathf.RoundToInt(salidaSeg * FrecuenciaMuestreo));
            for (var i = 0; i < nSalida; i++)
            {
                var indice = muestras.Length - 1 - i;
                var f = 0.5f * (1f - Mathf.Cos(Mathf.PI * ((float)i / nSalida)));
                muestras[indice] *= f;
            }
        }

        private static void SuavizarEmpalmeDeBucle(float[] muestras, int ventana)
        {
            if (muestras.Length < ventana * 2)
            {
                return;
            }

            var diferencia = muestras[0] - muestras[muestras.Length - 1];
            for (var i = 0; i < ventana; i++)
            {
                var peso = 0.5f * (1f - ((float)i / ventana));
                muestras[i] -= diferencia * peso;
                muestras[muestras.Length - 1 - i] += diferencia * peso;
            }
        }

        private static void NormalizarConTecho(float[] muestras, float techo)
        {
            var pico = 0f;
            for (var i = 0; i < muestras.Length; i++)
            {
                var abs = Mathf.Abs(muestras[i]);
                if (abs > pico)
                {
                    pico = abs;
                }
            }

            if (pico <= 0.0001f)
            {
                return;
            }

            var escala = pico > techo ? techo / pico : Mathf.Min(1.25f, techo / pico);
            for (var i = 0; i < muestras.Length; i++)
            {
                muestras[i] = Mathf.Clamp(muestras[i] * escala, -0.95f, 0.95f);
            }
        }

        // Xorshift32 deterministic PRNG keeps procedural mist/thump synthesis identical across runs.
        private static float SiguienteRuido(ref uint estado)
        {
            estado ^= estado << 13;
            estado ^= estado >> 17;
            estado ^= estado << 5;
            return ((estado / (float)uint.MaxValue) * 2f) - 1f;
        }

        private static AudioClip CrearClip(string nombre, float[] muestras)
        {
            var clip = AudioClip.Create(nombre, muestras.Length, 1, FrecuenciaMuestreo, false);
            clip.SetData(muestras, 0);
            return clip;
        }
    }
}
