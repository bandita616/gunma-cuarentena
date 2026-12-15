# Documento de diseño

Se va llenando decisión a decisión. Cada decisión lleva la fecha y el porqué.

## Motor (14-12-2026)

**Unity 6** (`6000.6.3f1`, URP). Por qué: los recursos de Kurogane Touge que más valen (piezas de ropa y pelo en
`.asset`, el montaje de personajes VRoid, prefabs con LOD, materiales y sombreadores) solo funcionan en Unity; en
Godot habría que rehacerlos. Además Netcode for GameObjects es maduro para PvP con servidor dedicado, y en Android
ya hay experiencia con Kurogane. Godot ganaría solo si se empezara con arte nuevo.

## Enfoque actual (15-12-2026)

**Un solo jugador, historia por capítulos.** El multijugador queda aparcado (ver al final): primero se aprende
cada disciplina sin el peso de la red. El proyecto es también un **proyecto de aprendizaje**: programación,
estructura de proyecto, modelado en Blender y guion los hace el dueño, con Claude como profesor y revisor
(ver `docs/PLAN.md`).

| Decisión | Elegido | Consecuencia |
|---|---|---|
| Forma | **Historia por capítulos**: un viaje guiado, con zonas abiertas para explorar y escabullirse | El guion es el centro. Cada capítulo es una zona de Gunma |
| Meta | **Corte vertical: el capítulo 1**, 10–15 min jugables y terminados de verdad | Todo lo que se aprende se nota en ese capítulo |
| Estilo | **Low-poly estilo PS2**, como Kurogane: pocos polígonos, texturas pequeñas, atmósfera con luz y niebla | Alcanzable para una persona; los recursos de Kurogane valen como provisionales |
| Lugar | **Un pueblo de monte de Gunma** (Ikaho como candidato) | Se mantiene de la idea anterior |
| Recursos de Kurogane | **Provisionales**: se usan para probar desde el primer día y se sustituyen por modelos propios | No se bloquea la programación esperando el arte |

Se mantienen de la idea anterior, para concretarlos con el guion: infectados con vista y oído, sigilo y ruido,
escasez y fabricación, la noche más peligrosa, vehículos escasos y ruidosos.

## Pendiente de decidir

1. **Premisa y tema** (carril de guion): de qué va la historia en una frase.
2. Protagonista: quién es, qué quiere, qué necesita.
3. Qué pasó en Gunma: el brote y sus reglas.
4. Mecánicas del capítulo 1: qué hace el jugador minuto a minuto.
5. Cuánta supervivencia (hambre, heridas…) cabe en una historia guiada.
6. Teléfono de referencia y presupuesto de rendimiento (PC y Android).

---

## Multijugador (aparcado el 15-12-2026)

Lo decidido el 14-12-2026 para la versión multijugador. No se borra: puede volver cuando el juego de un jugador
esté hecho.

### Tipo de juego (14-12-2026)

**Mundo persistente de supervivencia, PvPvE**, con vista cenital. No hay partidas que empiezan y terminan: el
servidor está siempre encendido y el mundo sigue aunque nadie juegue. Cada grupo construye y mejora su base.
La salida de la base a buscar provisiones es el momento de riesgo; volver a casa con lo recogido es la
«extracción».

| Decisión | Elegido | Consecuencia |
|---|---|---|
| Jugadores | Hasta **12 por mundo**, grupos de **1–3** | 4–5 grupos que se conocen; pesa lo social. Más jugadores = más mundos |
| Muerte | Se pierde **lo que llevas encima** (queda en el cuerpo, saqueable); lo guardado en la base no | Cada salida es un riesgo real |
| Progreso | **Mejorar la base** | La base es el centro del juego |
| Base sin nadie conectado | **Sin protección**: cualquiera puede entrar en cualquier momento | Ver «Defensa realista» |
| Duración del mundo | **Para siempre**, sin temporadas | Ver «Desgaste del mundo» |
| Supervivencia | **Completa**: hambre, sed, heridas, frío, sueño, enfermedad y contagio por mordida | El invierno de Gunma importa; reutilizar las estaciones de Kurogane |
| Tiempo | **Ciclo acelerado**: un día dura ~2 h reales (90 min de día, 30 de noche) | La noche es más peligrosa: más infectados, poca visión |

#### Defensa realista (confirmado 14-12-2026)

En lugar de proteger la base cuando no hay nadie:

- Romper una puerta o pared **tarda y hace mucho ruido**, y el ruido atrae infectados.
- **Trampas y barricadas** que funcionan sin el dueño.
- **Escondites**: alijos enterrados o escondidos que otros tienen que encontrar (aprovechar `Escondites` de Kurogane).

#### Desgaste del mundo (confirmado 14-12-2026)

Para que un mundo eterno no quede dominado por los más antiguos:

- Las construcciones **se deterioran** sin mantenimiento; una base abandonada acaba cayéndose y quedando saqueable.
- Las provisiones de antes del brote (latas, medicinas) **se agotan** con los meses: hay que cultivar, cazar y fabricar.

### El mundo (14-12-2026)

| Decisión | Elegido | Consecuencia |
|---|---|---|
| Tamaño | **Unos 2×2 km** | A pie se cruza en ~30 min; cada grupo tiene su zona sin estar siempre encima de otro. Cabe sin carga por celdas |
| Lugar | **Un pueblo de monte de Gunma y sus alrededores** (Ikaho, ya estudiado en Kurogane, es el candidato) | Barrios, monte, bosque, campos y la carretera del puerto en poco espacio; relieve y uso del suelo reales |
| Vehículos | **Sí, escasos y ruidosos** | Aparecen averiados; hay que repararlos y conseguir gasolina. Llevan mucha carga, pero el motor atrae infectados. Se aprovechan los coches de Kurogane |

### Servidor y cuentas (14-12-2026)

| Decisión | Elegido | Consecuencia |
|---|---|---|
| Mundos | **Varios** mundos de hasta 12 | Hace falta una **base de datos central** (cuentas, en qué mundo está cada personaje) además del guardado de cada mundo, y una lista de mundos para elegir |
| Cuentas | **Google** | En Android, con la cuenta de Google del teléfono; en PC, inicio de sesión de Google en el navegador. El personaje no depende del dispositivo |
| Presupuesto del servidor | **Se decide más adelante** | No bloquea los primeros pasos: se prueba en local (host y cliente en el mismo PC) |

### Lo que quedaba por decidir

1. El mundo: confirmar Ikaho y repartir las zonas (dónde se puede construir, dónde está el botín, dónde los infectados).
2. Servidor: presupuesto al mes y dónde se aloja (UDP en un VPS o WebSockets).
3. Ver a través de las paredes: el servidor solo envía a cada jugador lo que su personaje puede ver.
4. PC contra Android en el mismo mundo: apuntado y equidad.
5. Teléfono de referencia y presupuesto de rendimiento.
6. Construcción: cuadrícula, piezas, materiales, destrucción.
7. Infectados: tipos, sentidos, hordas, comportamiento de noche.
8. Primer prototipo: lo mínimo jugable para comprobar que es divertido.
