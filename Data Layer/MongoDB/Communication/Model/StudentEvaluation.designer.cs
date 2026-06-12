using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication.Model
{
	[BsonIgnoreExtraElements]
	public partial class StudentEvaluation : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string DocumentSoid { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public bool Communication { set; get; }
		public string CommunicationNotes { set; get; }
		public bool Achievements { set; get; }
		public string AchievementsNotes { set; get; }
		public string LeadershipRoles { set; get; }
		public string WorkRoles { set; get; }
		public string Renewal { set; get; }
		public string RenewalNote { set; get; }
		public bool NextYearAdvisor { set; get; }

		#endregion

		public StudentEvaluation()
			: base()
		{
		}

		public StudentEvaluation(CommonLayer.Data.Model.Communication.StudentEvaluation studentEvaluation, string userSoid, string userName) : base(studentEvaluation)
		{
			if (studentEvaluation == null)
				return;
			if (studentEvaluation.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(studentEvaluation.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			DocumentSoid = studentEvaluation.DocumentSoid;
			AdvisorSoid = studentEvaluation.AdvisorSoid;
			AdvisorName = studentEvaluation.AdvisorName;
			StudentSoid = studentEvaluation.StudentSoid;
			StudentName = studentEvaluation.StudentName;
			Communication = studentEvaluation.Communication;
			CommunicationNotes = studentEvaluation.CommunicationNotes;
			Achievements = studentEvaluation.Achievements;
			AchievementsNotes = studentEvaluation.AchievementsNotes;
			LeadershipRoles = studentEvaluation.LeadershipRoles;
			WorkRoles = studentEvaluation.WorkRoles;
			Renewal = studentEvaluation.Renewal;
			RenewalNote = studentEvaluation.RenewalNote;
			NextYearAdvisor = studentEvaluation.NextYearAdvisor;

		}

		public CommonLayer.Data.Model.Communication.StudentEvaluation ToModel()
		{
			var studentEvaluation = new CommonLayer.Data.Model.Communication.StudentEvaluation();
			studentEvaluation.Soid = Id.ToString();
			foreach (var update in Updates)
				studentEvaluation.Updates.Add(update.ToModel());
			studentEvaluation.CreatedAt = CreatedAt;
			studentEvaluation.CreatedBy = CreatedBy;
			studentEvaluation.CreatedID = CreatedID;
			studentEvaluation.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				studentEvaluation.Modifications.Add(update.ToModel());
			studentEvaluation.DocumentSoid = DocumentSoid;
			studentEvaluation.AdvisorSoid = AdvisorSoid;
			studentEvaluation.AdvisorName = AdvisorName;
			studentEvaluation.StudentSoid = StudentSoid;
			studentEvaluation.StudentName = StudentName;
			studentEvaluation.Communication = Communication;
			studentEvaluation.CommunicationNotes = CommunicationNotes;
			studentEvaluation.Achievements = Achievements;
			studentEvaluation.AchievementsNotes = AchievementsNotes;
			studentEvaluation.LeadershipRoles = LeadershipRoles;
			studentEvaluation.WorkRoles = WorkRoles;
			studentEvaluation.Renewal = Renewal;
			studentEvaluation.RenewalNote = RenewalNote;
			studentEvaluation.NextYearAdvisor = NextYearAdvisor;

			return studentEvaluation;
		}
	}
}
