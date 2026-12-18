# Instrucciones para Claude en este repositorio

Proyecto Unity 6 (URP) del juego Gunma Cuarentena: sigilo y supervivencia con vista cenital, **un jugador, historia
por capítulos**, low-poly estilo PS2. El multijugador está aparcado. Ver `README.md` y `docs/DISENO.md`.

- Responder siempre en español.
- **Es un proyecto de aprendizaje.** El dueño quiere aprender programación, estructura de proyecto, Blender y
  guion para no depender de una IA. Seguir `docs/PLAN.md` y su forma de trabajo:
  - Programación: explicar el concepto y el porqué, dar un esqueleto con huecos (`TODO`), revisar su código. No
    escribir pasos enteros por él salvo que lo pida. Nivel: C# y Unity básico.
  - Blender: ejercicios con referencias y corrección de sus capturas. Parte de cero.
  - Guion: preguntas y técnica, comentarios a lo que escriba. **No escribir el guion por él.**
  - Al terminar un paso, marcarlo en `docs/PLAN.md`.
- **Guía interactiva** (`guia/`): cada paso superado se convierte en una lección interactiva para él y para
  otros. Seguir `guia/README.md`: no hay lección sin paso hecho, y las réplicas de interfaz las valida él.
- Git: cada cambio en una rama aparte; mensajes en Conventional Commits con cuerpo en español. No mencionar a
  Claude ni a Anthropic ni agregar `Co-Authored-By` en commits, PRs o comentarios.
- Código: C#, namespaces `Cuarentena.*`. No crear namespaces llamados `Camera`, `Input` ni `Editor` (ocultan los
  tipos de Unity). Textos del juego en español.
- Recursos de Kurogane Touge (`bandas6/kurogane-touge`): se copian con sus `.meta` para conservar los GUID.
