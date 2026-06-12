using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination.Model
{
	[BsonIgnoreExtraElements]
	public partial class Nomination : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string SchoolSoid { set; get; }
		public string SchoolName { set; get; }
		public string Notes { set; get; }
		public DateTime? SubmittedOn { set; get; }
		public DateTime? DocsSentOn { set; get; }
		public DateTime? CompletedOn { set; get; }
		public string NameFirst { set; get; }
		public string NameMiddle { set; get; }
		public string NameLast { set; get; }
		public string AddrStreet { set; get; }
		public string AddrLine2 { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZip { set; get; }
		public string AddrZipCode { set; get; }
		public string PhoneNumber { set; get; }
		public string PhoneType { set; get; }
		public string EmailAddress { set; get; }
		public bool HasRecommendation { set; get; }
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
		public string RecommendedBy { set; get; }
		public string CounselorPhone { set; get; }
		public string CounselorPhoneNumber { set; get; }
		public string CounselorEmailAddress { set; get; }
		public string SchoolTitle { set; get; }
		public string AccessCode { set; get; }
		public string Password { set; get; }
		public string MasonicSponsor { set; get; }
		public string MasonName { set; get; }
		public string MasonPhoneNumber { set; get; }
		public string MasonicLodges { set; get; }
		public string MasonicTitles { set; get; }
		public string MasonicTie { set; get; }
		public string Outcome { set; get; }

		#endregion

		public Nomination()
			: base()
		{
		}

		public Nomination(CommonLayer.Data.Model.Nomination.Nomination nomination, string userSoid, string userName) : base(nomination)
		{
			if (nomination == null)
				return;
			if (nomination.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(nomination.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			SchoolSoid = nomination.SchoolSoid;
			SchoolName = nomination.SchoolName;
			Notes = nomination.Notes;
			SubmittedOn = nomination.SubmittedOn;
			DocsSentOn = nomination.DocsSentOn;
			CompletedOn = nomination.CompletedOn;
			NameFirst = nomination.NameFirst;
			NameMiddle = nomination.NameMiddle;
			NameLast = nomination.NameLast;
			AddrStreet = nomination.AddrStreet;
			AddrLine2 = nomination.AddrLine2;
			AddrCity = nomination.AddrCity;
			AddrState = nomination.AddrState;
			AddrZip = nomination.AddrZip;
			AddrZipCode = nomination.AddrZipCode;
			PhoneNumber = nomination.PhoneNumber;
			PhoneType = nomination.PhoneType;
			EmailAddress = nomination.EmailAddress;
			HasRecommendation = nomination.HasRecommendation;
			HasTranscript = nomination.HasTranscript;
			GPANonWeighted = nomination.GPANonWeighted;
			GPAWeighted = nomination.GPAWeighted;
			HasSATScore = nomination.HasSATScore;
			SATTotalNoScore = nomination.SATTotalNoScore;
			SATCriticalReading = nomination.SATCriticalReading;
			SATMath = nomination.SATMath;
			SATWriting = nomination.SATWriting;
			SATTotal = nomination.SATTotal;
			CompositeAct = nomination.CompositeAct;
			RecommendedBy = nomination.RecommendedBy;
			CounselorPhone = nomination.CounselorPhone;
			CounselorPhoneNumber = nomination.CounselorPhoneNumber;
			CounselorEmailAddress = nomination.CounselorEmailAddress;
			SchoolTitle = nomination.SchoolTitle;
			AccessCode = nomination.AccessCode;
			Password = nomination.Password;
			MasonicSponsor = nomination.MasonicSponsor;
			MasonName = nomination.MasonName;
			MasonPhoneNumber = nomination.MasonPhoneNumber;
			MasonicLodges = nomination.MasonicLodges;
			MasonicTitles = nomination.MasonicTitles;
			MasonicTie = nomination.MasonicTie;
			Outcome = nomination.Outcome;

		}

		public CommonLayer.Data.Model.Nomination.Nomination ToModel()
		{
			var nomination = new CommonLayer.Data.Model.Nomination.Nomination();
			nomination.Soid = Id.ToString();
			foreach (var update in Updates)
				nomination.Updates.Add(update.ToModel());
			nomination.CreatedAt = CreatedAt;
			nomination.CreatedBy = CreatedBy;
			nomination.CreatedID = CreatedID;
			nomination.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				nomination.Modifications.Add(update.ToModel());
			nomination.SchoolSoid = SchoolSoid;
			nomination.SchoolName = SchoolName;
			nomination.Notes = Notes;
			nomination.SubmittedOn = SubmittedOn;
			nomination.DocsSentOn = DocsSentOn;
			nomination.CompletedOn = CompletedOn;
			nomination.NameFirst = NameFirst;
			nomination.NameMiddle = NameMiddle;
			nomination.NameLast = NameLast;
			nomination.AddrStreet = AddrStreet;
			nomination.AddrLine2 = AddrLine2;
			nomination.AddrCity = AddrCity;
			nomination.AddrState = AddrState;
			nomination.AddrZip = AddrZip;
			nomination.AddrZipCode = AddrZipCode;
			nomination.PhoneNumber = PhoneNumber;
			nomination.PhoneType = PhoneType;
			nomination.EmailAddress = EmailAddress;
			nomination.HasRecommendation = HasRecommendation;
			nomination.HasTranscript = HasTranscript;
			nomination.GPANonWeighted = GPANonWeighted;
			nomination.GPAWeighted = GPAWeighted;
			nomination.HasSATScore = HasSATScore;
			nomination.SATTotalNoScore = SATTotalNoScore;
			nomination.SATCriticalReading = SATCriticalReading;
			nomination.SATMath = SATMath;
			nomination.SATWriting = SATWriting;
			nomination.SATTotal = SATTotal;
			nomination.CompositeAct = CompositeAct;
			nomination.RecommendedBy = RecommendedBy;
			nomination.CounselorPhone = CounselorPhone;
			nomination.CounselorPhoneNumber = CounselorPhoneNumber;
			nomination.CounselorEmailAddress = CounselorEmailAddress;
			nomination.SchoolTitle = SchoolTitle;
			nomination.AccessCode = AccessCode;
			nomination.Password = Password;
			nomination.MasonicSponsor = MasonicSponsor;
			nomination.MasonName = MasonName;
			nomination.MasonPhoneNumber = MasonPhoneNumber;
			nomination.MasonicLodges = MasonicLodges;
			nomination.MasonicTitles = MasonicTitles;
			nomination.MasonicTie = MasonicTie;
			nomination.Outcome = Outcome;

			return nomination;
		}
	}
}
