# Pasos

Cada paso termina en algo que se puede probar en Unity. En cada uno: concepto → esqueleto con huecos → lo escribe
el dueño del proyecto → revisión.

| # | Paso | Concepto principal | Estado |
|---|---|---|---|
| 0 | Proyecto y escena de prueba | Estructura de un proyecto Unity, paquetes, Git LFS | hecho |
| 1 | Jugador con cámara cenital | CharacterController, `Time.deltaTime`, apuntar con el ratón, `LateUpdate` | en curso |
| 2 | Dos jugadores en red | Host/cliente, **autoridad**, NetworkObject, NetworkTransform | |
| 3 | Ruido y sigilo | Eventos, radios de ruido según el paso | |
| 4 | Infectado | NavMesh, máquina de estados, vista y oído | |
| 5 | Botín, inventario y crafteo | Estado en el servidor, RPC, NetworkVariable | |
| 6 | Partida y extracción | Ciclo de partida | |
| 7 | Recursos de Kurogane | Copiar assets con sus `.meta` (GUID), VRoid | |
| 8 | Servidor dedicado | Compilación de servidor, anti-trampas | |
