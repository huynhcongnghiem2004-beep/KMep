using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;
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

    [Transaction(TransactionMode.Manual)]
    public sealed class ConnectorSurveyCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        {
            var ui = data.Application.ActiveUIDocument;
            if (ui == null || ui.Document.IsFamilyDocument)
            {
                message = "Mở dự án MEP trước khi quét đầu nối.";
                return Result.Cancelled;
            }

            try
            {
                var lines = new List<string> { "Document,Link,ElementId,UniqueId,Family,Type,Category,ConnectorId,Domain,System,Status,DiameterMm,Xmm,Ymm,Zmm,DirectionX,DirectionY,DirectionZ" };
                Scan(ui.Document, Transform.Identity, "", lines);
                foreach (var link in new FilteredElementCollector(ui.Document).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>())
                {
                    var linked = link.GetLinkDocument();
                    if (linked == null)
                    {
                        lines.Add(Csv(ui.Document.Title, link.Name, link.Id.Value.ToString(), "", "", "", "Revit Link", "", "", "", "Unloaded link", "", "", "", "", "", "", ""));
                        continue;
                    }
                    Scan(linked, link.GetTotalTransform(), link.Name, lines);
                }

                string folder = Path.Combine(KMep.Supply.Router.Root, "results");
                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, "Connectors_" + DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + ".csv");
                File.WriteAllLines(path, lines, System.Text.Encoding.UTF8);
                TaskDialog.Show("KMep - Quét đầu nối", "Đã quét " + (lines.Count - 1) + " dòng.\n" + path);
                return Result.Succeeded;
            }
            catch (Exception error)
            {
                message = error.Message;
                return Result.Failed;
            }
        }

        private static void Scan(Document document, Transform transform, string linkName, List<string> lines)
        {
            var instances = new FilteredElementCollector(document).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>();
            foreach (var instance in instances)
            {
                var connectors = instance.MEPModel == null || instance.MEPModel.ConnectorManager == null
                    ? new List<Connector>()
                    : instance.MEPModel.ConnectorManager.Connectors.Cast<Connector>()
                        .Where(connector => connector.ConnectorType == ConnectorType.End &&
                                            connector.Domain == Domain.DomainPiping).ToList();
                if (connectors.Count == 0 && instance.Category != null &&
                    (instance.Category.Id.Value == (long)BuiltInCategory.OST_PlumbingFixtures ||
                     instance.Category.Id.Value == (long)BuiltInCategory.OST_MechanicalEquipment))
                {
                    lines.Add(Csv(document.Title, linkName, instance.Id.Value.ToString(), instance.UniqueId,
                        instance.Symbol.Family.Name, instance.Symbol.Name, instance.Category.Name,
                        "", "", "", "Missing connector", "", "", "", "", "", "", ""));
                }
                foreach (var connector in connectors)
                {
                    XYZ point = transform.OfPoint(connector.Origin);
                    XYZ direction = transform.OfVector(connector.CoordinateSystem.BasisZ);
                    lines.Add(Csv(document.Title, linkName, instance.Id.Value.ToString(), instance.UniqueId,
                        instance.Symbol.Family.Name, instance.Symbol.Name, instance.Category == null ? "" : instance.Category.Name,
                        connector.Id.ToString(), connector.Domain.ToString(), connector.Domain == Domain.DomainPiping ? connector.PipeSystemType.ToString() : "",
                        connector.IsConnected ? "Connected" : "Open", connector.Shape == ConnectorProfileType.Round ? Mm(connector.Radius * 2) : "",
                        Mm(point.X), Mm(point.Y), Mm(point.Z),
                        Number(direction.X), Number(direction.Y), Number(direction.Z)));
                }
            }
        }

        private static string Mm(double value) { return Number(UnitUtils.ConvertFromInternalUnits(value, UnitTypeId.Millimeters)); }
        private static string Number(double value) { return value.ToString("0.###", CultureInfo.InvariantCulture); }
        internal static string Csv(params string[] fields)
        {
            return string.Join(",", fields.Select(field => "\"" + (field ?? "").Replace("\"", "\"\"") + "\""));
        }
    }

    [Transaction(TransactionMode.Manual)]
    public sealed class CatalogueSurveyCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        {
            var ui = data.Application.ActiveUIDocument;
            if (ui == null || ui.Document.IsFamilyDocument)
            {
                message = "Mở dự án MEP trước khi kiểm tra catalogue.";
                return Result.Cancelled;
            }

            try
            {
                string library = KMep.Supply.Router.LibraryRoot;
                string catalogue = Path.Combine(library, "catalogue", "fittings.csv");
                if (!File.Exists(catalogue)) throw new FileNotFoundException("Thiếu catalogue phụ kiện", catalogue);
                var document = ui.Document;
                var symbols = new FilteredElementCollector(document).OfClass(typeof(FamilySymbol))
                    .Cast<FamilySymbol>().ToList();
                var fittings = new List<string> {
                    "Material,Kind,MainDNmm,BranchDNmm,Angle,ExpectedFamily,ExpectedType,FamilyFileExists,LoadedTypeExists"
                };
                var rows = File.ReadAllLines(catalogue).Skip(1).Where(line => !string.IsNullOrWhiteSpace(line))
                    .Select(line => line.Split(',')).ToList();
                foreach (var row in rows)
                {
                    string family = "BMP_" + row[0] + "_" + row[1];
                    string type = row[2] + (row[2] == row[3] ? "" : "x" + row[3]) + " mm";
                    string familyFile = Path.Combine(library, "output", "FamiliesParametric", family + ".rfa");
                    fittings.Add(ConnectorSurveyCommand.Csv(row[0], row[1], row[2], row[3], row[12],
                        family, type, File.Exists(familyFile).ToString(),
                        symbols.Any(symbol => symbol.Family.Name == family && symbol.Name == type).ToString()));
                }
                if (!rows.Any(row => row[1].IndexOf("Wye", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                     row[1].IndexOf("ConTho", StringComparison.OrdinalIgnoreCase) >= 0))
                    fittings.Add(ConnectorSurveyCommand.Csv("", "Drain Wye/ConTho not catalogued", "", "", "", "", "", "False", "False"));

                var routing = new List<string> { "PipeType,RuleGroup,RuleIndex,PartId,PartName" };
                foreach (var pipeType in new FilteredElementCollector(document).OfClass(typeof(PipeType)).Cast<PipeType>())
                {
                    var preferences = pipeType.RoutingPreferenceManager;
                    foreach (RoutingPreferenceRuleGroupType group in Enum.GetValues(typeof(RoutingPreferenceRuleGroupType)))
                    {
                        if (group == RoutingPreferenceRuleGroupType.Undefined) continue;
                        for (int index = 0; index < preferences.GetNumberOfRules(group); index++)
                        {
                            var part = document.GetElement(preferences.GetRule(group, index).MEPPartId);
                            routing.Add(ConnectorSurveyCommand.Csv(pipeType.Name, group.ToString(), index.ToString(),
                                part == null ? "" : part.Id.Value.ToString(), part == null ? "" : part.Name));
                        }
                    }
                }

                string folder = Path.Combine(KMep.Supply.Router.Root, "results");
                Directory.CreateDirectory(folder);
                string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
                string fittingPath = Path.Combine(folder, "Catalogue_" + stamp + ".csv");
                string routingPath = Path.Combine(folder, "RoutingPreferences_" + stamp + ".csv");
                File.WriteAllLines(fittingPath, fittings, System.Text.Encoding.UTF8);
                File.WriteAllLines(routingPath, routing, System.Text.Encoding.UTF8);
                TaskDialog.Show("KMep - Kiểm tra catalogue", "Đã xuất " + rows.Count + " tổ hợp phụ kiện và " +
                    (routing.Count - 1) + " quy tắc routing.\n" + fittingPath + "\n" + routingPath);
                return Result.Succeeded;
            }
            catch (Exception error)
            {
                message = error.Message;
                return Result.Failed;
            }
        }
    }
}
