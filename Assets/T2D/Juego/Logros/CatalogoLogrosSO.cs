using System;
using System.Collections.Generic;
using T2D.Dominio;
using UnityEngine;

namespace T2D.Juego
{
    /// <summary>Reusable, editable achievement definitions for a match.</summary>
    [CreateAssetMenu(menuName = "T2D/Catálogo de logros", fileName = "CatalogoLogros")]
    public sealed class CatalogoLogrosSO : ScriptableObject
    {
        [SerializeField] private DefinicionLogro[] logros = CrearPredeterminados();

        public IReadOnlyList<DefinicionLogro> Logros => logros ?? Array.Empty<DefinicionLogro>();

        /// <summary>Default goals used by the demo and by older scenes without a catalog asset.</summary>
        public static DefinicionLogro[] CrearPredeterminados() => new[]
        {
            new DefinicionLogro("primera-estacion", "Primera estación", "Construye tu primera cámara SBC.", TipoCondicionLogro.EstacionesConstruidas, 1),
            new DefinicionLogro("red-de-camaras", "Red de cámaras", "Construye 3 cámaras SBC.", TipoCondicionLogro.EstacionesConstruidas, 3),
            new DefinicionLogro("riego-certero", "Riego certero", "Neutraliza un evento con riego de precisión.", TipoCondicionLogro.EventosNeutralizados, 1),
            new DefinicionLogro("defensa-del-vivero", "Defensa del vivero", "Neutraliza 5 eventos con riego de precisión.", TipoCondicionLogro.EventosNeutralizados, 5),
        };
    }

    /// <summary>Single achievement row as stored in a catalog asset.</summary>
    [Serializable]
    public sealed class DefinicionLogro
    {
        [SerializeField] private string identificador = string.Empty;
        [SerializeField] private string nombre = string.Empty;
        [SerializeField, TextArea] private string descripcion = string.Empty;
        [SerializeField] private Sprite icono;
        [SerializeField] private TipoCondicionLogro condicion;
        [SerializeField, Min(1)] private int objetivo = 1;

        public DefinicionLogro()
        {
        }

        public DefinicionLogro(string identificador, string nombre, string descripcion, TipoCondicionLogro condicion, int objetivo, Sprite icono = null)
        {
            this.identificador = identificador;
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.condicion = condicion;
            this.objetivo = objetivo;
            this.icono = icono;
        }

        public string Identificador => identificador;

        public string Nombre => nombre;

        public string Descripcion => descripcion;

        public Sprite Icono => icono;

        public TipoCondicionLogro Condicion => condicion;

        public int Objetivo => objetivo;

        public Logro CrearLogro() => new Logro(identificador, nombre, descripcion, condicion, objetivo);
    }
}
