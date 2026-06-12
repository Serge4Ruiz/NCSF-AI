using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class Application : Model
	{
		public string NominationProcessSoid { set; get; }
		public int Year { set; get; }
		public string NominationSoid { set; get; }
		public string NameFirst { set; get; }
		public string NameMiddle { set; get; }
		public string NameLast { set; get; }
		public string AddrStreet { set; get; }
		public string AddrLine2 { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZip { set; get; }
		public string PhoneNumber { set; get; }
		public string PhoneType { set; get; }
		public string EmailAddress { set; get; }
		public int SATTotal { set; get; }
		public float GPANonWeighted { set; get; }
		public float GPAWeighted { set; get; }
		public string SchoolSoid { set; get; }
		public string SchoolName { set; get; }
		public int Rank { set; get; }
		public Guid Reference { set; get; }
		public string DocumentSoid { set; get; }
		public string LetterSentDate { set; get; }
		public string StartedDate { set; get; }
		public string SubmittedDate { set; get; }
		public string CompletedDate { set; get; }
		public string RejectedDate { set; get; }
		public string ApprovedDate { set; get; }
		public string Status { set; get; }
		public string Decision { set; get; }
		public string UserName { set; get; }
		public string Password { set; get; }
		public string AgreedDate { set; get; }
		public string AgreedBy { set; get; }
		public bool HasIRSReturn { set; get; }
		public bool HasSatAct { set; get; }
		public bool HasTranscript { set; get; }
		public bool HasStatement { set; get; }
		public bool HasPicture { set; get; }
		public string CandidateSoid { set; get; }
		public string MasonicSponsor { set; get; }
		public int ApplicationDependentsCount { set; get; }
		public int DocumentListCount { set; get; }


		public Application() { }

		public Application(Data.Model.Nomination.Application application)
		{
			Soid = application.Soid;
			CreatedOn = application.CreatedOn;
			CreatedBy = application.CreatedBy;
			CreatedID = application.CreatedID;
			CreatedAt = application.CreatedAt;
			NominationProcessSoid = application.NominationProcessSoid;
			Year = application.Year;
			NominationSoid = application.NominationSoid;
			NameFirst = application.NameFirst;
			NameMiddle = application.NameMiddle;
			NameLast = application.NameLast;
			AddrStreet = application.AddrStreet;
			AddrLine2 = application.AddrLine2;
			AddrCity = application.AddrCity;
			AddrState = application.AddrState;
			AddrZip = application.AddrZip;
			PhoneNumber = application.PhoneNumber;
			PhoneType = application.PhoneType;
			EmailAddress = application.EmailAddress;
			SATTotal = application.SATTotal;
			GPANonWeighted = application.GPANonWeighted;
			GPAWeighted = application.GPAWeighted;
			SchoolSoid = application.SchoolSoid;
			SchoolName = application.SchoolName;
			Rank = application.Rank;
			Reference = application.Reference;
			DocumentSoid = application.DocumentSoid;
			LetterSentDate = application.LetterSentDate;
			StartedDate = application.StartedDate;
			SubmittedDate = application.SubmittedDate;
			CompletedDate = application.CompletedDate;
			RejectedDate = application.RejectedDate;
			ApprovedDate = application.ApprovedDate;
			Status = application.Status;
			Decision = application.Decision;
			UserName = application.UserName;
			Password = application.Password;
			AgreedDate = application.AgreedDate;
			AgreedBy = application.AgreedBy;
			HasIRSReturn = application.HasIRSReturn;
			HasSatAct = application.HasSatAct;
			HasTranscript = application.HasTranscript;
			HasStatement = application.HasStatement;
			HasPicture = application.HasPicture;
			CandidateSoid = application.CandidateSoid;
			MasonicSponsor = application.MasonicSponsor;
			ApplicationDependentsCount = application.ApplicationDependents.Count();
			DocumentListCount = application.DocumentList.Count();

		}
	}
}
