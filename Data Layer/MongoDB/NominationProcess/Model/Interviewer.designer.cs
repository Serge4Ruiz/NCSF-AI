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
	public partial class Interviewer : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public bool IsTrustee { set; get; }
		public bool IsAdvisor { set; get; }
		public string InterviewTeamSoid { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }

		#endregion

		public Interviewer()
			: base()
		{
		}

		public Interviewer(CommonLayer.Data.Model.NominationProcess.Interviewer interviewer, string userSoid, string userName) : base(interviewer)
		{
			if (interviewer == null)
				return;
			if (interviewer.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(interviewer.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MemberSoid = interviewer.MemberSoid;
			MemberName = interviewer.MemberName;
			IsTrustee = interviewer.IsTrustee;
			IsAdvisor = interviewer.IsAdvisor;
			InterviewTeamSoid = interviewer.InterviewTeamSoid;
			Meal = interviewer.Meal;
			Notes = interviewer.Notes;

		}

		public CommonLayer.Data.Model.NominationProcess.Interviewer ToModel()
		{
			var interviewer = new CommonLayer.Data.Model.NominationProcess.Interviewer();
			interviewer.Soid = Id.ToString();
			foreach (var update in Updates)
				interviewer.Updates.Add(update.ToModel());
			interviewer.CreatedAt = CreatedAt;
			interviewer.CreatedBy = CreatedBy;
			interviewer.CreatedID = CreatedID;
			interviewer.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				interviewer.Modifications.Add(update.ToModel());
			interviewer.MemberSoid = MemberSoid;
			interviewer.MemberName = MemberName;
			interviewer.IsTrustee = IsTrustee;
			interviewer.IsAdvisor = IsAdvisor;
			interviewer.InterviewTeamSoid = InterviewTeamSoid;
			interviewer.Meal = Meal;
			interviewer.Notes = Notes;

			return interviewer;
		}
	}
}
