# KMep Hotloader — Revit 2024

One Revit manifest loads the KMep host from `D:\SDK_HD\kmep` by default. The installer uses a hash-suffixed host DLL so it can stage a host update while Revit is open. Each discipline has its own DLL under that install root:

| Discipline | DLL | IExternalCommand class |
| --- | --- | --- |
| Cấp thoát nước | `Water/KMep.Water.dll` | `KMep.Supply.ConnectCommand` |
| Điện (future module) | `Electrical/KMep.Electrical.dll` | `KMep.Electrical.Command` |
| HVAC (future module) | `HVAC/KMep.HVAC.dll` | `KMep.HVAC.Command` |

The Electrical and HVAC buttons appear only after their DLLs exist. No implementation of those disciplines is included yet.
The Water DLL also contains the General health check and Validation connector audit commands. These appear in separate ribbon panels and are dispatched through the same hotloader.

Initial setup (PowerShell, Revit 2024 and .NET Framework 4.8 required):

```powershell
dotnet msbuild .\KMepHotloader\KMep.Hotloader.csproj /p:Configuration=Release
.\KMepSupplyRouter2024\build.ps1 -OutputName KMep.Water.dll
.\KMepHotloader\Install-Revit2024.ps1
```

Restart Revit once after installation or a host update. The installer backs up the old manifest as `KMep.PlumbingPro.addin.before-hotloader.bak`. It does not modify other add-in manifests.

To rebuild Water during an open Revit session:

```powershell
.\KMepHotloader\Build-Water.ps1
```

Click the Water button again to run the new version. The host checks the module hash at each command invocation and loads a shadow copy so the installed DLL remains replaceable. Previous versions remain in the Revit process until restart; do not update a module while its command is executing. A new discipline requires its DLL to implement the command class above and a Revit restart to reveal its button. The host does not hot-reload its own ribbon configuration.
