# Instrucciones para Claude en este repositorio

Proyecto Unity 6 (URP) del juego Gunma Cuarentena: sigilo y supervivencia, vista cenital, PvPvE online. Ver `README.md`.

- Responder siempre en español.
- **El dueño quiere aprender en el proceso.** Ir por los pasos de `docs/PASOS.md`, uno a uno. En cada paso:
  explicar el concepto y el porqué, dar un esqueleto con huecos (`TODO`) para que lo escriba él, y luego revisar
  su código. No escribir pasos enteros por él salvo que lo pida. Nivel: C# y Unity básico.
- Git: cada cambio en una rama aparte; mensajes en Conventional Commits con cuerpo en español. No mencionar a
  Claude ni a Anthropic ni agregar `Co-Authored-By` en commits, PRs o comentarios.
- Código: C#, namespaces `Cuarentena.*`. No crear namespaces llamados `Camera`, `Input` ni `Editor` (ocultan los
  tipos de Unity). Textos del juego en español.
- Recursos de Kurogane Touge (`bandas6/kurogane-touge`): se copian con sus `.meta` para conservar los GUID.
