using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess.Model
{
	[BsonIgnoreExtraElements]
	public partial class Application : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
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

		#endregion

		public Application()
			: base()
		{
		}

		public Application(CommonLayer.Data.Model.NominationProcess.Application application, string userSoid, string userName) : base(application)
		{
			if (application == null)
				return;
			if (application.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(application.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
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

		public CommonLayer.Data.Model.NominationProcess.Application ToModel()
		{
			var application = new CommonLayer.Data.Model.NominationProcess.Application();
			application.Soid = Id.ToString();
			foreach (var update in Updates)
				application.Updates.Add(update.ToModel());
			application.CreatedAt = CreatedAt;
			application.CreatedBy = CreatedBy;
			application.CreatedID = CreatedID;
			application.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				application.Modifications.Add(update.ToModel());
			application.Year = Year;
			application.Notes = Notes;
			application.Rank = Rank;
			application.Username = Username;
			application.Password = Password;
			application.Reference = Reference;
			application.AccessCode = AccessCode;
			application.MemberSoid = MemberSoid;
			application.Outcome = Outcome;
			application.NameFirst = NameFirst;
			application.NameMiddle = NameMiddle;
			application.NameLast = NameLast;
			application.FullName = FullName;
			application.AddrStreet = AddrStreet;
			application.AddrLine2 = AddrLine2;
			application.AddrCity = AddrCity;
			application.AddrState = AddrState;
			application.AddrZipCode = AddrZipCode;
			application.PhoneNumber = PhoneNumber;
			application.PhoneType = PhoneType;
			application.EmailAddress = EmailAddress;
			application.HasTranscript = HasTranscript;
			application.GPANonWeighted = GPANonWeighted;
			application.GPAWeighted = GPAWeighted;
			application.HasSATScore = HasSATScore;
			application.SATTotalNoScore = SATTotalNoScore;
			application.SATCriticalReading = SATCriticalReading;
			application.SATMath = SATMath;
			application.SATWriting = SATWriting;
			application.SATTotal = SATTotal;
			application.CompositeAct = CompositeAct;
			application.HasSponsor = HasSponsor;
			application.HasRecommendation = HasRecommendation;

			return application;
		}
	}
}
