# Plan 004 · Sprint 2, un juego que se gana o se pierde

Estado: **aprobado por Nicolás el 12 dic 2026 para sus UT** · actualizado el 12 dic 2026

## Decisiones

| # | Decisión | Por qué | Alternativa descartada |
|---|---|---|---|
| D1 | La hidratación pasa al plantín (`Plantin.Hidratacion`). El pasillo expone el promedio y la cantidad de marchitos. | La microaspersión y el reemplazo actúan sobre plantines sueltos. | Seguir con una hidratación por pasillo, que no permite focos individuales. |
| D2 | La regla de la 1690 no cambia. Un vector a 1 casilla o menos de un pasillo deshidrata a todos sus plantines. | Las PA de la 1690 siguen en Aplicar PA y tienen que pasar igual. | Deshidratar solo los plantines al alcance. |
| D3 | Un plantín es foco crítico con hidratación 30 o menos (`Hidratacion.UmbralSeco`). El estrés hídrico es `100 − hidratación`. | Reusa el umbral de "Seco" que ya se ve en el mapa. | Un índice aparte con su propio umbral. |
| D4 | La cobertura de la cámara es su radio actual, con distancia de Chebyshev. El "cono" se dibuja sobre ese cuadrado. | Es la misma cobertura que ya prueba la 1687 y que usa el viento. | Un cono con ángulo y dirección, que pide rotar la cámara. |
| D5 | Cada evento tiene `Intensidad`. Cada ráfaga dentro de la cobertura le resta `Potencia`. En 0 el evento queda neutralizado y vuelve al pool sin dañar el silo. Va en la 1751, porque la 1753 quedó en el backlog. | Es la mecánica de torre que eligió el equipo el 23 nov. | Ráfagas que solo riegan plantas. |
| D6 | Cada ráfaga gasta agua de los créditos. El nodo solar de la 1749 los repone. | Da sentido a los créditos y a la eficiencia hídrica del enunciado. | Ráfagas gratis. |
| D7 | `EstadoDePartida` en el dominio decide EnCurso, Victoria o Derrota. Lo evalúa cada vez que cambia el silo o termina un evento. | Se prueba sin Unity y no depende del orden de los `Update`. | Revisar el estado en un `Update` de Unity. |
| D8 | El nivel define `TotalDeEventos`. El generador para al llegar a ese número. Va en la 1755, porque la 1754 quedó fuera. | La victoria necesita un final. Oleadas por nivel quedan para la 1790. | Generador infinito. |
| D9 | Las pantallas de fin de partida usan IMGUI como el resto, detienen el tiempo y recargan la escena para volver a jugar. | Sigue la interfaz del Sprint 1, sin paquetes nuevos. | uGUI o UI Toolkit en este sprint. |
| D10 | Nombres de clases y miembros en español, como el código del Sprint 1. | El proyecto ya usa esa convención y el equipo la conoce. | Cambiar a inglés solo el código nuevo. |
| D11 | Valores por defecto propuestos: intensidad 3, potencia 1, recarga 1,5 s, 2 de agua por ráfaga, 15 de hidratación por ráfaga, 12 eventos, reemplazo a 10 de agua, nodo solar a 40 agua y 20 energía que produce 5 de agua cada 10 s. | Son puntos de partida para probar. Se ajustan en `Contenido` sin código. | — |
| D12 | El nodo solar es una segunda `DefinicionEstacion` con `Produccion` e `IntervaloSegundos`. Usa la misma construcción, validación, integridad y desmantelado. | Reusa la 1678, la 1687, la 1689 y la 1766 sin duplicar reglas. | Un tipo de objeto aparte. |
| D13 | El sonido de la alerta se genera en código con `AudioClip.Create`. El silencio es una preferencia de la partida. | Sin archivos de audio en Git ni LFS. | Un `.wav` importado. |
| D14 | Los logros viven en memoria durante la partida. | Guardar entre partidas depende de la 1704, que está en el backlog. | `PlayerPrefs` ahora. |

## Modelo de datos (dominio, C# puro)

| Tipo | Cambio | Usado por |
|---|---|---|
| `Plantin` | Nuevo. `Posicion`, `Especie`, `Hidratacion`, `EstaMarchito`, `EstresHidrico`, `EsFocoCritico`. | 1691, 1693, 1752, 1751, 1708 |
| `PasilloDePlantines` | `Plantines`, `HidratacionPromedio`, `CantidadMarchitos`. `Hidratacion` se mantiene como promedio para la vista actual. | 1691 |
| `Hidratacion` | `Hidratar(int)` que no pasa de 100 ni revive a un marchito. `Restablecer()` para el reemplazo. | 1691, 1693, 1751 |
| `ServicioDeReemplazo` | Nuevo. `Reemplazar(Plantin) → Resultado<Plantin, string>`. | 1693 |
| `Silo` | Evento `Agotado`, una sola vez. | 1750, 1756 |
| `DatosDeNivel` | `TotalDeEventos`, `CostoReemplazo`. Validación en `ConstructorDeNivel`. | 1750, 1755, 1693 |
| `DefinicionEvento` | `Intensidad`. | 1751 |
| `EventoEstres` | `IntensidadRestante`, `RecibirRafaga(int) → bool neutralizado`, `FueNeutralizado`. | 1751 |
| `DefinicionEstacion` | `Potencia`, `RecargaSegundos`, `AguaPorRafaga`, `HidratacionPorRafaga` para la cámara. `Produccion` e `IntervaloSegundos` para el nodo solar. | 1751, 1749 |
| `DetectorDeFocos` | Nuevo. `PlantinesEnCobertura(Estacion, RegistroDePasillos)` y `Focos(…)`. Una cámara fuera de servicio devuelve vacío. | 1752, 1751 |
| `Microaspersor` | Nuevo. Uno por cámara. `Avanzar(segundos, nivel, eventosActivos) → Rafaga?`. | 1751 |
| `Rafaga` | Nuevo. Casillas regadas, plantines hidratados y eventos neutralizados. | 1751, 1702 |
| `GeneradorSolar` | Nuevo. Uno por nodo solar. `Avanzar(segundos) → Costo?` con lo producido. Fuera de servicio no produce. | 1749 |
| `DetectorDeCaidas` | Nuevo. Mira la hidratación promedio de cada pasillo en una ventana de tiempo y avisa una vez por caída. | 1708 |
| `RegistroDeLogros` | Nuevo. Los 4 logros con su condición, `Desbloqueados` y evento `Desbloqueado`. | 1702 |
| `EstadoDePartida` | Nuevo. Unión `EnCurso / Victoria / Derrota` con contadores de eventos aparecidos, activos y neutralizados. | 1755, 1756, 1702 |

