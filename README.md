# Gunma Cuarentena (nombre provisional)

Juego de supervivencia y sigilo con **vista cenital** y **PvPvE online**: varios grupos de jugadores entran a un
pueblo de montaña de Gunma tomado por los infectados, buscan provisiones, fabrican lo que necesitan y tienen que
salir vivos. Los infectados son una amenaza para todos; los otros jugadores pueden ser aliados o rivales.

Aprovecha los recursos de **Kurogane Touge** (personajes VRoid, fauna, árboles, pueblos, noche y niebla).

Plataformas: **PC (Windows)** y **Android**. Motor: **Unity 6** (`6000.6.3f1`, la misma versión que Kurogane), URP.

## Abrir el proyecto

1. `git lfs install` (una vez por equipo).
2. Unity Hub → **Add → Add project from disk** → esta carpeta.
3. La primera vez Unity baja los paquetes (ver `Packages/manifest.json`). Si pregunta por el nuevo sistema de
   entrada, acepta y deja que reinicie el editor.

## Paquetes principales

| Paquete | Para qué |
|---|---|
| Netcode for GameObjects | Sincronizar jugadores, infectados y objetos por red |
| Unity Transport | El transporte de los paquetes de red (UDP, o WebSockets) |
| AI Navigation | NavMesh: los infectados caminan esquivando paredes |
| Input System | Teclado, ratón, mando y táctil |
| URP | El render, igual que en Kurogane |
| UniVRM | Los personajes VRoid de Kurogane |

## Cómo se construye

Paso a paso, aprendiendo en el proceso (ver `docs/PASOS.md`).
