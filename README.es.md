# NBFC-UpLevel

> Fork de [nbfc-revive](https://github.com/UraniumDonut/nbfc-revive) (a su vez continuación de [NoteBook FanControl](https://github.com/hirschmann/nbfc)) con correcciones, una interfaz renovada, configs nuevas y releases automáticas.

[English](README.md) · **Español**

NBFC es un servicio multiplataforma para controlar los ventiladores de portátiles. Incluye un sistema de configuración potente que se adapta a muchos modelos.

## Qué cambia respecto al original

| Área | Cambio |
|---|---|
| Fiabilidad | Los ajustes se guardan de forma atómica. Antes, un cierre forzado o un corte de luz al guardar dejaba `NbfcServiceSettings.xml` vacío y el servicio arrancaba sin config y sin control de ventiladores. |
| Fiabilidad | Un fallo en el autostart ya no impide que arranque todo el servicio. |
| Cliente | Corregido un crash cuando el servicio no responde y otro en .NET 4.8 por un binding TwoWay a una propiedad de solo lectura. |
| UI | Ventana principal rediseñada: tarjetas, control segmentado Disabled / Read-only / Enabled, temperatura grande y layout redimensionable. |
| Configs | Config nueva: **Lenovo ThinkPad T490** (`20N20041US`), probada en modo solo lectura y Enabled en hardware real. |
| Releases | Un workflow de GitHub Actions compila y publica un zip portable para Windows al empujar un tag `v*`. |

La lista completa está en los [pull requests](https://github.com/iamjuaness/NBFC-UpLevel/pulls?q=is%3Apr+is%3Amerged).

## Descarga

Las releases están en [Releases](https://github.com/iamjuaness/NBFC-UpLevel/releases) como `NBFC-UpLevel-<versión>-win.zip`. Todavía no hay instalador MSI.

### Actualizar una instalación existente de NBFC (Windows)

1. Instala NBFC desde las [releases del upstream](https://github.com/UraniumDonut/nbfc-revive/releases) si no lo tienes.
2. Detén el servicio desde una terminal de administrador: `net stop NbfcService`.
3. Cierra el cliente NoteBook FanControl (puede estar en la bandeja del sistema).
4. Extrae el zip sobre `C:\Program Files (x86)\NoteBook FanControl\`, reemplazando los archivos.
5. Arranca el servicio: `net start NbfcService`.

> **Antes de activar el control con una config que no hayas probado, empieza en modo Read-only** y comprueba que la temperatura y la velocidad se ven coherentes. Una config incorrecta puede escribir valores inválidos en el controlador embebido.

## Compilar

Requisitos: Visual Studio 2022 (MSBuild) y el developer pack de .NET Framework 4.8. Los proyectos del instalador WiX no forman parte de la solución filtrada.

```powershell
msbuild NoteBookFanControl.NoWix.slnf -t:restore -p:RestorePackagesConfig=true -p:Configuration=ReleaseWindows
msbuild NoteBookFanControl.NoWix.slnf -p:Configuration=ReleaseWindows -p:TargetFrameworkVersion=v4.8
.github/scripts/package.ps1 -Version 0.0.0-local
```

Los proyectos siguen declarando .NET Framework 4.5; el override de `TargetFrameworkVersion` es lo que usa CI porque el targeting pack 4.5 ya no está disponible.

## Hardware compatible

Las configs están en [`Configs/`](Configs). Para validar una config, ejecuta `ConfigsTests` en `Tests/`. Para CPUs Intel de 10ª gen / AMD serie 5000 en adelante, mira la [solución alternativa](https://github.com/UraniumDonut/nbfc-revive/issues/27) del upstream; este fork aún no cambia la lectura de temperatura de CPU.

## Para empezar

La [Wiki de NBFC](https://github.com/hirschmann/nbfc/wiki) es el mejor punto de partida (en inglés).

## Contribuir

Issues y pull requests son bienvenidos. Lee antes [CONTRIBUTING.md](CONTRIBUTING.md).

## Créditos y licencia

- Proyecto original: [hirschmann/nbfc](https://github.com/hirschmann/nbfc). Mantenido un tiempo como [nbfc-revive](https://github.com/UraniumDonut/nbfc-revive) por [@UraniumDonut](https://github.com/UraniumDonut).
- Gracias a todos los que aportaron código o configs en el upstream.
- Este fork lo mantiene [@iamjuaness](https://github.com/iamjuaness).
- Licencia [GNU GPL v3](LICENSE.md), igual que el upstream.
