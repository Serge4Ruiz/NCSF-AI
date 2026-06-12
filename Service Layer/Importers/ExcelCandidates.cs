using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Importers
{
	/// <summary>
	/// Exports all the Applications
	/// </summary>
	public class ExcelCandidates : ExcelReader
	{
		public ExcelCandidates(string fileName, params string[] folders)
			: base(fileName, folders)
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void ReadDocument()
		{
			var mgrCandidate = new DataAccessLayer.Nomination.CandidateManager();
			mgrCandidate.Clear();
			int rowIndex = 2;
			int colIndex = 2;
			do
			{
				colIndex = 2;
				string candidateSoid = GetString(_sheet.Cells[rowIndex, 1].Value);
				var candidate = mgrCandidate.GetCandidateList().FirstOrDefault(a => a.Soid == candidateSoid);
				if (candidate == null || candidate.Soid == null)
				{
					candidate = new CommonLayer.Data.Model.Nomination.Candidate();
				}
				candidate.Soid = candidateSoid;
				candidate.AddrCity = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.AddrStreet = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.AddrZipCode = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.AlternateOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.ApplicationSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.ApprovedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.CreatedOn = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Distance = GetFloat(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.FirstName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.LastName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.FullName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Hotel = GetFloat(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.InterviewerNames = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.InterviewSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.InterviewTime = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Meal = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.MemberSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Notes = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Payment = GetFloat(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Present = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Rank = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.RejectedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.GPANonWeighted = GetFloat(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.GPAWeighted = GetFloat(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Slot = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Soid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Status = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Tolls = GetFloat(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.TravelCost = GetFloat(_sheet.Cells[rowIndex, colIndex++].Value);
				candidate.Year = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				mgrCandidate.SaveCandidate(candidate, null, null);
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
		}
	}
}
