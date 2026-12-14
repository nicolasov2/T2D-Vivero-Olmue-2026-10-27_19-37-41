#nullable enable
using System;
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>
    /// Fase 7. Editable wave plan of a level: its waves, each with its events, spawn interval and the
    /// preparation pause that follows it, plus the bonus for launching a wave early. Loaded from
    /// <see cref="RutaRecursos"/>, so the scene and the level asset stay untouched.
    /// </summary>
    [CreateAssetMenu(menuName = "T2D/Plan de oleadas", fileName = "Oleadas_Olmue")]
    public sealed class PlanDeOleadasSO : ScriptableObject
    {
        /// <summary>Resources path of the Olmué plan (Contenido/Resources/T2DOleadas/Oleadas_Olmue.asset).</summary>
        public const string RutaRecursos = "T2DOleadas/Oleadas_Olmue";

        [SerializeField] private OleadaSerializada[] oleadas = Array.Empty<OleadaSerializada>();
        [Tooltip("Créditos de agua al lanzar una oleada antes de que termine la pausa de preparación.")]
        [SerializeField] private int bonificacionAgua = 15;
        [Tooltip("Créditos de energía al lanzar una oleada antes de que termine la pausa de preparación.")]
        [SerializeField] private int bonificacionEnergia;

        /// <summary>
        /// Builds the domain plan for a level with <paramref name="totalDelNivel"/> events, filling
        /// <paramref name="tipos"/> with the event asset of each kind index; fails with the reason.
        /// </summary>
        public Resultado<PlanDeOleadas, string> ADominio(int totalDelNivel, List<EventoDefinicionSO> tipos)
        {
            tipos.Clear();
            if (bonificacionAgua < 0 || bonificacionEnergia < 0)
            {
                return Resultado<PlanDeOleadas, string>.Fallo("La bonificación por adelantar una oleada no puede ser negativa.");
            }

            var definiciones = new List<DefinicionDeOleada>(oleadas.Length);
            for (var i = 0; i < oleadas.Length; i++)
            {
                var oleada = oleadas[i];
                var entradas = new List<EntradaDeOleada>();
                foreach (var entrada in oleada?.Eventos ?? Array.Empty<EntradaSerializada>())
                {
                    if (entrada?.Evento == null)
                    {
                        return Resultado<PlanDeOleadas, string>.Fallo($"La oleada {i + 1} tiene un evento sin asignar.");
                    }

                    var errorDelEvento = entrada.Evento.BuscarError();
                    if (errorDelEvento.Length > 0)
                    {
                        return Resultado<PlanDeOleadas, string>.Fallo(errorDelEvento);
                    }

                    var tipo = tipos.IndexOf(entrada.Evento);
                    if (tipo < 0)
                    {
                        tipos.Add(entrada.Evento);
                        tipo = tipos.Count - 1;
                    }

                    entradas.Add(new EntradaDeOleada(tipo, entrada.Cantidad));
                }

                var nombre = oleada?.Nombre ?? string.Empty;
                var intervalo = oleada?.Intervalo ?? 0f;
                var pausa = oleada?.SegundosDePreparacion ?? 0f;
                var error = DefinicionDeOleada.BuscarError(nombre, entradas, intervalo, pausa);
                if (error.Length > 0)
                {
                    return Resultado<PlanDeOleadas, string>.Fallo($"Oleada {i + 1}: {error}");
                }

                definiciones.Add(new DefinicionDeOleada(nombre, entradas, intervalo, pausa));
            }

            return PlanDeOleadas.Crear(definiciones, new Costo(bonificacionAgua, bonificacionEnergia), totalDelNivel);
        }

        /// <summary>One wave as edited in the inspector.</summary>
        [Serializable]
        public sealed class OleadaSerializada
        {
            [SerializeField] private string nombre = "Oleada";
            [SerializeField] private EntradaSerializada[] eventos = Array.Empty<EntradaSerializada>();
            [Tooltip("Segundos entre eventos. Debe ser mayor que 0.")]
            [SerializeField] private float intervalo = 4f;
            [Tooltip("Pausa de preparación después de esta oleada. Mayor que 0 salvo en la última, que no tiene pausa.")]
            [SerializeField] private float segundosDePreparacion = 12f;

            /// <summary>Themed name shown to the player.</summary>
            public string Nombre => nombre;

            /// <summary>Events of the wave.</summary>
            public IReadOnlyList<EntradaSerializada> Eventos => eventos;

            /// <summary>Seconds between events.</summary>
            public float Intervalo => intervalo;

            /// <summary>Preparation pause after this wave.</summary>
            public float SegundosDePreparacion => segundosDePreparacion;
        }

        /// <summary>How many events of one kind a wave brings, as edited in the inspector.</summary>
        [Serializable]
        public sealed class EntradaSerializada
        {
            [SerializeField] private EventoDefinicionSO? evento = null;
            [Tooltip("Eventos de este tipo en la oleada. Debe ser mayor que 0.")]
            [SerializeField] private int cantidad = 1;

            /// <summary>Kind of event.</summary>
            public EventoDefinicionSO? Evento => evento;

            /// <summary>Events of this kind.</summary>
            public int Cantidad => cantidad;
        }
    }
}
