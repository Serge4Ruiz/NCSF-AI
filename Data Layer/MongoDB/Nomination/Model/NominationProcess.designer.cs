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
	public partial class NominationProcess : BaseDocument
	{
		#region Variables
		private List<Nomination> _Nominations;
		private Interview _Interview;

		#endregion

		#region Properties
		public int Year { set; get; }
		public DateTime? NominationStartOn { set; get; }
		public string NominationStartDate { set; get; }
		public DateTime? NominationEndOn { set; get; }
		public string NominationEndDate { set; get; }
		public DateTime? ApplicationStartOn { set; get; }
		public string ApplicationStartDate { set; get; }
		public DateTime? ApplicationEndOn { set; get; }
		public string ApplicationEndDate { set; get; }
		public DateTime? SelectionPkgDueOn { set; get; }
		public string SelectionPkgDueDate { set; get; }
		public DateTime? SelectionMtgOn { set; get; }
		public string SelectionMtgDate { set; get; }
		public DateTime? InterviewPkgDueOn { set; get; }
		public string InterviewPkgDueDate { set; get; }
		public DateTime? InvitationsDueOn { set; get; }
		public string InvitationsDueDate { set; get; }
		public DateTime? InterviewOn { set; get; }
		public string InterviewDate { set; get; }
		public DateTime? DecisionMtgOn { set; get; }
		public string DecisionMtgDate { set; get; }
		public DateTime? NotificationDueOn { set; get; }
		public string NotificationDueDate { set; get; }
		public List<Nomination> Nominations { set { _Nominations = value; } get { return _Nominations ?? (_Nominations = new List<Nomination>()); } }
		public Interview Interview { set { _Interview = value; } get { return _Interview ?? (_Interview = new Interview()); } }

		#endregion

		public NominationProcess()
			: base()
		{
		}

		public NominationProcess(CommonLayer.Data.Model.Nomination.NominationProcess nominationProcess, string userSoid, string userName) : base(nominationProcess)
		{
			if (nominationProcess == null)
				return;
			if (nominationProcess.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(nominationProcess.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Year = nominationProcess.Year;
			NominationStartOn = nominationProcess.NominationStartOn;
			NominationStartDate = nominationProcess.NominationStartDate;
			NominationEndOn = nominationProcess.NominationEndOn;
			NominationEndDate = nominationProcess.NominationEndDate;
			ApplicationStartOn = nominationProcess.ApplicationStartOn;
			ApplicationStartDate = nominationProcess.ApplicationStartDate;
			ApplicationEndOn = nominationProcess.ApplicationEndOn;
			ApplicationEndDate = nominationProcess.ApplicationEndDate;
			SelectionPkgDueOn = nominationProcess.SelectionPkgDueOn;
			SelectionPkgDueDate = nominationProcess.SelectionPkgDueDate;
			SelectionMtgOn = nominationProcess.SelectionMtgOn;
			SelectionMtgDate = nominationProcess.SelectionMtgDate;
			InterviewPkgDueOn = nominationProcess.InterviewPkgDueOn;
			InterviewPkgDueDate = nominationProcess.InterviewPkgDueDate;
			InvitationsDueOn = nominationProcess.InvitationsDueOn;
			InvitationsDueDate = nominationProcess.InvitationsDueDate;
			InterviewOn = nominationProcess.InterviewOn;
			InterviewDate = nominationProcess.InterviewDate;
			DecisionMtgOn = nominationProcess.DecisionMtgOn;
			DecisionMtgDate = nominationProcess.DecisionMtgDate;
			NotificationDueOn = nominationProcess.NotificationDueOn;
			NotificationDueDate = nominationProcess.NotificationDueDate;
			foreach (var nomination in nominationProcess.Nominations)
				Nominations.Add(new Nomination(nomination, userSoid, userName));
			Interview = new Interview(nominationProcess.Interview, userSoid, userName);

		}

		public CommonLayer.Data.Model.Nomination.NominationProcess ToModel()
		{
			var nominationProcess = new CommonLayer.Data.Model.Nomination.NominationProcess();
			nominationProcess.Soid = Id.ToString();
			foreach (var update in Updates)
				nominationProcess.Updates.Add(update.ToModel());
			nominationProcess.CreatedAt = CreatedAt;
			nominationProcess.CreatedBy = CreatedBy;
			nominationProcess.CreatedID = CreatedID;
			nominationProcess.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				nominationProcess.Modifications.Add(update.ToModel());
			nominationProcess.Year = Year;
			nominationProcess.NominationStartOn = NominationStartOn;
			nominationProcess.NominationStartDate = NominationStartDate;
			nominationProcess.NominationEndOn = NominationEndOn;
			nominationProcess.NominationEndDate = NominationEndDate;
			nominationProcess.ApplicationStartOn = ApplicationStartOn;
			nominationProcess.ApplicationStartDate = ApplicationStartDate;
			nominationProcess.ApplicationEndOn = ApplicationEndOn;
			nominationProcess.ApplicationEndDate = ApplicationEndDate;
			nominationProcess.SelectionPkgDueOn = SelectionPkgDueOn;
			nominationProcess.SelectionPkgDueDate = SelectionPkgDueDate;
			nominationProcess.SelectionMtgOn = SelectionMtgOn;
			nominationProcess.SelectionMtgDate = SelectionMtgDate;
			nominationProcess.InterviewPkgDueOn = InterviewPkgDueOn;
			nominationProcess.InterviewPkgDueDate = InterviewPkgDueDate;
			nominationProcess.InvitationsDueOn = InvitationsDueOn;
			nominationProcess.InvitationsDueDate = InvitationsDueDate;
			nominationProcess.InterviewOn = InterviewOn;
			nominationProcess.InterviewDate = InterviewDate;
			nominationProcess.DecisionMtgOn = DecisionMtgOn;
			nominationProcess.DecisionMtgDate = DecisionMtgDate;
			nominationProcess.NotificationDueOn = NotificationDueOn;
			nominationProcess.NotificationDueDate = NotificationDueDate;
			foreach (var nomination in Nominations)
				nominationProcess.Nominations.Add(nomination.ToModel());
			nominationProcess.Interview = Interview.ToModel();

			return nominationProcess;
		}
	}
}
