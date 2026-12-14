# Spec 004 · Sprint 2, un juego que se gana o se pierde

Fecha: 23 nov 2026 · Autor: Nicolás Ramírez · Estado: **aprobada por Nicolás el 12 dic 2026 para sus UT** · actualizada el 12 dic 2026 · Sprint 2 en Worki: 24 nov a 15 dic 2026

## 1. Problema y contexto

El Sprint 1 dejó el tablero listo. Hay mapa, rutas, pasillos, cámaras, créditos, silo y tres eventos de estrés. Pero la cámara SBC no hace nada y los eventos siempre llegan al silo, así que no hay forma de ganar ni de perder.

El Sprint 2 en Worki tiene 16 UT. Tres vienen del Sprint 1 y solo esperan sus PA (1686, 1787, 1689), tres son continuaciones (1809, 1810, 1811) y diez son nuevas. Esta spec cubre las diez nuevas. El profesor suprimió el Sprint 3, así que la 1754 y la 1748 quedan fuera. Sus secciones se mantienen solo como referencia y no se implementan.

Plan del equipo y reparto: doc "Plan Sprint 2 · T2D".

## 2. Usuarios afectados

| Usuario | Qué necesita |
|---|---|
| Jugador | Entender para qué sirve la cámara, defender el vivero y saber si ganó o perdió. |
| Profesor (PO) | Ejecutar cada PA desde su UT, con nombres que se entiendan sin tecnicismos. |
| Equipo T2D | Código separado por UT, con tests, para trabajar en paralelo sin chocar. |

## 3. Alcance

| Orden | UT | Nombre | HIP | Programa | Qué cambia en el juego |
|---|---|---|---|---|---|
| 70 | 1750 | Controlar silo principal | 4 | Nicolás | El silo avisa una sola vez que se agotó y muestra su agua en el mapa. |
| 80 | 1691 | Plantas | 2 | Benjamín | Cada plantín tiene su hidratación y se marchita en 0. |
| 90 | 1693 | Reemplazar plantas | 2 | Ryan | Un plantín marchito se reemplaza pagando créditos. |
| 100 | 1752 | Detectar focos críticos | 6 | Pablo | La cámara muestra el estrés de los plantines en su cobertura y marca los focos. |
| 110 | 1749 | Generar créditos | 4 | Monserrat | Nodo solar que suma créditos de agua cada 10 s. |
| 120 | 1751 | Gestionar riego de precisión | 4 | Monserrat | La cámara riega sus focos y neutraliza los eventos que pasan por su cobertura. |
| 130 | 1756 | Gestionar Derrota | 1 | Nicolás | Pantalla de derrota. |
| 140 | 1755 | Gestionar Victoria | 1 | Nicolás | Pantalla de victoria. |
| 150 | 1708 | Alertas sonoras | 3 | Nicolás | Alerta cuando la hidratación de un pasillo cae de golpe, con botón para silenciar. |
| 160 | 1702 | Logros | 4 | Ryan | Logros que se desbloquean durante la partida. |
| — | 1754 | Evaluar estado de la partida | 2 | Nicolás | Fuera del sprint, no se implementa. El nivel trae una cantidad fija de eventos y el juego decide si se ganó o se perdió. |
| — | 1748 | Gestionar créditos de agua y energía | 4 | Benjamín | Fuera del sprint, no se implementa. Créditos validados y aviso cuando no alcanzan. |

Las continuaciones 1809, 1810 y 1811 quedan fuera de esta spec hasta que el profesor diga qué espera en cada una.

### Fuera de alcance

- La 1754 y la 1748, porque el profesor suprimió el Sprint 3. Las demás UT del Backlog tampoco se tocan.
- Oleadas con dificultad creciente (1790).
- Modo Teléfono Móvil (1764). La 1751 responde solo a las cámaras en este sprint.
- Guardar logros entre partidas. Depende del sistema de guardado (1704).
- Opacidad de lentes (1767), priorización de objetivos y configuración de cámaras y clima (1758, 1759).
- Silo destruido por daño a su estructura. En este sprint el silo solo se agota.
- Arte final, sonido, guardado, menú principal y build para móvil.
- Cambiar las reglas de las UT del Sprint 1. Sus PA tienen que seguir pasando.

