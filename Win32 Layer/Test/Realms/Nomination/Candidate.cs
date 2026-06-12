using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.ServiceLayer.Exporters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.Win32Layer.Test.Realms.Nomination
{
	partial class Candidate : BaseTestSuite
	{
		partial void AddOptions()
		{
			_options.Add(ConsoleKey.F, "Export Candidates");
			_options.Add(ConsoleKey.G, "Export Candidates 4 Invitations");
			_options.Add(ConsoleKey.H, "Export Candidates 4 Mail Merge");
			_options.Add(ConsoleKey.I, "Export Candidates Check In");
			_options.Add(ConsoleKey.J, "Export Candidates Cost Sheet");
			_options.Add(ConsoleKey.K, "Export Candidates Decision");
			_options.Add(ConsoleKey.L, "Export Candidates List");
			_options.Add(ConsoleKey.M, "Export Candidates Meals");
			_options.Add(ConsoleKey.N, "Export Candidates Report");
			_options.Add(ConsoleKey.O, "Export Candidates Teams");
			_options.Add(ConsoleKey.P, "Export Candidates ShortList");
			_options.Add(ConsoleKey.Q, "Export Candidates Sheet");
			_options.Add(ConsoleKey.R, "Delete Members Based On Candidates");
			_options.Add(ConsoleKey.S, "Export Applicants Sheet");
			_options.Add(ConsoleKey.T, "Export Selection Student Sheets");
			_options.Add(ConsoleKey.U, "Export Test PDF");
		}

		partial void AddRunOptions()
		{
			switch (_key)
			{
				case ConsoleKey.F: ExportCandidates(); break;
				case ConsoleKey.G: ExportCandidates4Invitations0(); break;
				case ConsoleKey.H: ExportCandidates4MailMerge(); break;
				case ConsoleKey.I: ExportCandidatesCheckIn(); break;
				case ConsoleKey.J: ExportCandidatesCostSheet(); break;
				case ConsoleKey.K: ExportCandidatesDecision(); break;
				case ConsoleKey.L: ExportCandidatesList(); break;
				case ConsoleKey.M: ExportCandidatesMeals(); break;
				case ConsoleKey.N: ExportCandidatesReport(); break;
				case ConsoleKey.O: ExportCandidatesTeams(); break;
				case ConsoleKey.P: ExportCandidatesShortList(); break;
				case ConsoleKey.Q: ExportCandidatesSheet(); break;
				case ConsoleKey.R: DeleteMembersBasedOnCandidates(); break;
				case ConsoleKey.S: ExportApplicantsSheet(); break;
				case ConsoleKey.T: ExportSelectionStudentSheets(); break;
				case ConsoleKey.U: ExportTestPdf(); break;
			}
		}

		void ExportCandidates()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidates();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidates4Invitations0()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidates4Invitations();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidates4MailMerge()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidates4MailMerge();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidatesCheckIn()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesCheckIn();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidatesCostSheet()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesCostSheet();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidatesDecision()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesDecision();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidatesList()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesList();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidatesMeals()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesMeals();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidatesReport()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesReport();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidatesTeams()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesTeams();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void ExportCandidatesShortList()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesShortList();
			exporter.CreateDocument();
		}

		void DeleteMembersBasedOnCandidates()
		{

		}

		void ExportCandidatesSheet()
		{
			int index = 0;
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			var list = mgr.GetCandidateList().Where(c => c.Year == 2024).ToList();
			foreach (var candidate in list)
			{
				if (candidate.ApplicationSoid.IsNullOrEmpty())
					continue;
				var exporter = new ServiceLayer.Exporters.PdfSelectionStudentSheet(candidate.ApplicationSoid);
				exporter.CreateDocument(candidate.FullName);
				exporter.TestDocument();
				if (index == 0)
					Console.WriteLine($"Path: {exporter.FolderFullName}");
				Console.WriteLine($"{index++, 3}. Printed Sheet for {candidate.FullName}");
			}
		}

		void ExportApplicantsSheet()
		{
			int index = 0;
			var mgr = new ServiceLayer.Nomination.ApplicationManager();
			var list = mgr.GetApplicationList().Where(c => c.Year == 2024 && c.Rank > 0).ToList();
			foreach (var application in list.OrderBy(r => r.Rank))
			{
				if (application.NominationSoid.IsNullOrEmpty())
					continue;
				var exporter = new ServiceLayer.Exporters.PdfSelectionStudentSheet(application.Soid);
				exporter.CreateDocument(application.NameFull);
				exporter.TestDocument();
				if (index == 0)
					Console.WriteLine($"Path: {exporter.FolderFullName}");
				Console.WriteLine($"{index++, 3}. Printed Sheet for {application.NameFull}");
			}
		}

		void ExportSelectionStudentSheets()
		{
			var exporter = new ServiceLayer.Exporters.PdfSelectionStudentSheets();
			exporter.TestDocument();
		}

		void ExportTestPdf()
		{
			try
			{
				Console.WriteLine("Starting PDF export test...");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var exporter = mgr.ExportInterviewSheets();
				Console.WriteLine("Created exporter, calling TestDocument...");
				Console.WriteLine($"PDF export completed successfully!");
				Console.WriteLine($"File: {exporter}");
			}
			catch (Exception ex)
			{
				Console.WriteLine("ERROR: " + ex.GetType().Name);
				Console.WriteLine("MESSAGE: " + ex.Message);
				Console.WriteLine("STACK TRACE:");
				Console.WriteLine(ex.StackTrace);
				if (ex.InnerException != null)
				{
					Console.WriteLine("INNER EXCEPTION: " + ex.InnerException.Message);
					Console.WriteLine(ex.InnerException.StackTrace);
				}
			}
		}
	}
}
