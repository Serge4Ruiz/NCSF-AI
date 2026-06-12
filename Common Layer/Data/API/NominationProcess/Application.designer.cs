using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class Application : Model
	{
		public int Year { set; get; }
		public string Notes { set; get; }
		public int Rank { set; get; }
		public string Username { set; get; }
		public string Password { set; get; }
		public Guid Reference { set; get; }
		public string AccessCode { set; get; }
		public string MemberSoid { set; get; }
		public string Outcome { set; get; }
		public string NameFirst { set; get; }
		public string NameMiddle { set; get; }
		public string NameLast { set; get; }
		public string FullName { set; get; }
		public string AddrStreet { set; get; }
		public string AddrLine2 { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZipCode { set; get; }
		public string PhoneNumber { set; get; }
		public string PhoneType { set; get; }
		public string EmailAddress { set; get; }
		public bool HasTranscript { set; get; }
		public float GPANonWeighted { set; get; }
		public float GPAWeighted { set; get; }
		public bool HasSATScore { set; get; }
		public bool SATTotalNoScore { set; get; }
		public int SATCriticalReading { set; get; }
		public int SATMath { set; get; }
		public int SATWriting { set; get; }
		public int SATTotal { set; get; }
		public int CompositeAct { set; get; }
		public bool HasSponsor { set; get; }
		public bool HasRecommendation { set; get; }


		public Application() { }

		public Application(Data.Model.NominationProcess.Application application)
		{
			Soid = application.Soid;
			CreatedOn = application.CreatedOn;
			CreatedBy = application.CreatedBy;
			CreatedID = application.CreatedID;
			CreatedAt = application.CreatedAt;
			Year = application.Year;
			Notes = application.Notes;
			Rank = application.Rank;
			Username = application.Username;
			Password = application.Password;
			Reference = application.Reference;
			AccessCode = application.AccessCode;
			MemberSoid = application.MemberSoid;
			Outcome = application.Outcome;
			NameFirst = application.NameFirst;
			NameMiddle = application.NameMiddle;
			NameLast = application.NameLast;
			FullName = application.FullName;
			AddrStreet = application.AddrStreet;
			AddrLine2 = application.AddrLine2;
			AddrCity = application.AddrCity;
			AddrState = application.AddrState;
			AddrZipCode = application.AddrZipCode;
			PhoneNumber = application.PhoneNumber;
			PhoneType = application.PhoneType;
			EmailAddress = application.EmailAddress;
			HasTranscript = application.HasTranscript;
			GPANonWeighted = application.GPANonWeighted;
			GPAWeighted = application.GPAWeighted;
			HasSATScore = application.HasSATScore;
			SATTotalNoScore = application.SATTotalNoScore;
			SATCriticalReading = application.SATCriticalReading;
			SATMath = application.SATMath;
			SATWriting = application.SATWriting;
			SATTotal = application.SATTotal;
			CompositeAct = application.CompositeAct;
			HasSponsor = application.HasSponsor;
			HasRecommendation = application.HasRecommendation;

		}
	}
}