## 4. Criterios de aceptación

### 1748 Gestionar créditos de agua y energía (fuera del sprint)

**CA-1748-1 · Créditos iniciales del nivel**
- Dado el nivel `Nivel_Olmue` con 300 de agua y 150 de energía,
- cuando empieza la partida,
- entonces el HUD muestra "Agua 300 · Energía 150".

**CA-1748-2 · Valores obligatorios y por defecto**
- Dado un nivel con créditos iniciales negativos,
- cuando se carga,
- entonces la partida no parte y la consola dice qué valor está mal. Si el nivel no define créditos, parte con 0 y 0.

**CA-1748-3 · Aviso de créditos insuficientes**
- Dado que no alcanzan los créditos para una cámara,
- cuando el jugador la elige,
- entonces el contador que falta se ve en rojo por 1,5 s y la previsualización dice "Créditos insuficientes".

**CA-1748-4 · Visualización de la interfaz**
- El HUD muestra nombre del nivel, agua, energía y medidor del silo sin taparse con el mapa en 16:9.

### 1750 Controlar silo principal

**CA-1750-1 · Medidor del silo**
- Dado el silo con capacidad 100,
- cuando un evento le resta 30,
- entonces el medidor baja a 70 % y el rótulo sobre el silo dice "70".

**CA-1750-2 · Aviso de silo agotado una sola vez**
- Dado el silo con 10 de agua,
- cuando recibe 30 de daño y después otros 10,
- entonces queda en 0 y avisa que se agotó una sola vez.

**CA-1750-3 · Valores obligatorios**
- Dado un nivel con capacidad de silo 0 o negativa,
- cuando se carga,
- entonces la partida no parte y la consola lo explica.

**CA-1750-4 · Visualización de la interfaz**
- El silo se ve en el mapa con su agua y el HUD muestra "Silo agotado" cuando llega a 0.

### 1691 Plantas

**CA-1691-1 · Cada plantín con su hidratación**
- Dado un pasillo de 6 plantines,
- cuando empieza la partida,
- entonces cada plantín parte con hidratación 100.

**CA-1691-2 · La deshidratación sigue igual**
- Dado un vector de deshidratación a 1 casilla o menos de un pasillo,
- cuando pasa,
- entonces todos los plantines de ese pasillo bajan su hidratación según el daño, como en la 1690.

**CA-1691-3 · Plantín marchito**
- Dado un plantín con hidratación 5,
- cuando recibe 10 de daño,
- entonces queda en 0, se ve gris y marchito, y no vuelve a subir solo.

**CA-1691-4 · Visualización de la interfaz**
- El rótulo del pasillo muestra su hidratación promedio y cuántos plantines están marchitos.

### 1693 Reemplazar plantas

**CA-1693-1 · Reemplazar un plantín marchito**
- Dado un plantín marchito y 20 de agua en créditos,
- cuando el jugador lo toca y confirma "Reemplazar plantín · 10 agua",
- entonces se descuentan 10 de agua y el plantín vuelve con hidratación 100.

**CA-1693-2 · Sin créditos no se reemplaza**
- Dado un plantín marchito y 5 de agua,
- cuando el jugador intenta reemplazarlo,
- entonces no se cobra nada y aparece "Créditos insuficientes".

**CA-1693-3 · Solo los marchitos**
- Dado un plantín vivo,
- cuando el jugador lo toca,
- entonces no aparece la opción de reemplazar.

**CA-1693-4 · Visualización de la interfaz**
- El panel muestra especie, estado y costo del reemplazo, con Confirmar y Cancelar.

### 1754 Evaluar estado de la partida (fuera del sprint)

Quedó fuera. La 1755 y la 1756 se reestiman para cubrir CA-1754-1 a CA-1754-4.

**CA-1754-1 · Cantidad fija de eventos**
- Dado un nivel configurado con 12 eventos,
- cuando aparecen los 12,
- entonces no aparecen más y el aviso de próximo evento dice "Sin eventos".

