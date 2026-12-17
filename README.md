# NBFC-UpLevel

> Fork of [nbfc-revive](https://github.com/UraniumDonut/nbfc-revive) (itself a continuation of [NoteBook FanControl](https://github.com/hirschmann/nbfc)) with bug fixes, a refreshed UI, new configs and automated releases.

**English** · [Español](README.es.md)

NBFC is a cross-platform fan control service for notebooks. It comes with a powerful configuration system that can be adapted to many different notebook models.

## What is different from upstream

| Area | Change |
|---|---|
| Reliability | Settings are saved atomically. Before, a crash or power loss while saving left `NbfcServiceSettings.xml` empty, and the service restarted with no config and fan control off. |
| Reliability | A failure during service autostart no longer prevents the whole service from starting. |
| Client | Fixed a crash when the service is unreachable, and a crash on .NET 4.8 caused by a two-way binding to a read-only property. |
| UI | Redesigned main window: cards, a segmented Disabled / Read-only / Enabled control, large temperature readout, resizable layout. |
| Configs | New config: **Lenovo ThinkPad T490** (`20N20041US`), tested in read-only and enabled mode on real hardware. |
| Releases | A GitHub Actions workflow builds and publishes a portable Windows zip when a `v*` tag is pushed. |

The full list is in the [pull requests](https://github.com/iamjuaness/NBFC-UpLevel/pulls?q=is%3Apr+is%3Amerged).

## Download

Releases are published at [Releases](https://github.com/iamjuaness/NBFC-UpLevel/releases) as `NBFC-UpLevel-<version>-win.zip`. There is no MSI installer yet.

### Upgrading an existing NBFC installation (Windows)

1. Install NBFC from the [upstream releases](https://github.com/UraniumDonut/nbfc-revive/releases) if you do not have it.
2. Stop the service from an administrator terminal: `net stop NbfcService`.
3. Close the NoteBook FanControl client (it may be in the system tray).
4. Extract the zip over `C:\Program Files (x86)\NoteBook FanControl\`, replacing existing files.
5. Start the service again: `net start NbfcService`.

> **Before enabling fan control on a config you did not test, start in Read-only mode** and check that the temperature and fan speed look right. A wrong config can write invalid values to the embedded controller.

## Building

Requirements: Visual Studio 2022 (MSBuild) and the .NET Framework 4.8 developer pack. The WiX installer projects are not part of the filtered solution.

```powershell
msbuild NoteBookFanControl.NoWix.slnf -t:restore -p:RestorePackagesConfig=true -p:Configuration=ReleaseWindows
msbuild NoteBookFanControl.NoWix.slnf -p:Configuration=ReleaseWindows -p:TargetFrameworkVersion=v4.8
.github/scripts/package.ps1 -Version 0.0.0-local
```

The projects still declare .NET Framework 4.5; the `TargetFrameworkVersion` override is what CI uses because the 4.5 targeting pack is no longer available.

## Supported hardware

Configs live in [`Configs/`](Configs). To check whether a config is valid, run the `ConfigsTests` in `Tests/`. For Intel 10th gen / AMD 5000 and newer CPUs see the [workaround](https://github.com/UraniumDonut/nbfc-revive/issues/27) discussed upstream; this fork does not change CPU temperature sensing yet.

## Getting started

The [NBFC Wiki](https://github.com/hirschmann/nbfc/wiki) is the first place to go for questions:

- [First steps](https://github.com/hirschmann/nbfc/wiki/First-steps)
- [FAQ](https://github.com/hirschmann/nbfc/wiki/FAQ)
- [How to create a NBFC config](https://github.com/hirschmann/nbfc/wiki/How-to-create-a-NBFC-config)

## Contributing

Issues and pull requests are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) first.

## Credits and license

- Original project: [hirschmann/nbfc](https://github.com/hirschmann/nbfc). Maintained for a time as [nbfc-revive](https://github.com/UraniumDonut/nbfc-revive) by [@UraniumDonut](https://github.com/UraniumDonut).
- Thanks to everyone who contributed code or configs upstream.
- This fork is maintained by [@iamjuaness](https://github.com/iamjuaness).
- Licensed under the [GNU GPL v3](LICENSE.md), same as upstream.
