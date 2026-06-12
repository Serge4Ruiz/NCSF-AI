using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Importers
{
	public class ExcelNominations : ExcelReader
	{
		public ExcelNominations(string fileName, params string[] folders)
			: base(fileName, folders)
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void ReadDocument()
		{
			int rowIndex = 2;
			int colIndex = 1;
			var mgrNominationProcesses = new DataAccessLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcesses.GetNominationProcessList().Last();
			process.Nominations.Clear();
			do
			{
				colIndex = 1;
				string soid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				var nomination = process.Nominations.FirstOrDefault(n => n.Soid == soid);
				if (nomination == null)
				{
					nomination = new CommonLayer.Data.Model.Nomination.Nomination();
					nomination.Soid = soid;
					process.Nominations.Add(nomination);
				}
				nomination.NameFirst = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.NameLast = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.AddrStreet = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.AddrLine2 = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.AddrCity = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.AddrState = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.AddrZip = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.EmailAddress = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.Password = GetString(_sheet.Cells[rowIndex, colIndex++].Value).Base64Encode();
				nomination.AccessCode = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.CompletedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.CompositeAct = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.CounselorPhoneNumber = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.CounselorEmailAddress = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.CreatedOn = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.DocsSentOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.GPANonWeighted = GetFloat(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.GPAWeighted = GetFloat(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.HasRecommendation = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.HasSATScore = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.HasTranscript = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.NameMiddle = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.Notes = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.PhoneNumber = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.PhoneType = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.RecommendedBy = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.SATCriticalReading = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.SATMath = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.SATTotal = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.SATTotalNoScore = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.SATWriting = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.SchoolName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.SchoolSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.SchoolTitle = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				nomination.SubmittedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Value);
				rowIndex++;
			}
			while (rowIndex <= _lastRow);
			mgrNominationProcesses.SaveNominationProcess(process, null, null);
		}
	}
}
