# Juego 3D en Unity

Una esfera recorre dos zonas conectadas recolectando monedas doradas mientras esquiva obstáculos.
Al recoger todas las monedas de la Zona 1 se abre una puerta que da paso, por una pasarela, a la Zona 2.
Al recoger todas las monedas del juego aparece el mensaje de victoria y el temporizador se detiene.

- Versión de Unity: 6000.2.3f1 (Unity 6.2), URP
- Controles: flechas o WASD para moverse · R para reiniciar
- Asignatura: Desarrollo de Video Juegos (TILE22) - INACAP
- Evaluación: Sumativa 3 — Proyecto 3D: Interacción Avanzada, UI, Escenarios y Mecánicas Complejas

## Cómo jugar
1. Abrir el proyecto con Unity 6000.2.3f1.
2. Abrir `Assets/Scenes/SampleScene.unity` y presionar Play.

## Cumplimiento de la pauta

| Requisito | Implementación |
|---|---|
| **A. Obstáculos y barreras** | Zona 1: muros bajos, bloque y pilares estáticos (material `Obstaculo`, BoxCollider/CapsuleCollider). Zona 2: barreras móviles (`ObstaculoMovil.cs`) y un molinete giratorio (`ObstaculoGiratorio.cs`), con Rigidbody cinemático para empujar al jugador de forma fluida. |
| **B. Coleccionable tipo moneda** | Cilindro delgado con cara en relieve (materiales `Oro` y `OroBorde`), gira y flota con `Rotador.cs`. Prefab actualizado: `Assets/Prefabs/Coleccionable.prefab`. |
| **C. UI con TextMeshPro** | `Canvas HUD` con paneles estilizados: contador de monedas en tiempo real (arriba-izquierda), objetivo de la zona (arriba-centro), avisos temporales (centro) y controles (abajo-izquierda). |
| **D. Sistema de victoria** | `GameManager.cs` detecta cuando se recogen todas las monedas y activa por código el panel "¡Ganaste! Monedas recolectadas: X" con el tiempo final. |
| **E. Dos escenarios conectados** | Zona 1 → puerta (`Puerta.cs`) → pasarela con barandas → Zona 2. La puerta bloquea el paso hasta completar la Zona 1. `ZonaTrigger.cs` detecta la entrada a la Zona 2 y guarda un punto de reaparición; la cámara y el control se mantienen. |
| **F. Temporizador** | `Temporizador.cs` incrementa el tiempo con `Time.deltaTime`, lo muestra en formato mm:ss.d (arriba-derecha) y se detiene al ganar. |

## Scripts (`Assets/Script/`)

| Script | Función |
|---|---|
| `Movimiento.cs` | Movimiento del jugador con fuerzas, recolección de monedas, reaparición si cae, detención al ganar. |
| `CamaraController.cs` | Cámara que sigue al jugador con un offset fijo. |
| `Rotador.cs` | Giro y flotación de las monedas. |
| `GameManager.cs` | Conteo de monedas por zona, apertura de puerta, UI, victoria y reinicio. |
| `Temporizador.cs` | Tiempo de juego en pantalla. |
| `Puerta.cs` | Animación de apertura de la puerta. |
| `ObstaculoMovil.cs` | Obstáculo que va y viene entre dos puntos. |
| `ObstaculoGiratorio.cs` | Barra giratoria. |
| `ZonaTrigger.cs` | Trigger de entrada a la Zona 2. |

`Assets/Editor/ConstructorNivel.cs` contiene la herramienta de editor usada para armar el nivel
(menú *Herramientas > Construir Nivel Sumativa 3*) y `Compilar.cs` genera el ejecutable de Windows.
