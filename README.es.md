# Advize_ValheimMods (fork para servidores mixtos)

[English](README.md) | **Español**

Fork de los mods de Valheim de [Advize](https://github.com/AdvizeGH/Advize_ValheimMods). Este fork solo cambia **PlantEverything** y **PlantEasily**. El resto de mods del repositorio está igual que en el original.

El objetivo del fork es que los dos mods se puedan usar en un servidor dedicado donde **no todos los jugadores tienen mods**. Quien no instala nada entra y juega con normalidad.

## Descarga e instalación

1. Instala [BepInEx para Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).
2. Descarga los DLL de la [última release](https://github.com/Charlisim/Advize_ValheimMods/releases/latest).
3. Copia cada DLL a `Valheim/BepInEx/plugins/`. Puede ir en una subcarpeta.
4. Arranca el juego. Los archivos de configuración se crean solos en `Valheim/BepInEx/config/`.

| Mod | DLL | Dónde se instala |
| --- | --- | --- |
| PlantEverything 1.21.4 | `Advize_PlantEverything.dll` | En el servidor y en cada cliente que quiera plantar las piezas nuevas |
| PlantEasily 2.3.1 | `Advize_PlantEasily.dll` | Solo en el cliente de quien lo quiera usar |

## PlantEasily

Permite plantar con el cultivador en cuadrícula, cosechar en área y replantar al cosechar.

### Atajos

Todos funcionan solo **con el cultivador en la mano**, salvo la cosecha en área. Se pueden cambiar en la sección `[Controls]` de `advize.PlantEasily.cfg`.

| Acción | Teclado | Mando | Ajuste |
| --- | --- | --- | --- |
| Más columnas en la cuadrícula | `Ctrl derecho` + `→` | `LB` + cruceta derecha | `KeyboardModifierKey`, `IncreaseXKey` |
| Menos columnas | `Ctrl derecho` + `←` | `LB` + cruceta izquierda | `DecreaseXKey` |
| Más filas | `Ctrl derecho` + `↑` | `LB` + cruceta arriba | `IncreaseYKey` |
| Menos filas | `Ctrl derecho` + `↓` | `LB` + cruceta abajo | `DecreaseYKey` |
| Activar o desactivar el mod | `F8` | | `EnableModKey` |
| Activar o desactivar el ajuste a la cuadrícula | `F10` | | `EnableSnappingKey` |
| Activar o desactivar replantar al cosechar | `F6` | | `ToggleAutoReplantKey` |
| Cosechar todo lo que hay alrededor | `Mayús izquierda` + `E` | tecla alternativa + usar | `KeyboardHarvestModifierKey` |

`LB` es el botón `JoystickButton4`, que se cambia con `GamepadModifierKey`. La tecla `E` es la tecla de usar del juego.

### Cómo funciona la cuadrícula

- La cuadrícula empieza en 2 filas por 2 columnas. Los ajustes `Rows` y `Columns` de la sección `[General]` guardan el tamaño.
- El juego muestra las siluetas de todo lo que se va a plantar antes de colocarlo.
- Cada planta gasta sus materiales, aguante y durabilidad del cultivador, igual que plantarla a mano.
- `MaxConcurrentPlacements` limita cuántas piezas se colocan de una vez. Por defecto son 500.
- El radio de la cosecha en área es `HarvestRadius`. Por defecto son 3 metros.

## PlantEverything

Añade al cultivador bayas, setas, flores, árboles y otros recursos que el juego no deja plantar. No tiene atajos de teclado. Las piezas nuevas aparecen en el menú del cultivador.

La configuración está en `advize.PlantEverything.cfg`. El servidor impone su configuración a los clientes que tienen el mod.

## Qué cambia este fork

### Servidores con jugadores sin mods

- **PlantEverything ya no deja plantar por defecto lo que se rompe con jugadores sin el mod.** Los brotes ancestral, de Yggdrasil, de abedul otoñal y de fresno, las ramas y el sílex quedan desactivados en `DisabledResourceNames`. Esas piezas desaparecían o no crecían cuando la zona la cargaba un jugador sin el mod.
- **Un jugador sin el mod puede recoger** lo que otro ha plantado. No puede plantar las piezas nuevas.

Para volver a permitir una de esas piezas, quítala de `DisabledResourceNames` en la configuración del servidor.

### Arreglos

- PlantEverything ya no depende de la posición exacta de una variable interna del juego al hacer crecer los árboles. Una actualización del juego lo rompía con más facilidad.
- PlantEasily olvida a los 5 segundos la intención de replantar un cultivo. Antes podía replantar uno distinto mucho más tarde.
- PlantEasily ya no deja la durabilidad del cultivador en negativo.

## Compilar en Linux

Hace falta el SDK de .NET y una instalación de Valheim con BepInEx.

```bash
VALHEIM_INSTALL=/ruta/a/Valheim build-linux/build.sh
```

Los DLL quedan en `build-linux/out/<Mod>/<Mod>.dll`.

## Licencia

GPL-3.0, como el original. Todo el mérito de los mods es de [Advize](https://github.com/AdvizeGH).
