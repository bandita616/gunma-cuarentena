# Gunma Cuarentena (nombre provisional)

Juego de supervivencia y sigilo con **vista cenital** para **un jugador**, con historia por capítulos. El protagonista entra a un
pueblo de montaña de Gunma tomado por los infectados, busca provisiones, fabrica lo que necesita y tiene que
salir vivo.

Usa como provisionales los recursos de **Kurogane Touge** (personajes VRoid, fauna, árboles, pueblos, noche y niebla), que se van sustituyendo por modelos propios hechos en Blender.

Plataformas: **PC (Windows)** y **Android**. Motor: **Unity 6** (`6000.6.3f1`, la misma versión que Kurogane), URP.

## Abrir el proyecto

1. `git lfs install` (una vez por equipo).
2. Unity Hub → **Add → Add project from disk** → esta carpeta.
3. La primera vez Unity baja los paquetes (ver `Packages/manifest.json`). Si pregunta por el nuevo sistema de
   entrada, acepta y deja que reinicie el editor.

## Paquetes principales

| Paquete | Para qué |
|---|---|
| Netcode for GameObjects | Red (aparcado: el juego es de un jugador por ahora) |
| Unity Transport | Transporte de red (aparcado) |
| AI Navigation | NavMesh: los infectados caminan esquivando paredes |
| Input System | Teclado, ratón, mando y táctil |
| URP | El render, igual que en Kurogane |
| UniVRM | Los personajes VRoid de Kurogane |

## Cómo se construye

Paso a paso, aprendiendo en el proceso: ver `docs/PLAN.md`. Diseño en `docs/DISENO.md`.
