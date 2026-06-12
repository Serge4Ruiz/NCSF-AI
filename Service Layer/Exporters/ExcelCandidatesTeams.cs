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
	public class ExcelCandidatesTeams : ExcelWriter
	{
		public ExcelCandidatesTeams()
			: base(_year.ToString(), "Candidate")
		{
			FileName = string.Format("Candidates_Teams-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			_xlPkg.Workbook.Worksheets.Delete(0);
			var mgrCandidates = new DataAccessLayer.Nomination.CandidateManager();
			var mgrProcesses = new DataAccessLayer.Nomination.NominationProcessManager();
			var process = mgrProcesses.GetNominationProcessList().FirstOrDefault(p => p.Year == DateTime.Today.Year);
			if (process != null && process.InterviewOn.HasValue)
			{
				var interview = process.Interview;
				DateTime start = process.InterviewOn.Value.Date.AddHours(8);
				int k = 1;
				foreach (var team in interview.InterviewTeams)
				{
					int rowIndex = 2;
					var sheet = _xlPkg.Workbook.Worksheets.Add(string.Format("{0:0}", k));
					sheet.Cells[1, 1].Value = string.Format("Team #{0}", k);
					sheet.Cells[1, 1].Style.Font.Size = 14;
					sheet.Cells[1, 1].Style.Font.Bold = true;
					sheet.Cells[1, 1, 1, 5].Merge = true;
					foreach (var interviewer in team.Interviewers)
					{
						sheet.Cells[rowIndex, 1].Value = interviewer.MemberName;
						sheet.Cells[rowIndex, 1].Style.Font.Size = 14;
						sheet.Cells[rowIndex, 1].Style.Font.Bold = true;
						sheet.Cells[rowIndex, 1, rowIndex, 5].Merge = true;
						rowIndex++;
					}
					int colIndex = 1;
					sheet.Cells[rowIndex, colIndex++].Value = "Time";
					sheet.Cells[rowIndex, colIndex++].Value = "First Name";
					sheet.Cells[rowIndex, colIndex++].Value = "Last Name";
					sheet.Cells[rowIndex, colIndex++].Value = "Rank";
					sheet.Cells[rowIndex, colIndex++].Value = "SAT";
					sheet.Cells[rowIndex, 1, rowIndex, colIndex].Style.Font.Bold = true;
					rowIndex++;
					for (int t = 0; t < 9; t++)
					{
						colIndex = 1;
						DateTime slotTime = start.AddMinutes(30 * t);
						var schedule = interview.Schedules.FirstOrDefault(s =>
							s.InterviewTeamSoid == team.Soid &&
							s.Time.HasValue &&
							s.Time.Value.Hour == slotTime.Hour &&
							s.Time.Value.Minute == slotTime.Minute);
						if (schedule == null || schedule.CandidateSoid == null)
						{
							sheet.Cells[rowIndex, colIndex++].Value = string.Format("{0:HH:mm}", slotTime.AddHours(1));
						}
						else
						{
							var candidate = mgrCandidates.GetCandidate(schedule.CandidateSoid);
							sheet.Cells[rowIndex, colIndex++].Value = string.Format("{0:HH:mm}", slotTime.AddHours(1));
							sheet.Cells[rowIndex, colIndex++].Value = candidate.LastName;
							sheet.Cells[rowIndex, colIndex++].Value = candidate.FirstName;
							sheet.Cells[rowIndex, colIndex++].Value = candidate.Rank;
							sheet.Cells[rowIndex, colIndex++].Value = candidate.GPANonWeighted;
							sheet.Cells[rowIndex, colIndex++].Value = candidate.GPAWeighted;
						}
						rowIndex++;
					}
					//for (int i = 1; i <= colIndex; i++)
					//	sheet.Column(i).AutoFit();
					k++;
				}
			}
			Save();
		}
	}
}
