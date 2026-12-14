# Pasos

Cada paso termina en algo que se puede probar en Unity. En cada uno: concepto → esqueleto con huecos → lo escribe
el dueño del proyecto → revisión. Las decisiones de diseño que falten se toman al llegar al paso que las necesita.

| # | Paso | Concepto principal | Estado |
|---|---|---|---|
| 0 | Proyecto y escena de prueba | Estructura de un proyecto Unity, paquetes, Git LFS | hecho (falta abrirlo en Unity) |
| 1 | Jugador con cámara cenital | CharacterController, `Time.deltaTime`, apuntar con el ratón, `LateUpdate` | en curso |
| 2 | Dos jugadores en red | Host/cliente, **autoridad**, NetworkObject, NetworkTransform; qué ve cada uno (paredes) | |
| 3 | Ruido y sigilo | Eventos, radios de ruido según el paso | |
| 4 | Infectado | NavMesh, máquina de estados, vista y oído | |
| 5 | Botín e inventario | Estado en el servidor, RPC, NetworkVariable | |
| 6 | Necesidades | Hambre, sed, heridas, frío, sueño, enfermedad, contagio | |
| 7 | Construcción | Cuadrícula, piezas, colocar y romper (lento y ruidoso) | |
| 8 | Guardar el mundo | Serializar el estado, cargarlo al arrancar | |
| 9 | Ciclo de día y desgaste | Tiempo del mundo, deterioro, agotamiento | |
| 10 | Recursos de Kurogane | Copiar assets con sus `.meta` (GUID), VRoid | |
| 11 | Servidor dedicado y cuentas Google | Compilación de servidor, base de datos central, inicio de sesión | |
