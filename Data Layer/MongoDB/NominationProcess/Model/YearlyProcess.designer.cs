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
	public partial class YearlyProcess : BaseDocument
	{
		#region Variables
		private Interview _Interview;

		#endregion

		#region Properties
		public int Year { set; get; }
		public string NominationStartDate { set; get; }
		public string NominationEndDate { set; get; }
		public string ApplicationStartDate { set; get; }
		public string ApplicationEndDate { set; get; }
		public string SelectionPkgDueDate { set; get; }
		public string SelectionMtgDate { set; get; }
		public string InterviewPkgDueDate { set; get; }
		public string InvitationsDueDate { set; get; }
		public string InterviewDate { set; get; }
		public string DecisionMtgDate { set; get; }
		public string NotificationDueDate { set; get; }
		public Interview Interview { set { _Interview = value; } get { return _Interview ?? (_Interview = new Interview()); } }

		#endregion

		public YearlyProcess()
			: base()
		{
		}

		public YearlyProcess(CommonLayer.Data.Model.NominationProcess.YearlyProcess yearlyProcess, string userSoid, string userName) : base(yearlyProcess)
		{
			if (yearlyProcess == null)
				return;
			if (yearlyProcess.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(yearlyProcess.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Year = yearlyProcess.Year;
			NominationStartDate = yearlyProcess.NominationStartDate;
			NominationEndDate = yearlyProcess.NominationEndDate;
			ApplicationStartDate = yearlyProcess.ApplicationStartDate;
			ApplicationEndDate = yearlyProcess.ApplicationEndDate;
			SelectionPkgDueDate = yearlyProcess.SelectionPkgDueDate;
			SelectionMtgDate = yearlyProcess.SelectionMtgDate;
			InterviewPkgDueDate = yearlyProcess.InterviewPkgDueDate;
			InvitationsDueDate = yearlyProcess.InvitationsDueDate;
			InterviewDate = yearlyProcess.InterviewDate;
			DecisionMtgDate = yearlyProcess.DecisionMtgDate;
			NotificationDueDate = yearlyProcess.NotificationDueDate;
			Interview = new Interview(yearlyProcess.Interview, userSoid, userName);

		}

		public CommonLayer.Data.Model.NominationProcess.YearlyProcess ToModel()
		{
			var yearlyProcess = new CommonLayer.Data.Model.NominationProcess.YearlyProcess();
			yearlyProcess.Soid = Id.ToString();
			foreach (var update in Updates)
				yearlyProcess.Updates.Add(update.ToModel());
			yearlyProcess.CreatedAt = CreatedAt;
			yearlyProcess.CreatedBy = CreatedBy;
			yearlyProcess.CreatedID = CreatedID;
			yearlyProcess.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				yearlyProcess.Modifications.Add(update.ToModel());
			yearlyProcess.Year = Year;
			yearlyProcess.NominationStartDate = NominationStartDate;
			yearlyProcess.NominationEndDate = NominationEndDate;
			yearlyProcess.ApplicationStartDate = ApplicationStartDate;
			yearlyProcess.ApplicationEndDate = ApplicationEndDate;
			yearlyProcess.SelectionPkgDueDate = SelectionPkgDueDate;
			yearlyProcess.SelectionMtgDate = SelectionMtgDate;
			yearlyProcess.InterviewPkgDueDate = InterviewPkgDueDate;
			yearlyProcess.InvitationsDueDate = InvitationsDueDate;
			yearlyProcess.InterviewDate = InterviewDate;
			yearlyProcess.DecisionMtgDate = DecisionMtgDate;
			yearlyProcess.NotificationDueDate = NotificationDueDate;
			yearlyProcess.Interview = Interview.ToModel();

			return yearlyProcess;
		}
	}
}
