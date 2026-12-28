# Guía de trabajo

Para cualquier IA o persona que toque este proyecto. Léela entera antes de cambiar nada.

## Qué es
Juego de rehabilitación en VR para la plataforma KAT Walk Mini S con HTC Vive. URP y SteamVR.

**Unity 6000.0.49f1, exacta, para los dos.** No aceptes actualizar el proyecto ni sus paquetes: con Unity 6000.7 el paquete OpenVR no compila, y un proyecto convertido no vuelve atrás bien.
Trabajan dos personas a la vez, cada una quizá con su propia IA. El diseño del juego aún no está decidido: no lo inventes, pregunta.

## Prohibido tocar
No edites, muevas, renombres, actualices ni borres nada de esto, ni sus `.meta`:

- `Assets/PlayerWithWalker.prefab`, `Assets/PlayerWithWalker 1.prefab`, `Assets/padre.prefab`
- `Assets/Follow.cs`, `HeadFollow.cs`, `pruebacabeza.cs`, `followTimer.cs`: el jugador depende de ellos
- `Assets/KAT/`, `Assets/SteamVR/`, `Assets/SteamVR_Input/`, `Assets/SteamVR_Resources/`, `Assets/StreamingAssets/`, `Assets/XR/`

Es la biblioteca con la que funciona la plataforma. Si algo parece mal ahí, avisa a tu usuario y no lo arregles.
En las escenas, el objeto `PlayerWithWalker` tampoco se cambia: no apliques ni reviertas sus overrides. Nuestro código puede leerlo, no modificarlo.

Cosas que parecen errores y se dejan como están:
- `KATXRWalker` tiene `xr` y `eye` vacíos. Así venía del proyecto original.
- El prefab contiene un script que falta. En las escenas ya está quitado.
- El suelo está a 0,1 m de altura, igual que en el original.

## Dónde va cada cosa

| Carpeta | Contenido |
|---|---|
| `Assets/_Juego/Escenas` | Escenas |
| `Assets/_Juego/Scripts` | Código nuestro |
| `Assets/_Juego/Prefabs` | Objetos del juego |
| `Assets/_Juego/Materiales`, `Audio`, `Ajustes` | Según haga falta |
| `Assets/_Terceros/<NombrePack>` | Assets comprados, sin modificar |

Todo lo nuevo va en `_Juego`. No dejes archivos sueltos en `Assets`.

## Reparto entre los dos

| Zona | Quién | Escena propia | Toca |
|---|---|---|---|
| Lógica | POR ASIGNAR | `Pruebas_Logica` | `Scripts`, `Ajustes` |
| Escenario | POR ASIGNAR | `Pruebas_Escenario` | `Materiales`, `Audio`, `_Terceros` |
| Compartido | Se avisa antes | `Principal` | `Prefabs`, `ProjectSettings`, `Packages` |

**Si eres una IA:** antes de empezar averigua para quién trabajas y qué zona lleva. Si no está claro, pregunta.
Si la tarea obliga a tocar la zona del otro o algo compartido, dilo y espera confirmación.

- Nunca dos personas a la vez en la misma escena o prefab: Git no los mezcla bien.
- Prueba en tu escena. A `Principal` solo llegan cosas ya probadas, y mejor como prefab.

## Git
Al empezar:
1. `git status`. Si hay cambios que no son tuyos, no los borres ni los subas: pregunta.
2. `git fetch` y mira `git branch -r` para saber en qué anda el otro.
3. Con `main` al día, crea una rama corta: `logica/…` o `escenario/…`.

Al terminar:
1. Comprueba que Unity no da errores en la consola.
2. Revisa `git diff --stat`. Unity reescribe archivos solo: descarta los que no tengan que ver con tu tarea.
3. Añade los archivos por su nombre, nunca `git add .`. Cada archivo va con su `.meta`.
4. Pull request pequeño a `main`, a diario si se puede.

No hagas:
- `push --force`, `reset --hard` ni `clean` sin que tu usuario lo pida.
- Commits directos a `main`.
- Conflictos en `.unity` o `.prefab` resueltos a mano. Quedaos con una versión y repetid el otro cambio en Unity.
- Mover o renombrar assets fuera de Unity. Se rompen las referencias.

## Objetos y assets comprados
Los assets no han llegado. Cada objeto es un prefab nuestro preparado para cambiar solo el aspecto. Copia `Prefabs/ObjetoBase`:

- **Raíz:** lógica, `Rigidbody`, collider y agarre de SteamVR (`Interactable`, `Throwable`).
- **Hijo `Modelo`:** solo lo visual. Ahora es un cubo; al llegar el pack se sustituye su contenido.

Reglas:
- Ningún script busca mallas, materiales ni nombres de dentro de `Modelo`.
- No edites los prefabs del pack. Mete una instancia suya dentro de `Modelo`.
- Tamaños, cantidades, tiempos y dificultad van en ScriptableObjects de `Ajustes`, no escritos en el código.
- Un pack nuevo entra en su propio commit, sin demos, y comprobando que sea para URP.

El agarre es el de SteamVR (`Valve.VR.InteractionSystem`). No uses XR Interaction Toolkit aunque el paquete esté instalado.

## Código
- Un componente, una tarea. Namespace `RehabSim`.
- Referencias por el inspector, no con `GameObject.Find`.
- Comentarios y nombres en español.
- Es para pacientes: evita giros o movimientos bruscos de cámara.

## Al acabar una tarea
Di qué has cambiado, qué has probado y qué no. Que compile no significa que funcione en la plataforma: si no se ha probado con gafas y KAT, dilo.
