# KMep Hotloader — Revit 2024

One Revit manifest loads the KMep host from `D:\SDK_HD\kmep` by default. The installer uses a hash-suffixed host DLL so it can stage a host update while Revit is open. Each discipline has its own DLL under that install root:

| Discipline | DLL | IExternalCommand class |
| --- | --- | --- |
| Cấp thoát nước | `Water/KMep.Water.dll` | `KMep.Supply.ConnectCommand` |
| Điện (future module) | `Electrical/KMep.Electrical.dll` | `KMep.Electrical.Command` |
| HVAC (future module) | `HVAC/KMep.HVAC.dll` | `KMep.HVAC.Command` |

The Electrical and HVAC buttons appear only after their DLLs exist. No implementation of those disciplines is included yet.
The Water DLL also contains the General health check and Validation connector audit commands. These appear in separate ribbon panels and are dispatched through the same hotloader.
The Validation panel also has **Quét đầu nối**, which exports a UTF-8 CSV of device connector status, system, diameter, position and direction in host coordinates. Loaded Revit Links are scanned read-only; unloaded links are reported as such. This is an inventory, not a determination of which connectors are required by the approved design.
**Kiểm tra catalogue** exports the fitting/type inventory and the Pipe Type Routing Preferences in two CSV files. It reports an absent drain wye catalogue entry but does not treat an unloaded family as proof that its size is unsupported.

Initial setup (PowerShell, Revit 2024 and .NET Framework 4.8 required):

```powershell
dotnet msbuild .\KMep.sln /p:Configuration=Release
.\KMepHotloader\Install-Revit2024.ps1
```

Restart Revit once after installation or a host update. The installer backs up the old manifest as `KMep.PlumbingPro.addin.before-hotloader.bak`. It does not modify other add-in manifests.

To rebuild Water during an open Revit session:

```powershell
.\KMepHotloader\Build-Water.ps1
```

Click the Water button again to run the new version. The host checks the module hash at each command invocation and loads a shadow copy so the installed DLL remains replaceable. Previous versions remain in the Revit process until restart; do not update a module while its command is executing. A new discipline requires its DLL to implement the command class above and a Revit restart to reveal its button. The host does not hot-reload its own ribbon configuration.

The independent drain-slope example from the AutoPlumbing plan can be compiled and run with .NET Framework `csc.exe` using `KLPlumbingCore/DrainSlope.cs` and `KLPlumbingCore/DrainSlopeTests.cs`. It does not create Revit elements or set a project-wide default slope.
