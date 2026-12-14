#nullable enable
using System;

namespace T2D.Dominio
{
    /// <summary>
    /// Immutable volume and mute settings for music and sound effects, computing effective output gains.
    /// </summary>
    public sealed class ConfiguracionDeAudio : IEquatable<ConfiguracionDeAudio>
    {
        /// <summary>Minimum valid normalized volume.</summary>
        public const float VolumenMinimo = 0f;

        /// <summary>Maximum valid normalized volume.</summary>
        public const float VolumenMaximo = 1f;

        /// <summary>Default normalized music volume.</summary>
        public const float VolumenMusicaPredeterminado = 0.35f;

        /// <summary>Default normalized SFX volume.</summary>
        public const float VolumenSfxPredeterminado = 0.75f;

        /// <summary>Default audio configuration (music 35%, SFX 75%, unmuted).</summary>
        public static ConfiguracionDeAudio Predeterminada { get; } = new ConfiguracionDeAudio();

        /// <summary>Creates a configuration initialized with default volume levels and unmuted state.</summary>
        public ConfiguracionDeAudio()
            : this(VolumenMusicaPredeterminado, VolumenSfxPredeterminado, false)
        {
        }

        /// <summary>Creates a configuration with clamped volume values and explicit mute state.</summary>
        public ConfiguracionDeAudio(float volumenMusica, float volumenSfx, bool silenciado = false)
        {
            VolumenMusica = LimitarVolumen(volumenMusica, VolumenMusicaPredeterminado);
            VolumenSfx = LimitarVolumen(volumenSfx, VolumenSfxPredeterminado);
            Silenciado = silenciado;
        }

        /// <summary>Stored music volume clamped to [0, 1].</summary>
        public float VolumenMusica { get; }

        /// <summary>Stored SFX volume clamped to [0, 1].</summary>
        public float VolumenSfx { get; }

        /// <summary>True when all audio output is muted.</summary>
        public bool Silenciado { get; }

        /// <summary>Effective music gain applied to playback (0 when muted).</summary>
        public float GananciaMusicaEfectiva => Silenciado ? 0f : VolumenMusica;

        /// <summary>Effective SFX gain applied to playback (0 when muted).</summary>
        public float GananciaSfxEfectiva => Silenciado ? 0f : VolumenSfx;

        /// <summary>Returns a copy with an updated clamped music volume.</summary>
        public ConfiguracionDeAudio ConVolumenMusica(float volumen) =>
            new ConfiguracionDeAudio(LimitarVolumen(volumen, VolumenMusica), VolumenSfx, Silenciado);

        /// <summary>Returns a copy with an updated clamped SFX volume.</summary>
        public ConfiguracionDeAudio ConVolumenSfx(float volumen) =>
            new ConfiguracionDeAudio(VolumenMusica, LimitarVolumen(volumen, VolumenSfx), Silenciado);

        /// <summary>Returns a copy with an updated mute flag while preserving stored volumes.</summary>
        public ConfiguracionDeAudio ConSilenciado(bool silenciado) =>
            new ConfiguracionDeAudio(VolumenMusica, VolumenSfx, silenciado);

        /// <summary>Returns a copy with the mute flag inverted.</summary>
        public ConfiguracionDeAudio AlternarSilencio() => ConSilenciado(!Silenciado);

        /// <summary>Clamps a volume into [0, 1], safely guarding NaN and infinite values.</summary>
        public static float LimitarVolumen(float valor, float respaldoSiEsNaN = VolumenMinimo)
        {
            if (float.IsNaN(valor))
            {
                return LimitarValorFinito(respaldoSiEsNaN);
            }

            if (float.IsPositiveInfinity(valor) || valor > VolumenMaximo)
            {
                return VolumenMaximo;
            }

            if (float.IsNegativeInfinity(valor) || valor < VolumenMinimo)
            {
                return VolumenMinimo;
            }

            return valor;
        }

        /// <inheritdoc />
        public bool Equals(ConfiguracionDeAudio? other)
        {
            if (ReferenceEquals(null, other))
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return VolumenMusica.Equals(other.VolumenMusica)
                && VolumenSfx.Equals(other.VolumenSfx)
                && Silenciado == other.Silenciado;
        }

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is ConfiguracionDeAudio otra && Equals(otra);

        /// <inheritdoc />
        public override int GetHashCode() => HashCode.Combine(VolumenMusica, VolumenSfx, Silenciado);

        /// <summary>Value equality operator.</summary>
        public static bool operator ==(ConfiguracionDeAudio? izquierda, ConfiguracionDeAudio? derecha) =>
            Equals(izquierda, derecha);

        /// <summary>Value inequality operator.</summary>
        public static bool operator !=(ConfiguracionDeAudio? izquierda, ConfiguracionDeAudio? derecha) =>
            !Equals(izquierda, derecha);

        private static float LimitarValorFinito(float valor)
        {
            if (float.IsNaN(valor) || float.IsNegativeInfinity(valor) || valor < VolumenMinimo)
            {
                return VolumenMinimo;
            }

            return float.IsPositiveInfinity(valor) || valor > VolumenMaximo ? VolumenMaximo : valor;
        }
    }
}
