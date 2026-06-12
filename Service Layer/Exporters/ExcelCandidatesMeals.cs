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
	public class ExcelCandidatesMeals : ExcelWriter
	{
		public ExcelCandidatesMeals()
			: base(_year.ToString(), "Candidate")
		{
			FileName = string.Format("Candidates_Meals-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			var mgrProcesses = new DataAccessLayer.Nomination.NominationProcessManager();
			var process = mgrProcesses.GetNominationProcessList().FirstOrDefault(p => p.Year == DateTime.Today.Year);
			List<string> mealChoices = process.Interview.MealChoices.Split(';').ToList();
			int colIndex = 1;
			_xlPkg.Workbook.Worksheets.Delete(0);
			_ws = _xlPkg.Workbook.Worksheets.Add("Candidates");
			_ws.Cells[1, colIndex++].Value = "Rank";
			_ws.Cells[1, colIndex++].Value = "Last Name";
			_ws.Cells[1, colIndex++].Value = "First Name";
			foreach (string mealChoice in mealChoices)
				_ws.Cells[1, colIndex++].Value = mealChoice;
			_ws.Cells[1, colIndex++].Value = "Email Address";
			_ws.Cells[1, colIndex++].Value = "Phone Number";
			_ws.Cells[1, colIndex++].Value = "Interview Time";
			_ws.Cells[1, colIndex++].Value = "Interviewer Names";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			var mgrCandidates = new DataAccessLayer.Nomination.CandidateManager();
			var qry = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year);
			int rowIndex = 2;
			foreach (var candidate in qry)
			{
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Rank;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.LastName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.FirstName;
				foreach (string mealChoice in mealChoices)
				{
					int meals = 0;
					if (candidate.Meal == mealChoice)
						meals++;
					foreach (var guest in candidate.Guests)
						if (guest.Meal == mealChoice)
							meals++;
					_ws.Cells[rowIndex, colIndex++].Value = meals;
				}
				_ws.Cells[rowIndex, colIndex++].Value = candidate.EmailAddress;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.PhoneNumber;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.InterviewTime.ToString("MM/dd/yyyy HH:mm");
				_ws.Cells[rowIndex, colIndex++].Value = candidate.InterviewerNames;
				rowIndex++;
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			List<string> columns = new List<string>() { "", "A", "B", "C", "D", "E", "F", "G" };
			_ws.Cells[rowIndex, 3].Value = "Total";
			colIndex = 4;
			foreach (var mealChoice in mealChoices)
			{
				_ws.Cells[rowIndex, colIndex].Formula = string.Format($"=Sum({columns[colIndex]}2:{columns[colIndex]}{rowIndex - 1})");
				colIndex++;
			}
			_ws.Cells[rowIndex, 1, rowIndex, colIndex].Style.Font.Bold = true;
			Save();
		}
	}
}
