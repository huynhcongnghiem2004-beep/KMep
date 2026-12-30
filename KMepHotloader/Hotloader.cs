using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Media.Imaging;
using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;

namespace KMep.Hotloader
{
    public sealed class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            try { application.CreateRibbonTab("KMep"); }
            catch (Autodesk.Revit.Exceptions.ArgumentException) { }

            foreach (var module in Module.All)
            {
                var panel = application.GetRibbonPanels("KMep").FirstOrDefault(p => p.Name == module.Panel)
                    ?? application.CreateRibbonPanel("KMep", module.Panel);
                if (!File.Exists(module.SourcePath) || panel.GetItems().Any(i => i.Name == module.ButtonId)) continue;
                var button = new PushButtonData(module.ButtonId, module.Label,
                    typeof(App).Assembly.Location, module.ProxyClass);
                button.ToolTip = module.ToolTip;
                button.Image = LoadIcon(module.Icon, 16);
                button.LargeImage = LoadIcon(module.Icon, 32);
                panel.AddItem(button);
            }
            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application) { return Result.Succeeded; }

        private static BitmapImage LoadIcon(string name, int size)
        {
            string path = Path.Combine(Module.Root, "Icons", name + "-" + size + ".png");
            if (!File.Exists(path)) return null;
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(path, UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            return image;
        }
    }

    internal sealed class Module
    {
        internal readonly string Folder, FileName, CommandClass, ButtonId, Label, ProxyClass, ToolTip, Panel, Icon;
        internal static readonly Module[] All = {
            new Module("Water", "KMep.Water.dll", "KMep.Supply.ConnectCommand", "KMep.RouteColdWater", "Plumbing",
                "Cấp thoát nước\nỐng cấp 3D", typeof(WaterCommand).FullName, "Đấu nối ống cấp nóng/lạnh Bình Minh.", "Supply"),
            new Module("Water", "KMep.Water.dll", "KMep.Core.HealthCommand", "KMep.Health", "General",
                "Kiểm tra\nhệ thống", typeof(HealthCommand).FullName, "Kiểm tra môi trường và thư viện KMep.", "Health"),
            new Module("Water", "KMep.Water.dll", "KMep.Core.ModelAuditCommand", "KMep.ModelAudit", "Validation",
                "Audit\nmô hình", typeof(AuditCommand).FullName, "Kiểm tra connector cấp nước còn trống.", "Audit"),
            new Module("Electrical", "KMep.Electrical.dll", "KMep.Electrical.Command", "KMep.Electrical", "Electrical",
                "Điện", typeof(ElectricalCommand).FullName, "Công cụ điện KMep.", "Electrical"),
            new Module("HVAC", "KMep.HVAC.dll", "KMep.HVAC.Command", "KMep.HVAC", "HVAC",
                "HVAC", typeof(HvacCommand).FullName, "Công cụ HVAC KMep.", "HVAC"),
            new Module("Water", "KMep.Water.dll", "KMep.Core.ConnectorSurveyCommand", "KMep.ConnectorSurvey", "Validation",
                "Quét\nđầu nối", typeof(ConnectorSurveyProxy).FullName, "Xuất CSV các đầu nối thiết bị trong mô hình và Revit Link đã nạp.", "Audit"),
            new Module("Water", "KMep.Water.dll", "KMep.Core.CatalogueSurveyCommand", "KMep.CatalogueSurvey", "Validation",
                "Kiểm tra\ncatalogue", typeof(CatalogueSurveyProxy).FullName, "Đối chiếu phụ kiện và Routing Preferences với dự án; không sửa mô hình.", "Audit")
        };

        private Module(string folder, string fileName, string commandClass, string buttonId, string panel,
            string label, string proxyClass, string toolTip, string icon)
        {
            Folder = folder; FileName = fileName; CommandClass = commandClass; Panel = panel;
            ButtonId = buttonId; Label = label; ProxyClass = proxyClass; ToolTip = toolTip; Icon = icon;
        }

        internal static string Root { get { return Path.GetDirectoryName(typeof(App).Assembly.Location); } }
        internal string SourcePath { get { return Path.Combine(Root, Folder, FileName); } }
    }

    internal static class Loader
    {
        private static readonly object Sync = new object();
        private static readonly Dictionary<string, Assembly> Loaded = new Dictionary<string, Assembly>();

        static Loader()
        {
            AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
            {
                if (new AssemblyName(args.Name).Name != "BinhMinh.Parametric2024") return null;
                var path = Path.Combine(Module.Root, "BinhMinhLibrary", "BinhMinh_Parametric_Revit2024_mm",
                    "BinhMinh.Parametric2024.dll");
                return File.Exists(path) ? Assembly.LoadFrom(path) : null;
            };
        }

        internal static Result Execute(Module module, ExternalCommandData data, ref string message, ElementSet elements)
        {
            try
            {
                if (!File.Exists(module.SourcePath)) throw new FileNotFoundException("Chưa cài DLL hạng mục", module.SourcePath);
                if (module.Folder == "Water")
                {
                    string libraryDll = Path.Combine(Module.Root, "BinhMinhLibrary",
                        "BinhMinh_Parametric_Revit2024_mm", "BinhMinh.Parametric2024.dll");
                    if (!File.Exists(libraryDll)) throw new FileNotFoundException("Thiếu thư viện Bình Minh", libraryDll);
                }
                byte[] bytes = File.ReadAllBytes(module.SourcePath);
                string version;
                using (var sha = SHA256.Create()) version = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
                Assembly assembly;
                lock (Sync)
                {
                    string key = module.Folder + ":" + version;
                    if (!Loaded.TryGetValue(key, out assembly))
                    {
                        // Keep the module one directory below the root so its catalogue path stays valid.
                        var shadow = Path.Combine(Module.Root, module.Folder + ".Hotload");
                        Directory.CreateDirectory(shadow);
                        var copy = Path.Combine(shadow, version + ".dll");
                        if (!File.Exists(copy)) File.WriteAllBytes(copy, bytes);
                        // LoadFile keeps revisions with the same assembly identity distinct.
                        assembly = Assembly.LoadFile(copy);
                        Loaded.Add(key, assembly);
                    }
                }
                var type = assembly.GetType(module.CommandClass, true);
                var command = (IExternalCommand)Activator.CreateInstance(type);
                return command.Execute(data, ref message, elements);
            }
            catch (Exception error)
            {
                message = "KMep " + module.Folder + ": " + error.GetBaseException().Message;
                var missingFile = error as FileNotFoundException;
                if (missingFile != null) message += "\n" + missingFile.FileName;
                TaskDialog.Show("KMep Hotloader", message);
                return Result.Failed;
            }
        }
    }

    [Transaction(TransactionMode.Manual)]
    public sealed class WaterCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        { return Loader.Execute(Module.All[0], data, ref message, elements); }
    }
    [Transaction(TransactionMode.Manual)]
    public sealed class HealthCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        { return Loader.Execute(Module.All[1], data, ref message, elements); }
    }
    [Transaction(TransactionMode.Manual)]
    public sealed class AuditCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        { return Loader.Execute(Module.All[2], data, ref message, elements); }
    }
    [Transaction(TransactionMode.Manual)]
    public sealed class ElectricalCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        { return Loader.Execute(Module.All[3], data, ref message, elements); }
    }
    [Transaction(TransactionMode.Manual)]
    public sealed class HvacCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        { return Loader.Execute(Module.All[4], data, ref message, elements); }
    }
    [Transaction(TransactionMode.Manual)]
    public sealed class ConnectorSurveyProxy : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        { return Loader.Execute(Module.All[5], data, ref message, elements); }
    }
    [Transaction(TransactionMode.Manual)]
    public sealed class CatalogueSurveyProxy : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        { return Loader.Execute(Module.All[6], data, ref message, elements); }
    }
}
