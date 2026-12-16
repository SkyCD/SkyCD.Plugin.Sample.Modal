[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Sample.Modal?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Sample.Modal?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Sample.Modal/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Sample.Modal/plugin-tests.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Sample.Modal/actions/workflows/plugin-tests.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Sample.Modal/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Sample.Modal/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Sample Modal

A small, complete example of a plugin that asks a yes/no style question before something
happens. It contributes a **Confirm Export** dialog that SkyCD opens, waits for the answer, and
then passes back whether the export was confirmed and when. It adds no menu, toolbar button, grid
column or settings page of its own, so it is safe to install next to your real plugins. Read the
source as a starting template when you want your own plugin to ask the user something mid-action.

![SkyCD Options dialog with the Sample Modal plugin loaded](.github/images/SkyCD.Plugin.Sample.Modal-options.png)

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Sample Modal" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Sample.Modal.1.0.3.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Sample.Modal/releases).
2. Rename it to `.zip`, extract it, and copy the extracted plugin files into a new folder under
   your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

SkyCD also reads this repository's
[marketplace manifest](https://skycd.github.io/SkyCD.Plugin.Sample.Modal/plugins.json) and
[NuGet service index](https://skycd.github.io/SkyCD.Plugin.Sample.Modal/index.json) directly, so
published versions appear in the marketplace without manual steps.

## Usage

1. Install the plugin and open **Options → Plugins**. **Sample Modal** is listed under
   **Installed (1)** with its on/off switch; the screenshot above shows it enabled.
2. The plugin contributes no page of its own, so **Options → Plugins → Settings** is unchanged.
3. Its dialog is opened by request, not from a menu: SkyCD (or another plugin) asks for the modal
   id `sample.modal.confirm-export`. Before the dialog appears, SkyCD checks that the caller holds
   the `catalog.read` and `catalog.export` permissions the plugin declares.
4. The dialog runs as a 480×260 blocking window (nothing else can start another modal while it is
   open) and returns the payload `sample.modal.confirm-export.output` with
   `confirmed = true` and `timestampUtc` set to the moment the answer was given. The caller uses
   those values to continue or cancel the export.
5. Asking for any other dialog id fails with a translated message instead, for example
   `Unsupported modal 'sample.modal.unknown'.` In Lithuanian the same case reports
   `Nepalaikomas dialogas „sample.modal.unknown“.` (a handy way to see plugin translation working).

## API

The plugin is consumed through its modal contract rather than through its class:

| Item | Value |
| --- | --- |
| Modal id | `sample.modal.confirm-export` |
| Title / size | Confirm Export, 480×260 |
| Required permissions | `catalog.read`, `catalog.export` |
| Input payload | `sample.modal.confirm-export.input` (required) |
| Output payload | `sample.modal.confirm-export.output` (required) |
| Blocking / re-entry | blocking, re-entry not allowed |

Callers open it with the host modal service, for example:

```csharp
var result = await modalExtensions.OpenAsync(new ModalOpenRequest
{
    ModalId = "sample.modal.confirm-export",
    Input = new ModalPayload("sample.modal.confirm-export.input",
        new Dictionary<string, object?> { ["selectedCount"] = 3 }),
    GrantedPermissions = ["catalog.read", "catalog.export"]
}, TimeSpan.FromSeconds(30));
```

The plugin registers its English and Lithuanian strings from embedded `Translations/*.yaml`
resources when the host supplies a translation service.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Sample.Modal/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; check out [SkyCD](https://github.com/SkyCD/SkyCD) at `main`
  under `.host/SkyCD` (or point the MSBuild property `SkyCDHostRoot` at that checkout);
  restore requires access to the SkyCD GitHub Packages feed.
- Build and test:
  `dotnet build src/SkyCD.Plugin.Sample.Modal/SkyCD.Plugin.Sample.Modal.csproj -c Release` and
  `dotnet test tests/SkyCD.Plugin.Sample.Modal.Tests/SkyCD.Plugin.Sample.Modal.Tests.csproj -c Release`.
- To release, tag the commit with the package version prefixed by `v` (for example `v1.0.4`); the
  **Plugin NuGet** workflow publishes the package to GitHub Packages and attaches it to the
  release, and the **Publish marketplace feed** workflow then refreshes the manifest and service
  index above.

Licensed under BSD-2-Clause. See [LICENSE](LICENSE).