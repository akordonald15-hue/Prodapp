using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ProductionCalc.Core.Models;

namespace ProductionCalc.Core.Services
{
 public class ReportService
 {
 private readonly string _storagePath;

 public ReportService()
 {
 var folder = Path.Combine(
 Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
 "ProductionCalc");
 Directory.CreateDirectory(folder);
 _storagePath = Path.Combine(folder, "reports.json");
 }

 public List<Report> GetAllReports()
 {
 if (!File.Exists(_storagePath))
 return new List<Report>();

 var json = File.ReadAllText(_storagePath);
 if (string.IsNullOrWhiteSpace(json))
 return new List<Report>();

 return JsonSerializer.Deserialize<List<Report>>(json) ?? new List<Report>();
 }

 public void SaveReport(Report report)
 {
 var reports = GetAllReports();

 if (report == null) throw new ArgumentNullException(nameof(report));

 // If Id is zero or not found, assign a new Id and add. Otherwise update existing.
 var existing = reports.FirstOrDefault(r => r.Id == report.Id && r.Id !=0);
 if (existing != null)
 {
 // update fields
 existing.ReportTitle = report.ReportTitle;
 existing.OperatorPath = report.OperatorPath;
 existing.SupervisorPath = report.SupervisorPath;
 existing.OperatorName = report.OperatorName;
 existing.SupervisorComment = report.SupervisorComment;
 existing.ChokeSize = report.ChokeSize;
 existing.GasQ = report.GasQ;
 existing.LiqBOPD = report.LiqBOPD;
 existing.Remarks = report.Remarks;
 existing.Status = report.Status;
 existing.DateSubmitted = report.DateSubmitted;
 }
 else
 {
 int nextId = reports.Any() ? reports.Max(r => r.Id) +1 :1;
 report.Id = nextId;
 reports.Add(report);
 }

 var json = JsonSerializer.Serialize(reports, new JsonSerializerOptions { WriteIndented = true });
 File.WriteAllText(_storagePath, json);
 }

 public void ExportAllReportsToExcel()
 {
 var reports = GetAllReports();
 if (reports == null || reports.Count ==0)
 throw new Exception("No reports available to export.");

 string filePath = Path.Combine(
 Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
 $"AllReports_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
 );

 using (var package = new ExcelPackage())
 {
 var ws = package.Workbook.Worksheets.Add("Reports");

 // Header
 ws.Cells[1,1].Value = "ID";
 ws.Cells[1,2].Value = "Report Title";
 ws.Cells[1,3].Value = "Date Submitted";
 ws.Cells[1,4].Value = "Operator";
 ws.Cells[1,5].Value = "Summary";

 int row =2;
 foreach (var r in reports)
 {
 ws.Cells[row,1].Value = r.Id;
 ws.Cells[row,2].Value = r.ReportTitle;
 ws.Cells[row,3].Value = r.DateSubmitted.ToString("yyyy-MM-dd");
 ws.Cells[row,4].Value = r.OperatorName;
 ws.Cells[row,5].Value = r.Summary;
 row++;
 }

 ws.Cells.AutoFitColumns();
 package.SaveAs(new FileInfo(filePath));
 }
 }
 }
}