**CA-1754-2 · Derrota**
- Dado que el silo llega a 0,
- cuando el juego evalúa el estado,
- entonces la partida queda en Derrota y no aparecen más eventos.

**CA-1754-3 · Victoria**
- Dado que ya aparecieron todos los eventos, ninguno sigue en camino y el silo tiene agua,
- cuando el juego evalúa el estado,
- entonces la partida queda en Victoria.

**CA-1754-4 · Sigue en curso**
- Dado que quedan eventos por aparecer o en camino y el silo tiene agua,
- entonces la partida sigue en curso.

**CA-1754-5 · Valores obligatorios**
- Dado un nivel con 0 eventos o una cantidad negativa,
- cuando se carga,
- entonces la partida no parte y la consola lo explica.

### 1752 Detectar focos críticos

**CA-1752-1 · Mapa térmico en la cobertura**
- Dada una cámara instalada junto a un pasillo,
- cuando el juego corre,
- entonces los plantines dentro de su cobertura se tiñen de verde a rojo según su estrés hídrico.

**CA-1752-2 · Focos críticos**
- Dado un plantín con hidratación 30 o menos dentro de la cobertura,
- entonces se marca como foco crítico con un aviso sobre él.

**CA-1752-3 · Fuera de la cobertura no se ve**
- Dado un plantín estresado fuera de toda cobertura,
- entonces no se tiñe ni se marca.

**CA-1752-4 · Cámara fuera de servicio**
- Dada una cámara con integridad 0,
- entonces no detecta focos.

**CA-1752-5 · Visualización de la interfaz**
- La cobertura de la cámara se ve como un área tenue y la leyenda explica el mapa térmico.

### 1751 Gestionar riego de precisión

**CA-1751-1 · Riega los focos**
- Dada una cámara con un foco crítico en su cobertura y agua en créditos,
- cuando pasa su tiempo de recarga,
- entonces lanza una ráfaga, el foco sube su hidratación según la potencia y se descuenta el agua de la ráfaga.

**CA-1751-2 · Neutraliza eventos**
- Dado un evento de intensidad 3 que pasa por la cobertura,
- cuando recibe 3 ráfagas,
- entonces queda neutralizado, desaparece sin dañar el silo y cuenta como neutralizado.

**CA-1751-3 · Sin agua no hay ráfaga**
- Dado que los créditos de agua no alcanzan para una ráfaga,
- entonces la cámara no lanza ráfagas.

**CA-1751-4 · Configuración sin código**
- La potencia, la recarga y el agua por ráfaga se cambian en `Camara_SBC`, y la intensidad en cada evento, sin modificar código.

**CA-1751-5 · Visualización de la interfaz**
- Cada ráfaga se ve como gotas sobre las casillas regadas y el evento muestra su intensidad restante.

### 1755 Gestionar Victoria

**CA-1755-1 · Pantalla de victoria**
- Dada una partida que queda en Victoria,
- entonces el juego se detiene y aparece "¡Vivero a salvo!" con eventos neutralizados y agua del silo.

**CA-1755-2 · Jugar de nuevo**
- Cuando el jugador toca "Jugar de nuevo",
- entonces el nivel parte desde cero.

### 1756 Gestionar Derrota

**CA-1756-1 · Pantalla de derrota**
- Dada una partida que queda en Derrota,
- entonces el juego se detiene y aparece "El silo se agotó" con los eventos neutralizados.

**CA-1756-2 · Reintentar**
- Cuando el jugador toca "Reintentar",
- entonces el nivel parte desde cero.

### 1749 Generar créditos

**CA-1749-1 · Nodo solar en el panel**
- Dado el panel de construcción,
- entonces muestra "Nodo solar" con su costo en agua y energía, junto a la cámara SBC.

**CA-1749-2 · Genera créditos cada 10 s**
- Dado un nodo solar instalado,
- cuando pasan 10 s,
- entonces suma su producción a los créditos de agua y sube el texto "+5 agua" sobre su casilla.

**CA-1749-3 · Fuera de servicio no genera**
- Dado un nodo solar con integridad 0 por el viento,
- entonces deja de generar créditos.

