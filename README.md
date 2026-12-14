# La Senda de las Tortugas

Prototipo jugable de plataformas 2D hecho en **Unity 6** a partir de un escenario pixel art
(*Ruinas del Bosque al Atardecer*). Optativa de Videojuego · DAW · ILERNA.

**Autor:** Jose Ramon

## Objetivo

Recorrer el nivel de izquierda a derecha, del punto de inicio a la bandera de meta,
superando huecos, plataformas y escarabajos.

## Contenido del juego

- **Menú principal**: título y botones *Jugar* y *Salir*.
- **Nivel jugable** con colisiones, plataformas de un solo sentido, enemigos y zona de caída.
- **Enemigos**: escarabajos que patrullan y se giran en paredes y bordes. Si les saltas encima,
  se aplastan y rebotas; si te tocan de lado, pierdes salud.
- **HUD**: vidas y salud del jugador.
- **Menú de pausa** con *Escape*: *Reanudar*, *Reiniciar* y *Menú*. El juego se detiene mientras está abierto.
- **Final de nivel**: al llegar a la bandera aparece *¡Nivel completado!* con *Reiniciar* y *Salir*.
- **Audio**: música en el menú y en el nivel, y efectos de salto, pisotón, daño y pausa.

## Controles

| Acción | Teclado | Mando |
|---|---|---|
| Moverse | A / D o flechas | Stick izquierdo |
| Saltar (mantener = salto más alto) | Espacio, W o flecha arriba | Botón Sur |
| Correr | Shift | Botón Oeste |
| Pausa | Escape | Start |

## Cómo jugar

**Versión ejecutable (sin Unity):** descomprime
`Entrega_Actividad/JoseRamon_LaSendaDeLasTortugas_Windows.zip` y abre `LaSendaDeLasTortugas.exe`.

**Desde Unity:**
1. Unity Hub → *Add* → *Add project from disk* → carpeta del repositorio (Unity **6000.6.3f1**).
   La primera vez tarda unos minutos en regenerar la carpeta `Library`.
2. Abre `Assets/Scenes/01_MainMenu` y pulsa *Play*.

## Estructura del proyecto

```
Assets/
  Art/        PixelArt (fondos, decoración, enemigo, tiles), UI, Fonts, Animations, Materials
  Audio/      Music y SFX
  Prefabs/    Enemies (EnemyBeetle)
  Scenes/     01_MainMenu, 02_Level01
  Scripts/    Player, Enemies, Core, World y UI
Entrega_Actividad/   Entregas anteriores, archivos del escenario y build de Windows
```

### Scripts (5)

| Script | Responsabilidad |
|---|---|
| `Player/PlayerController2D` | Movimiento, salto y salud del jugador |
| `Enemies/Enemy` | Patrulla, pisotón y daño de los escarabajos |
| `Core/LevelManager` | Vidas, reaparición y final del nivel |
| `World/LevelTrigger` | Meta y zona de caída |
| `UI/MenuController` | Botones de los menús y pausa |

Además se usan herramientas de Unity en lugar de scripts propios: **Animator** (animación del
enemigo y parpadeo del jugador al recibir daño), **Cinemachine** (cámara con límites de nivel y
Pixel Perfect) y **eventos del Inspector** (HUD y panel de nivel completado).

## Recursos externos

| Recurso | Autor | Licencia |
|---|---|---|
| Fuente *Press Start 2P* | CodeMan38 (Google Fonts) | SIL Open Font License 1.1 |
| Música *4 Chiptunes (Adventure)*: *Stage 1* y *Stage Select* | Juhani Junkala / SubspaceAudio (OpenGameArt) | CC0 |
| Efecto de salto (*8-BIT Jump #1*) | Jesús Lastra, jalastram (OpenGameArt) | CC0 |
| Efecto de pisotón (*Fly Swatter Squish*) | qubodup (OpenGameArt) | CC0 |
| Efecto de daño (*Hurt Sound Effects*) | EZduzziteh (OpenGameArt) | CC0 |
| Efecto de pausa (*vsgame*) | Anónimo (OpenGameArt) | CC0 |
| TMP Essential Resources | Unity Technologies | Unity Companion License |

El listado completo con enlaces está en `Entrega_Actividad/Listado_Recursos_Externos.pdf`.

## Uso de IA

Recursos gráficos y código generados con ayuda de IA (Claude), revisados y montados en Unity.
