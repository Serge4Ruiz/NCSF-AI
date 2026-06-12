using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace NCSF.Portal.Win32Layer.Test.Realms.Nomination
{
	partial class Application : BaseTestSuite
	{
		partial void AddOptions()
		{
			_options.Add(ConsoleKey.F, "Export Applicants");
			_options.Add(ConsoleKey.G, "Export Applications");
			_options.Add(ConsoleKey.H, "Export Applications Report");
			_options.Add(ConsoleKey.I, "Create Data");
			_options.Add(ConsoleKey.J, "Rank Applicants");
			_options.Add(ConsoleKey.K, "Generate Selection PDF");
		}

		partial void AddRunOptions()
		{
			switch (_key)
			{
				case ConsoleKey.F: ExportApplicants(); break;
				case ConsoleKey.G: ExportApplications(); break;
				case ConsoleKey.H: ExportApplicationsReport(); break;
				case ConsoleKey.I: CreateData(); break;
				case ConsoleKey.J: RankApplicants(); break;
				case ConsoleKey.K: CreateSelectionPDF(); break;
			}
		}

		void ExportApplicants()
		{
			var exporter = new ServiceLayer.Exporters.ExcelApplicants();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportApplications()
		{
			var exporter = new ServiceLayer.Exporters.ExcelApplications();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportApplicationsReport()
		{
			var exporter = new ServiceLayer.Exporters.ExcelApplicationsReport();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void CreateData()
		{
			var mgr = new DataAccessLayer.Nomination.ApplicationManager();
			var application = new CommonLayer.Data.Model.Nomination.Application();
			application.AddrCity = "Montgomery";
			application.NameFirst = "Madeleyne";
			application.NameLast = "Toro";
			application.Year = 2023;
			mgr.SaveApplication(application, null, null);
		}
		
		void RankApplicants()
		{
			var mgr = new ServiceLayer.Nomination.ApplicationManager();
			mgr.RankApplications();
		}

		void CreateSelectionPDF()
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			var application = mgrApplications.GetApplicationList().FirstOrDefault(a => a.CompletedDate != null);
			var exporter = new ServiceLayer.Exporters.PdfSelectionStudentSheet(application.Soid);
			exporter.TestDocument();
			var p = new Process();
			p.StartInfo = new ProcessStartInfo(exporter.FileFullName)
			{
				UseShellExecute = true
			};
			p.Start();
		}
	}
}
