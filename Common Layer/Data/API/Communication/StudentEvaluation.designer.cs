using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class StudentEvaluation : Model
	{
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


		public StudentEvaluation() { }

		public StudentEvaluation(Data.Model.Communication.StudentEvaluation studentEvaluation)
		{
			Soid = studentEvaluation.Soid;
			CreatedOn = studentEvaluation.CreatedOn;
			CreatedBy = studentEvaluation.CreatedBy;
			CreatedID = studentEvaluation.CreatedID;
			CreatedAt = studentEvaluation.CreatedAt;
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
	}
}
