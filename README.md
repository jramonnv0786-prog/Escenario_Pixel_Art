# Escenario Pixel Art — «Ruinas del Bosque al Atardecer»

Actividad de **diseño de un escenario pixel art** y su montaje en **Unity 6**.
Optativa de Videojuego · DAW · ILERNA.

**Autor:** Jose Ramon

> Esta rama contiene **la actividad del escenario** (entregas v1 y v2).
> El prototipo jugable desarrollado a partir de este escenario, *La Senda de las Tortugas*,
> es otra actividad y está en la rama [`entrega-final`](../../tree/entrega-final).

## Objetivo de la actividad

Diseñar un escenario de plataformas 2D en pixel art, con capas organizadas, tileset y
elementos decorativos, y montarlo en Unity como un recorrido del punto A (inicio) al punto B (meta).

## Entregas

| Versión | Fecha | Contenido |
|---|---|---|
| v1 | 18/11/2026 | Escenario completo (960x180), editable por capas (PSD y ORA), tileset y decoración, y captura del nivel montado en Unity |
| v2 | 23/11/2026 | Lo anterior + enemigo «escarabajo de musgo» (sprites 16x16), sistema de salud, bibliografía y proyecto de Unity |

Los archivos están en `Entrega_Actividad/`:
`JoseRamon_Escenario_PixelArt.zip` (v1), `JoseRamon_Escenario_PixelArt_v2.zip` (v2) y los
originales del escenario (`escenario_capas.psd`, `escenario_capas.ora` y los PNG).

## El escenario

- Resolución original de **960x180 px** (60x11 tiles de 16 px). Personaje de referencia de 16x24 px.
- **Capas**: fondo lejano (cielo al atardecer y montañas), fondo intermedio (bosque y torres en ruinas),
  terreno jugable (tilemap, decoración, punto de interés y meta) y capa de referencia (silueta y recorrido A-B).
- **Tileset** de 24 tiles y **11 elementos decorativos**: arco en ruinas, columna rota, farol, arbusto,
  setas, cartel, hierba, santuario con cristal y bandera de meta.

### Decisiones de diseño

- Luz del sol siempre desde arriba a la izquierda.
- Terreno jugable con colores saturados y contorno oscuro; fondos morados desaturados y sin contorno,
  para distinguir lo que se pisa de lo que no.
- Guía visual: faroles cálidos a lo largo del camino y cian (color complementario) en el cristal y la bandera de meta.
- Sin desenfoques ni suavizado: brillos y degradados con tramado (dithering). Los fondos se repiten en horizontal sin cortes.
- Enemigos colocados según las reglas de diseño de niveles del módulo (Blasphemous): 1 enemigo en una
  superficie de 11 tiles (mínimo 8) y 2 enemigos en una de 10 tiles (mínimo 9).

## Cómo abrirlo en Unity

1. Unity Hub → *Add* → *Add project from disk* → carpeta del repositorio (Unity 6).
2. Abre `Assets/Scenes/SampleScene` y pulsa *Play*.
3. Controles: A/D o flechas para moverse, Espacio/W para saltar y Shift para correr.

## Uso de IA

Recursos gráficos y código generados con ayuda de IA (Claude), revisados y montados en Unity.
