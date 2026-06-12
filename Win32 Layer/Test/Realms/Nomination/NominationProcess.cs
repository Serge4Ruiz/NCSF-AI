using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.Win32Layer.Test.Realms.Nomination
{
	partial class NominationProcess : BaseTestSuite
	{
		partial void AddOptions()
		{
			_options.Add(ConsoleKey.F, "Export Nominees");
			_options.Add(ConsoleKey.G, "Set SAT to 0 for year");
			_options.Add(ConsoleKey.H, "Print Selection Package");
			_options.Add(ConsoleKey.I, "Print Interview Sheet PDF");
		}

		partial void AddRunOptions()
		{
			switch (_key)
			{
				case ConsoleKey.F: ExportNominees(); break;
				case ConsoleKey.G: SetSATToZero(); break;
				case ConsoleKey.H: PrintSelectionPackage(); break;
				case ConsoleKey.I: PrintInterviewSheetPdf(); break;
			}
		}

		void ExportNominees()
		{
			var exporter = new ServiceLayer.Exporters.ExcelNominees();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}

		void SetSATToZero()
		{
			Console.Write("Year: ");
			int year = Convert.ToInt32(Console.ReadLine());
			var mgr = new ServiceLayer.Nomination.NominationProcessManager();
			var process = mgr.GetProcess(year);
			foreach (var n in process.Nominations)
			{
				Console.Write('.');
				n.SATCriticalReading = 0;
				n.SATMath = 0;
				n.SATWriting = 0;
				n.SATTotal = 0;
			}
			mgr.SaveNominationProcess(process);
		}

		void PrintSelectionPackage()
		{
			var mgr = new ServiceLayer.Exporters.ExcelSelectionPackage();
			mgr.CreateDocument();
		}

		void PrintInterviewSheetPdf()
		{
			var exporter = new ServiceLayer.Exporters.PdfInterviewEvaluationForm();
			exporter.TestDocument();
			Console.WriteLine(exporter.FileFullName);
		}
	}
}