**CA-1749-4 · Configuración sin código**
- El costo, la producción y el intervalo se cambian en su definición de estación, sin modificar código.

**CA-1749-5 · Visualización de la interfaz**
- El nodo se distingue de la cámara en el mapa y muestra cuánto falta para la próxima producción.

### 1708 Alertas sonoras

**CA-1708-1 · Alerta por caída brusca**
- Dado un pasillo cuya hidratación promedio baja 20 puntos o más en menos de 5 s,
- entonces suena una alerta y el rótulo del pasillo parpadea en rojo.

**CA-1708-2 · Sin repetir**
- Dado que ya sonó la alerta de un pasillo,
- cuando vuelve a caer dentro de los 5 s siguientes,
- entonces no suena de nuevo.

**CA-1708-3 · Valores obligatorios y/o valores por defecto**
- Dado que el jugador no tocó el botón de sonido,
- entonces el sonido está activado. El umbral y la ventana de tiempo vienen con 20 puntos y 5 s si el nivel no los define.

**CA-1708-4 · Silenciar**
- Cuando el jugador toca el botón de sonido,
- entonces las alertas dejan de sonar, pero el rótulo sigue parpadeando.

**CA-1708-5 · Visualización de la interfaz**
- El botón de sonido del HUD muestra si está activado o silenciado.

### 1702 Logros

**CA-1702-1 · Logros de la partida**
- Hay 4 logros. "Vivero a salvo" se gana con la victoria. "Ahorro de agua", con la victoria y el silo en 80 % o más. "Cazador de eventos", al neutralizar 10 eventos. "Constructor", al instalar 5 estaciones.

**CA-1702-2 · Aviso al desbloquear**
- Dado que se cumple la condición de un logro,
- entonces aparece "Logro desbloqueado" con su nombre por 3 s.

**CA-1702-3 · Una vez por partida**
- Dado un logro ya desbloqueado,
- cuando se cumple otra vez su condición,
- entonces no vuelve a avisar.

**CA-1702-4 · Panel de logros**
- Cuando el jugador abre el panel de logros,
- entonces ve los 4, los desbloqueados marcados y los otros con su condición.

**CA-1702-5 · Visualización de la interfaz**
- El panel y el aviso se ven sin tapar el HUD ni la pantalla de fin de partida.

### Todas las UT

**CA-0 · Sin regresiones**
- Todos los tests EditMode pasan, incluidos los del Sprint 1, y la consola queda sin errores en Play.

## 5. Casos borde y de error

- Dos cámaras cubren el mismo foco: cada una riega por su cuenta, sin pasar de 100.
- Un evento se neutraliza en la misma casilla donde llega al silo: cuenta como neutralizado y no daña.
- El silo se agota mientras quedan eventos: gana la derrota.
- El último evento se neutraliza y el silo tiene agua: victoria aunque haya plantines marchitos.
- Se desmantela una cámara a mitad de una ráfaga: la ráfaga no se aplica.
- Se desmantela un nodo solar: deja de generar y devuelve el 50 % de su costo, como la 1766.
- Varias alertas a la vez: suena una sola y parpadean todos los pasillos que cayeron.
- Pausa activa: no hay ráfagas ni recargas. Las pantallas de fin de partida se ven igual.
- Jugar de nuevo desde la pausa deja la velocidad en x1.

## 6. Requisitos no funcionales

- Reglas en C# puro dentro de `Dominio`, sin UnityEngine, con tests EditMode.
- Todo valor de juego se configura en los ScriptableObjects de `Contenido`.
- Sin cambios destructivos en la escena ni en los prefabs. Lo nuevo lo crean componentes que ya están, o se agrega con el menú del editor.
- Los sonidos se generan en código, sin archivos de audio nuevos en el repositorio.
- 60 fps con 12 eventos y 6 cámaras. Las gotas usan un pool, sin crear objetos por ráfaga.
- Cada interfaz nueva con su PA "Visualización de la interfaz". Las que reciben datos con "Valores obligatorios y/o valores por defecto".
