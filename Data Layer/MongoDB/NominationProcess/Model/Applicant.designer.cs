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
	public partial class Applicant : BaseDocument
	{
		#region Variables
		private List<string> _DocumentSoid;
		private ApplicationSelf _ApplicationSelf;
		private ApplicationFamily _ApplicationFamily;
		private ApplicationParent _ApplicationParent1;
		private ApplicationParent _ApplicationParent2;
		private List<ApplicationDependent> _ApplicationDependents;

		#endregion

		#region Properties
		public string LetterSentOn { set; get; }
		public string StartedOn { set; get; }
		public string SubmittedOn { set; get; }
		public string CompletedOn { set; get; }
		public string RejectedOn { set; get; }
		public string ApprovedOn { set; get; }
		public string Status { set; get; }
		public List<string> DocumentSoid { set { _DocumentSoid = value; } get { return _DocumentSoid ?? (_DocumentSoid = new List<string>()); } }
		public string AgreedOn { set; get; }
		public string AgreedBy { set; get; }
		public bool HasIRSReturn { set; get; }
		public bool HasSatAct { set; get; }
		public bool HasTranscript { set; get; }
		public bool HasStatement { set; get; }
		public bool HasPicture { set; get; }
		public ApplicationSelf ApplicationSelf { set { _ApplicationSelf = value; } get { return _ApplicationSelf ?? (_ApplicationSelf = new ApplicationSelf()); } }
		public ApplicationFamily ApplicationFamily { set { _ApplicationFamily = value; } get { return _ApplicationFamily ?? (_ApplicationFamily = new ApplicationFamily()); } }
		public ApplicationParent ApplicationParent1 { set { _ApplicationParent1 = value; } get { return _ApplicationParent1 ?? (_ApplicationParent1 = new ApplicationParent()); } }
		public ApplicationParent ApplicationParent2 { set { _ApplicationParent2 = value; } get { return _ApplicationParent2 ?? (_ApplicationParent2 = new ApplicationParent()); } }
		public List<ApplicationDependent> ApplicationDependents { set { _ApplicationDependents = value; } get { return _ApplicationDependents ?? (_ApplicationDependents = new List<ApplicationDependent>()); } }

		#endregion

		public Applicant()
			: base()
		{
		}

		public Applicant(CommonLayer.Data.Model.NominationProcess.Applicant applicant, string userSoid, string userName) : base(applicant)
		{
			if (applicant == null)
				return;
			if (applicant.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(applicant.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			LetterSentOn = applicant.LetterSentOn;
			StartedOn = applicant.StartedOn;
			SubmittedOn = applicant.SubmittedOn;
			CompletedOn = applicant.CompletedOn;
			RejectedOn = applicant.RejectedOn;
			ApprovedOn = applicant.ApprovedOn;
			Status = applicant.Status;
			foreach (string val in applicant.DocumentSoid)
				DocumentSoid.Add(val);
			AgreedOn = applicant.AgreedOn;
			AgreedBy = applicant.AgreedBy;
			HasIRSReturn = applicant.HasIRSReturn;
			HasSatAct = applicant.HasSatAct;
			HasTranscript = applicant.HasTranscript;
			HasStatement = applicant.HasStatement;
			HasPicture = applicant.HasPicture;
			ApplicationSelf = new ApplicationSelf(applicant.ApplicationSelf, userSoid, userName);
			ApplicationFamily = new ApplicationFamily(applicant.ApplicationFamily, userSoid, userName);
			ApplicationParent1 = new ApplicationParent(applicant.ApplicationParent1, userSoid, userName);
			ApplicationParent2 = new ApplicationParent(applicant.ApplicationParent2, userSoid, userName);
			foreach (var applicationDependent in applicant.ApplicationDependents)
				ApplicationDependents.Add(new ApplicationDependent(applicationDependent, userSoid, userName));

		}

		public CommonLayer.Data.Model.NominationProcess.Applicant ToModel()
		{
			var applicant = new CommonLayer.Data.Model.NominationProcess.Applicant();
			applicant.Soid = Id.ToString();
			foreach (var update in Updates)
				applicant.Updates.Add(update.ToModel());
			applicant.CreatedAt = CreatedAt;
			applicant.CreatedBy = CreatedBy;
			applicant.CreatedID = CreatedID;
			applicant.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				applicant.Modifications.Add(update.ToModel());
			applicant.LetterSentOn = LetterSentOn;
			applicant.StartedOn = StartedOn;
			applicant.SubmittedOn = SubmittedOn;
			applicant.CompletedOn = CompletedOn;
			applicant.RejectedOn = RejectedOn;
			applicant.ApprovedOn = ApprovedOn;
			applicant.Status = Status;
			foreach (string val in DocumentSoid)
				applicant.DocumentSoid.Add(val);
			applicant.AgreedOn = AgreedOn;
			applicant.AgreedBy = AgreedBy;
			applicant.HasIRSReturn = HasIRSReturn;
			applicant.HasSatAct = HasSatAct;
			applicant.HasTranscript = HasTranscript;
			applicant.HasStatement = HasStatement;
			applicant.HasPicture = HasPicture;
			applicant.ApplicationSelf = ApplicationSelf.ToModel();
			applicant.ApplicationFamily = ApplicationFamily.ToModel();
			applicant.ApplicationParent1 = ApplicationParent1.ToModel();
			applicant.ApplicationParent2 = ApplicationParent2.ToModel();
			foreach (var applicationDependent in ApplicationDependents)
				applicant.ApplicationDependents.Add(applicationDependent.ToModel());

			return applicant;
		}
	}
}
