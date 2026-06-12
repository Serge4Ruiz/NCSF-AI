using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class Applicant : Model
	{
		public string LetterSentOn { set; get; }
		public string StartedOn { set; get; }
		public string SubmittedOn { set; get; }
		public string CompletedOn { set; get; }
		public string RejectedOn { set; get; }
		public string ApprovedOn { set; get; }
		public string Status { set; get; }
		public string AgreedOn { set; get; }
		public string AgreedBy { set; get; }
		public bool HasIRSReturn { set; get; }
		public bool HasSatAct { set; get; }
		public bool HasTranscript { set; get; }
		public bool HasStatement { set; get; }
		public bool HasPicture { set; get; }
		public int DocumentSoidCount { set; get; }
		public int ApplicationDependentsCount { set; get; }


		public Applicant() { }

		public Applicant(Data.Model.NominationProcess.Applicant applicant)
		{
			Soid = applicant.Soid;
			CreatedOn = applicant.CreatedOn;
			CreatedBy = applicant.CreatedBy;
			CreatedID = applicant.CreatedID;
			CreatedAt = applicant.CreatedAt;
			LetterSentOn = applicant.LetterSentOn;
			StartedOn = applicant.StartedOn;
			SubmittedOn = applicant.SubmittedOn;
			CompletedOn = applicant.CompletedOn;
			RejectedOn = applicant.RejectedOn;
			ApprovedOn = applicant.ApprovedOn;
			Status = applicant.Status;
			AgreedOn = applicant.AgreedOn;
			AgreedBy = applicant.AgreedBy;
			HasIRSReturn = applicant.HasIRSReturn;
			HasSatAct = applicant.HasSatAct;
			HasTranscript = applicant.HasTranscript;
			HasStatement = applicant.HasStatement;
			HasPicture = applicant.HasPicture;
			DocumentSoidCount = applicant.DocumentSoid.Count();
			ApplicationDependentsCount = applicant.ApplicationDependents.Count();

		}
	}
}
