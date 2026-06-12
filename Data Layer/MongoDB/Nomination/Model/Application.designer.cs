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
	public partial class Application : BaseDocument
	{
		#region Variables
		private ApplicationSelf _ApplicationSelf;
		private ApplicationParents _ApplicationParents;
		private List<ApplicationDependent> _ApplicationDependents;
		private List<Document> _DocumentList;

		#endregion

		#region Properties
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
		public ApplicationSelf ApplicationSelf { set { _ApplicationSelf = value; } get { return _ApplicationSelf ?? (_ApplicationSelf = new ApplicationSelf()); } }
		public ApplicationParents ApplicationParents { set { _ApplicationParents = value; } get { return _ApplicationParents ?? (_ApplicationParents = new ApplicationParents()); } }
		public List<ApplicationDependent> ApplicationDependents { set { _ApplicationDependents = value; } get { return _ApplicationDependents ?? (_ApplicationDependents = new List<ApplicationDependent>()); } }
		public List<Document> DocumentList { set { _DocumentList = value; } get { return _DocumentList ?? (_DocumentList = new List<Document>()); } }

		#endregion

		public Application()
			: base()
		{
		}

		public Application(CommonLayer.Data.Model.Nomination.Application application, string userSoid, string userName) : base(application)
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
			ApplicationSelf = new ApplicationSelf(application.ApplicationSelf, userSoid, userName);
			ApplicationParents = new ApplicationParents(application.ApplicationParents, userSoid, userName);
			foreach (var applicationDependent in application.ApplicationDependents)
				ApplicationDependents.Add(new ApplicationDependent(applicationDependent, userSoid, userName));
			foreach (var document in application.DocumentList)
				DocumentList.Add(new Document(document, userSoid, userName));

		}

		public CommonLayer.Data.Model.Nomination.Application ToModel()
		{
			var application = new CommonLayer.Data.Model.Nomination.Application();
			application.Soid = Id.ToString();
			foreach (var update in Updates)
				application.Updates.Add(update.ToModel());
			application.CreatedAt = CreatedAt;
			application.CreatedBy = CreatedBy;
			application.CreatedID = CreatedID;
			application.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				application.Modifications.Add(update.ToModel());
			application.NominationProcessSoid = NominationProcessSoid;
			application.Year = Year;
			application.NominationSoid = NominationSoid;
			application.NameFirst = NameFirst;
			application.NameMiddle = NameMiddle;
			application.NameLast = NameLast;
			application.AddrStreet = AddrStreet;
			application.AddrLine2 = AddrLine2;
			application.AddrCity = AddrCity;
			application.AddrState = AddrState;
			application.AddrZip = AddrZip;
			application.PhoneNumber = PhoneNumber;
			application.PhoneType = PhoneType;
			application.EmailAddress = EmailAddress;
			application.SATTotal = SATTotal;
			application.GPANonWeighted = GPANonWeighted;
			application.GPAWeighted = GPAWeighted;
			application.SchoolSoid = SchoolSoid;
			application.SchoolName = SchoolName;
			application.Rank = Rank;
			application.Reference = Reference;
			application.DocumentSoid = DocumentSoid;
			application.LetterSentDate = LetterSentDate;
			application.StartedDate = StartedDate;
			application.SubmittedDate = SubmittedDate;
			application.CompletedDate = CompletedDate;
			application.RejectedDate = RejectedDate;
			application.ApprovedDate = ApprovedDate;
			application.Status = Status;
			application.Decision = Decision;
			application.UserName = UserName;
			application.Password = Password;
			application.AgreedDate = AgreedDate;
			application.AgreedBy = AgreedBy;
			application.HasIRSReturn = HasIRSReturn;
			application.HasSatAct = HasSatAct;
			application.HasTranscript = HasTranscript;
			application.HasStatement = HasStatement;
			application.HasPicture = HasPicture;
			application.CandidateSoid = CandidateSoid;
			application.MasonicSponsor = MasonicSponsor;
			application.ApplicationSelf = ApplicationSelf.ToModel();
			application.ApplicationParents = ApplicationParents.ToModel();
			foreach (var applicationDependent in ApplicationDependents)
				application.ApplicationDependents.Add(applicationDependent.ToModel());
			foreach (var document in DocumentList)
				application.DocumentList.Add(document.ToModel());

			return application;
		}
	}
}
