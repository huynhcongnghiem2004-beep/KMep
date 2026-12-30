using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Plumbing;
using Autodesk.Revit.UI;

namespace KMep.Core
{
    [Transaction(TransactionMode.Manual)]
    public sealed class HealthCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        {
            try
            {
                string root = KMep.Supply.Router.Root;
                string library = KMep.Supply.Router.LibraryRoot;
                var checks = new Dictionary<string, bool>();
                checks.Add("Revit2024", data.Application.Application.VersionNumber == "2024");
                checks.Add("SupplyAssembly", File.Exists(typeof(KMep.Supply.App).Assembly.Location));
                checks.Add("LibraryDll", File.Exists(Path.Combine(library, "BinhMinh.Parametric2024.dll")));
                checks.Add("PipesCatalogue", File.Exists(Path.Combine(library, "catalogue", "pipes.csv")));
                checks.Add("FittingsCatalogue", File.Exists(Path.Combine(library, "catalogue", "fittings.csv")));
                checks.Add("FamilyOutput", Directory.Exists(Path.Combine(library, "output", "FamiliesParametric")));
                var serializer = new JavaScriptSerializer();
                Directory.CreateDirectory(Path.Combine(root, "results"));
                string reportPath = Path.Combine(root, "results", "Health_" + DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + ".json");
                File.WriteAllText(reportPath, serializer.Serialize(checks));

                string summary = string.Join("\n", checks.Select(x => (x.Value ? "PASS" : "FAIL") + "  " + x.Key));
                TaskDialog.Show("KMep - Kiểm tra hệ thống", summary + "\n\nBáo cáo:\n" + reportPath);
                return checks.Values.All(x => x) ? Result.Succeeded : Result.Cancelled;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                TaskDialog.Show("KMep - Kiểm tra hệ thống", ex.Message);
                return Result.Cancelled;
            }
        }
    }

    [Transaction(TransactionMode.Manual)]
    public sealed class ModelAuditCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        {
            UIDocument ui = data.Application.ActiveUIDocument;
            if (ui == null)
            {
                message = "Cần mở dự án Revit.";
                return Result.Cancelled;
            }

            Document doc = ui.Document;
            var issues = new List<ModelAuditIssue>();
            foreach (Pipe pipe in new FilteredElementCollector(doc).OfClass(typeof(Pipe)).Cast<Pipe>())
            {
                foreach (Connector connector in KMep.Supply.Router.Ports(pipe))
                {
                    if (KMep.Supply.Router.IsSupply(connector) && !connector.IsConnected)
                        issues.Add(new ModelAuditIssue { ElementId = checked((int)pipe.Id.Value), Category = "Pipe", Issue = "Open supply connector", Details = connector.PipeSystemType.ToString() });
                }
            }
            foreach (FamilyInstance fixture in new FilteredElementCollector(doc).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>())
            {
                foreach (Connector connector in KMep.Supply.Router.Ports(fixture))
                {
                    if (KMep.Supply.Router.IsSupply(connector) && !connector.IsConnected)
                        issues.Add(new ModelAuditIssue { ElementId = checked((int)fixture.Id.Value), Category = "Fixture", Issue = "Open supply connector", Details = connector.PipeSystemType.ToString() });
                }
            }

            string root = KMep.Supply.Router.Root;
            Directory.CreateDirectory(Path.Combine(root, "results"));
            string name = "ModelAudit_" + DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
            string jsonPath = Path.Combine(root, "results", name + ".json");
            string csvPath = Path.Combine(root, "results", name + ".csv");
            File.WriteAllText(jsonPath, new JavaScriptSerializer().Serialize(issues));
            File.WriteAllLines(csvPath, new[] { "ElementId,Category,Issue,Details" }.Concat(issues.Select(x => x.ElementId + "," + x.Category + "," + x.Issue + "," + x.Details)));
            TaskDialog.Show("KMep - Audit mô hình", "Tìm thấy " + issues.Count + " connector cấp nước còn trống.\n\nJSON:\n" + jsonPath + "\nCSV:\n" + csvPath);
            return Result.Succeeded;
        }
    }

    public sealed class ModelAuditIssue
    {
        public int ElementId { get; set; }
        public string Category { get; set; }
        public string Issue { get; set; }
        public string Details { get; set; }
    }
}