`Rafaga?` y `Resultado<…>` siguen el patrón del Sprint 1: `null` solo cuando no tocaba lanzar, y los fallos esperados van como `Resultado` con mensaje.

## Contratos principales

```csharp
public sealed class EstadoDePartida
{
    public EstadoDePartida(int totalDeEventos, Silo silo);
    public FasePartida Fase { get; }              // EnCurso, Victoria, Derrota
    public int Aparecidos { get; }
    public int Activos { get; }
    public int Neutralizados { get; }
    public event Action<FasePartida>? Cambio;     // se dispara una vez por fase final
    public bool PuedeAparecer { get; }            // EnCurso && Aparecidos < total
    public void RegistrarAparicion();
    public void RegistrarFin(bool fueNeutralizado);
}

public sealed class Microaspersor
{
    public Microaspersor(Estacion estacion);
    public Rafaga? Avanzar(float segundos, Nivel nivel, IReadOnlyList<EventoEstres> activos);
}
```

## Unity (Juego)

| Archivo | Cambio |
|---|---|
| `Juego/Plantines/VistaPasillos.cs` | Un sprite por plantín, color por su hidratación, gris si está marchito. |
| `Juego/Plantines/RotuloDePasillo.cs` | Promedio y marchitos. Panel de reemplazo al tocar un marchito. |
| `Juego/Construccion/VistaCobertura.cs` | Nuevo. Área tenue, mapa térmico y marca de foco. Lo agrega `VistaEstacion` al iniciar. |
| `Juego/Construccion/VistaMicroaspersor.cs` | Nuevo. Avanza el `Microaspersor` y dibuja las gotas desde un pool. |
| `Juego/Eventos/GeneradorDeEventos.cs` | Respeta `EstadoDePartida.PuedeAparecer` y pasa la lista de eventos activos. |
| `Juego/Eventos/VistaEventoEstres.cs` | Muestra la intensidad restante y vuelve al pool al neutralizarse. |
| `Juego/Interfaz/HudDePartida.cs` | Contador en rojo cuando no alcanza, silo agotado. |
| `Juego/Interfaz/PantallaFinDePartida.cs` | Nuevo. Victoria y derrota, con Jugar de nuevo y Reintentar. |
| `Juego/Construccion/VistaNodoSolar.cs` | Nuevo. Avanza el `GeneradorSolar`, muestra la recarga y el texto de lo producido. |
| `Juego/Interfaz/AlertaSonora.cs` | Nuevo. Sonido generado en código, parpadeo del rótulo y botón de silencio en el HUD. |
| `Juego/Interfaz/PanelDeLogros.cs` | Nuevo. Aviso de logro y panel con los 4 logros. |
| `Juego/Mapa/NivelDefinicion.cs`, `Juego/Construccion/EstacionDefinicionSO.cs`, `Juego/Eventos/EventoDefinicionSO.cs` | Campos nuevos con valores por defecto de D11. |
| `Editor/` | El menú agrega los componentes nuevos a `Partida` sin regenerar `Generado`. |

## Tests nuevos (EditMode)

Un archivo por UT, como en el Sprint 1: `SiloTests`, `PlantasTests`, `ReemplazarPlantasTests`, `FocosCriticosTests`, `GenerarCreditosTests`, `RiegoDePrecisionTests`, `FinDePartidaTests`, `AlertasSonorasTests`, `LogrosTests` y `EstadoDePartidaTests`, que va con la 1755. Cada CA con al menos un test o una prueba manual descrita en el README.

## Riesgos y mitigaciones

| Riesgo | Mitigación |
|---|---|
| D1 rompe tests de la 1686 o la 1690. | El pasillo mantiene `Hidratacion` y `DistanciaA`. Se corren todos los tests antes de cada PR. |
| La 1750 ya tiene gran parte en el código y la desviación pasa del 15 %. | Reestimar antes de empezar, con lo que realmente falta. |
| 1752 y 1751 tocan los mismos archivos. | Pablo deja `DetectorDeFocos` en `main` antes de que Monserrat empiece el `Microaspersor`. |
| 1702 y 1708 quedan al final y no alcanzan. | No hay Sprint 3, así que no pueden pasar a una continuación. La 1708 se programa del 7 al 9/12 y la 1702 del 9 al 14/12. El 10/12 se revisa el avance con el profesor. |
| El sprint partió con 4 días sin avance. | Cerrar las 3 UT del Sprint 1 el 30/11 y partir la 1752 lo antes posible. |
| El profesor cambia la selección de UT. | Cada UT tiene su sección y sus tareas. Se saca la que no entre sin tocar las demás. |
| Escena y prefabs en conflicto en Git. | Nadie edita la escena a mano. Los componentes nuevos los agrega el menú. |
