using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	/// <summary>
	/// Exports all the Nominations
	/// </summary>
	public class ExcelCandidatesCostSheet : ExcelWriter
	{
		public ExcelCandidatesCostSheet()
			: base(_year.ToString(), "Candidate")
		{
			FileName = string.Format("Candidates_Costs-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			int colIndex = 1;
			_xlPkg.Workbook.Worksheets.Delete(0);
			_ws = _xlPkg.Workbook.Worksheets.Add("Candidates");
			_ws.Cells[1, colIndex++].Value = "Rank";
			_ws.Cells[1, colIndex++].Value = "Last Name";
			_ws.Cells[1, colIndex++].Value = "First Name";
			_ws.Cells[1, colIndex++].Value = "City";
			_ws.Cells[1, colIndex++].Value = "Distance";
			_ws.Cells[1, colIndex++].Value = "Roundtrip";
			_ws.Cells[1, colIndex++].Value = "Gallons";
			_ws.Cells[1, colIndex++].Value = "Driving Cost";
			_ws.Cells[1, colIndex++].Value = "Tolls";
			_ws.Cells[1, colIndex++].Value = "Driving Total";
			_ws.Cells[1, colIndex++].Value = "Hotel";
			_ws.Cells[1, colIndex++].Value = "Total";
			_ws.Cells[1, colIndex++].Value = "Paid";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			var mgrProcesses = new DataAccessLayer.Nomination.NominationProcessManager();
			var process = mgrProcesses.GetNominationProcessList().FirstOrDefault(p => p.Year == DateTime.Today.Year);
			float mpg = .0f;
			float fuelPrice = .0f;
			if (process != null)
			{
				mpg = process.Interview.MPG;
				fuelPrice = process.Interview.FuelPrice;
			}
			var mgrCandidates = new DataAccessLayer.Nomination.CandidateManager();
			var qry = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year);
			int rowIndex = 2;
			Dictionary<int, int> bills = new Dictionary<int, int>();
			bills.Add(1, 0);
			bills.Add(5, 0);
			bills.Add(10, 0);
			bills.Add(20, 0);
			bills.Add(50, 0);
			bills.Add(100, 0);
			foreach (var candidate in qry)
			{
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Rank;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.LastName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.FirstName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrCity;
				_ws.Cells[rowIndex, colIndex++].Value = float.Parse(string.Format("{0:0.00}", candidate.Distance));
				_ws.Cells[rowIndex, colIndex++].Value = float.Parse(string.Format("{0:0.00}", candidate.Distance * 2));
				_ws.Cells[rowIndex, colIndex++].Value = float.Parse(string.Format("{0:0.00}", 2 * candidate.Distance / mpg)); // [mi] / [mi/gal]
				_ws.Cells[rowIndex, colIndex++].Value = float.Parse(string.Format("{0:0.00}", 2 * fuelPrice * candidate.Distance / mpg)); // [$/gal] * [mi] / [mi/gal]
				_ws.Cells[rowIndex, colIndex++].Value = float.Parse(string.Format("{0:0.00}", candidate.Tolls));
				_ws.Cells[rowIndex, colIndex++].Value = float.Parse(string.Format("{0:0.00}", 2 * fuelPrice * candidate.Distance / mpg + candidate.Tolls));
				_ws.Cells[rowIndex, colIndex++].Value = float.Parse(string.Format("{0:0.00}", candidate.Hotel));
				int total = (int)(candidate.Payment);
				_ws.Cells[rowIndex, colIndex++].Value = float.Parse(string.Format("{0:0.00}", total));
				_ws.Cells[rowIndex, 5, rowIndex, 7].Style.Numberformat.Format = "0.00";
				_ws.Cells[rowIndex, 8, rowIndex, colIndex].Style.Numberformat.Format = "_($* #,##0.00_);_($* (#,##0.00);_($* \" - \"_);_(@_)";
				//int bills100 = total / 100; total -= bills100 * 100;
				bills[100] += 0; // bills100;
								 //int bills50 = total / 50; total -= bills50 * 50;
				bills[50] += 0; // bills50;
				int bills20 = total / 20; total -= bills20 * 20; bills[20] += bills20;
				int bills10 = total / 10; total -= bills10 * 10; bills[10] += bills10;
				int bills5 = total / 5; total -= bills5 * 5; bills[5] += bills5;
				int bills1 = total; bills[1] += bills1;
				rowIndex++;
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			var wsCash = _xlPkg.Workbook.Worksheets.Add("Cash");
			wsCash.Cells[1, 1].Value = "Denomination";
			wsCash.Cells[1, 2].Value = "Count";
			wsCash.Cells[1, 3].Value = "Amount";
			wsCash.Cells[1, 1, 1, 3].Style.Font.Bold = true;
			rowIndex = 2;
			foreach (int denomination in bills.Keys)
			{
				wsCash.Cells[rowIndex, 1].Value = denomination;
				wsCash.Cells[rowIndex, 2].Value = bills[denomination];
				wsCash.Cells[rowIndex, 3].Value = denomination * bills[denomination];
				rowIndex++;
			}
			wsCash.Cells[2, 3, rowIndex, 3].Style.Numberformat.Format = "_($* #,##0_);_($* (#,##0);_($* \" - \"_);_(@_)";
			wsCash.Cells[rowIndex, 3].Formula = "=Sum(C1:C6)";
			wsCash.Cells[rowIndex, 4].Value = "Total";
			wsCash.Cells[rowIndex, 3, rowIndex, 4].Style.Font.Bold = true;
			//wsCash.Cells[1, 1, rowIndex, 4].AutoFitColumns();
			Save();
		}
	}
}
