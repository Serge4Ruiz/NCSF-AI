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
	public class ExcelNominations : ExcelWriter
	{
		public ExcelNominations()
			: base(_year.ToString(), "Nomination")
		{
			FileName = string.Format("Nominations-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			int colIndex = 1;
			_xlPkg.Workbook.Worksheets.Delete(0);
			_ws = _xlPkg.Workbook.Worksheets.Add("Nominations");
			_ws.Cells[1, colIndex++].Value = "Soid";
			_ws.Cells[1, colIndex++].Value = "First Name";
			_ws.Cells[1, colIndex++].Value = "Last Name";
			_ws.Cells[1, colIndex++].Value = "Street";
			_ws.Cells[1, colIndex++].Value = "Line 2";
			_ws.Cells[1, colIndex++].Value = "City";
			_ws.Cells[1, colIndex++].Value = "State";
			_ws.Cells[1, colIndex++].Value = "Zip";
			_ws.Cells[1, colIndex++].Value = "Email Address";
			_ws.Cells[1, colIndex++].Value = "Password";
			_ws.Cells[1, colIndex++].Value = "Access Code";
			_ws.Cells[1, colIndex++].Value = "Completed On";
			_ws.Cells[1, colIndex++].Value = "Composite Act";
			_ws.Cells[1, colIndex++].Value = "Counselor Phone Number";
			_ws.Cells[1, colIndex++].Value = "Counselor Email Address";
			_ws.Cells[1, colIndex++].Value = "Created On";
			_ws.Cells[1, colIndex++].Value = "Docs Sent On";
			_ws.Cells[1, colIndex++].Value = "GPAN on Weighted";
			_ws.Cells[1, colIndex++].Value = "GPA Weighted";
			_ws.Cells[1, colIndex++].Value = "Has Recommendation";
			_ws.Cells[1, colIndex++].Value = "Has SATS core";
			_ws.Cells[1, colIndex++].Value = "Has Transcript";
			_ws.Cells[1, colIndex++].Value = "Name Middle";
			_ws.Cells[1, colIndex++].Value = "Notes";
			_ws.Cells[1, colIndex++].Value = "Phone Number";
			_ws.Cells[1, colIndex++].Value = "Phone Type";
			_ws.Cells[1, colIndex++].Value = "Recommended By";
			_ws.Cells[1, colIndex++].Value = "SAT Critical Reading";
			_ws.Cells[1, colIndex++].Value = "SAT Math";
			_ws.Cells[1, colIndex++].Value = "SAT Total";
			_ws.Cells[1, colIndex++].Value = "SAT Total No Score";
			_ws.Cells[1, colIndex++].Value = "SAT Writing";
			_ws.Cells[1, colIndex++].Value = "School Name";
			_ws.Cells[1, colIndex++].Value = "School Soid";
			_ws.Cells[1, colIndex++].Value = "School Title";
			_ws.Cells[1, colIndex++].Value = "Submitted On";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			var mgrNominationProcess = new DataAccessLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcess.GetNominationProcessList().FirstOrDefault(p => p.Year == DateTime.Now.Year);
			if (process != null)
			{
				var qry = process.Nominations;
				int rowIndex = 2;
				foreach (var nominee in qry)
				{
					colIndex = 1;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.Soid;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.NameFirst;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.NameLast;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrStreet;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrLine2;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrCity;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrState;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrZip.ToZipCode();
					_ws.Cells[rowIndex, colIndex++].Value = nominee.EmailAddress.ToEmailAddress();
					_ws.Cells[rowIndex, colIndex++].Value = nominee.Password;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AccessCode;
					_ws.Cells[rowIndex, colIndex++].Value = (nominee.CompletedOn.HasValue ? nominee.CompletedOn.Value.ToString("MM/dd/yyyy HH:mm") : "");
					_ws.Cells[rowIndex, colIndex++].Value = nominee.CompositeAct;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.CounselorPhoneNumber;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.CounselorEmailAddress;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.CreatedOn.ToString("MM/dd/yyyy HH:mm");
					_ws.Cells[rowIndex, colIndex++].Value = (nominee.DocsSentOn.HasValue ? nominee.DocsSentOn.Value.ToString("MM/dd/yyyy HH:mm") : "");
					_ws.Cells[rowIndex, colIndex++].Value = nominee.GPANonWeighted.ToString("0.0000");
					_ws.Cells[rowIndex, colIndex++].Value = nominee.GPAWeighted.ToString("0.0000");
					_ws.Cells[rowIndex, colIndex++].Value = nominee.HasRecommendation;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.HasSATScore;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.HasTranscript;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.NameMiddle;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.Notes;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.PhoneNumber;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.PhoneType;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.RecommendedBy;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.SATCriticalReading;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.SATMath;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.SATTotal;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.SATTotalNoScore;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.SATWriting;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.SchoolName;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.SchoolSoid;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.SchoolTitle;
					_ws.Cells[rowIndex, colIndex++].Value = (nominee.SubmittedOn.HasValue ? nominee.SubmittedOn.Value.ToString("MM/dd/yyyy HH:mm") : "");
					rowIndex++;
				}
				for (int i = 1; i <= colIndex; i++)
					_ws.Column(i).AutoFit();
			}
			Save();
		}
	}
}
