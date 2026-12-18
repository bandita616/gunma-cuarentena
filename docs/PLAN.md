# Plan de aprendizaje

Meta: **el capítulo 1 jugable** (corte vertical, 10–15 min). Varios carriles avanzan a la vez hacia esa meta
(más de 10 h a la semana: dos carriles en paralelo).

**Cómo se trabaja:** el dueño hace el trabajo; Claude explica, propone ejercicios y revisa.

- **Programación:** concepto → esqueleto con huecos (`TODO`) → lo escribe él → revisión.
- **Blender:** ejercicio con referencias → él modela → manda capturas → corrección. Claude no ve Blender: el
  trabajo es 100 % suyo.
- **Guion:** preguntas y técnica → él escribe → comentarios. Claude no escribe el guion.
- **Estructura:** se decide junto y lo escribe él en los documentos.

Estado: `—` pendiente · `en curso` · `hecho`.

## Hitos

| Hito | Qué se puede hacer al llegar | Pasos |
|---|---|---|
| **1. Se mueve** | Caminar por un pueblo de bloques grises; el primer objeto modelado por ti está en Unity; la premisa está escrita | P1–P3, B1–B3, G1–G2, E1–E2, N1 |
| **2. Se esconde** | Escabullirse de un infectado que oye y ve; morir y volver a intentarlo | P4–P6, D1, B4–B5, G3–G4 |
| **3. Tiene historia** | El capítulo 1 se juega de principio a fin con sus escenas, aunque sea en gris | P7–P9, G5–G7, N2 |
| **4. Capítulo 1** | Tu personaje modelado y animado, arte, sonido; probado con otras personas | B6–B9, S1, T1 |

## Programación (P)

| # | Paso | Concepto | Estado |
|---|---|---|---|
| P1 | Jugador con cámara cenital | CharacterController, `Time.deltaTime`, apuntar con el ratón, `LateUpdate` | en curso |
| P2 | Entrada para teclado, mando y táctil | Input System con acciones, separar «qué quiere el jugador» de «qué tecla pulsó» | — |
| P3 | Interactuar: puertas, recoger objetos | Interfaces (`IInteractuable`), detección cercana, eventos | — |
| P4 | Ruido y sigilo | Eventos estáticos, radios de ruido, agacharse y correr | — |
| P5 | Infectado | NavMesh, **máquina de estados**, vista (cono y línea de visión) y oído | — |
| P6 | Vida, daño y muerte | Componentes que se comunican, reiniciar desde un punto de control | — |
| P7 | Inventario y fabricación | **ScriptableObjects**: datos separados del código | — |
| P8 | Guardado | Serializar a JSON, cargar al arrancar | — |
| P9 | Escenas de historia y diálogo | Diálogo desde datos, Timeline, disparadores | — |

## Estructura del proyecto (E)

| # | Paso | Concepto | Estado |
|---|---|---|---|
| E1 | Carpetas y convenciones | Dónde va cada cosa y por qué; nombres | — |
| E2 | Tablero de tareas | GitHub Projects: tareas, hitos, ramas y PR enlazados | — |
| E3 | Assemblies | `.asmdef`: compilar más rápido y separar sistemas | — |
| E4 | Escenas y prefabs | Prefabs y variantes, escenas por zona, escena de arranque | — |

## Blender (B), desde cero

| # | Paso | Qué haces | Estado |
|---|---|---|---|
| B1 | Interfaz y navegación | Moverte por la vista, seleccionar, mover/rotar/escalar, modos objeto y edición | — |
| B2 | Primeros objetos | Una lata, una caja de madera y una puerta, en low-poly; exportar a FBX y verlos en Unity | — |
| B3 | UV y textura estilo PS2 | Desplegar UV, pintar una textura pequeña (64–128 px), paleta limitada | — |
| B4 | Kit modular del pueblo | Paredes, ventanas y tejado japonés que encajan en una cuadrícula | — |
| B5 | Personaje: bloqueo | Modelar el cuerpo con formas simples a partir de vistas de frente y perfil | — |
| B6 | Personaje: detalle, UV y textura | Cara, ropa y pelo low-poly; textura | — |
| B7 | Rig | Esqueleto y pesos (pintar influencias); probar poses | — |
| B8 | Animación | Ciclo de caminar, correr, agacharse; exportar a Unity (Humanoid) | — |
| B9 | Infectado | Variación del personaje: deformar, rasgar ropa, otra animación de andar | — |

## Guion (G)

| # | Paso | Técnica | Estado |
|---|---|---|---|
| G1 | Premisa y tema | La historia en una frase; de qué trata «por debajo» | — |
| G2 | Protagonista | Deseo (lo que quiere) frente a necesidad (lo que le falta); su herida | — |
| G3 | El mundo y el brote | Reglas del mundo; qué pasó en Gunma; qué se ve y qué se calla | — |
| G4 | Estructura del juego entero | Tres actos repartidos en capítulos; arco del protagonista | — |
| G5 | Escaleta del capítulo 1 | Momento a momento: qué pasa, qué siente el jugador, qué juega | — |
| G6 | Escenas y diálogo | Subtexto: lo que se dice y lo que se quiere decir | — |
| G7 | Narrativa con el escenario | Contar sin palabras: notas, objetos, lugares | — |

## Otros carriles

| # | Paso | Qué es | Estado |
|---|---|---|---|
| D1 | Sigilo en papel | Probar las reglas de ruido y vista con papel, fichas y dados antes de programarlas | — |
| N1 | Greybox del pueblo | La zona del capítulo 1 con bloques grises: recorridos, escondites, líneas de visión | — |
| N2 | Greybox del capítulo 1 | El recorrido completo, con los momentos de la escaleta en su sitio | — |
| S1 | Sonido | Grabar con el celular (pasos, puertas, cristales), editar en Audacity, mezclar en Unity | — |
| T1 | Pruebas con jugadores | Dar el juego a otros y observar sin ayudar | — |
| — | Guía interactiva | Cada paso superado se convierte en una lección en `guia/` (ver `guia/README.md`) | en curso |
| — | Diario de desarrollo | Cada semana: qué aprendiste y qué falló, en `docs/diario/` | — |
