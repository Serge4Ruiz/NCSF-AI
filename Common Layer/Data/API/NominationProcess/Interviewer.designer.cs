using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class Interviewer : Model
	{
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public bool IsTrustee { set; get; }
		public bool IsAdvisor { set; get; }
		public string InterviewTeamSoid { set; get; }
		public string Meal { set; get; }
		public string Notes { set; get; }


		public Interviewer() { }

		public Interviewer(Data.Model.NominationProcess.Interviewer interviewer)
		{
			Soid = interviewer.Soid;
			CreatedOn = interviewer.CreatedOn;
			CreatedBy = interviewer.CreatedBy;
			CreatedID = interviewer.CreatedID;
			CreatedAt = interviewer.CreatedAt;
			MemberSoid = interviewer.MemberSoid;
			MemberName = interviewer.MemberName;
			IsTrustee = interviewer.IsTrustee;
			IsAdvisor = interviewer.IsAdvisor;
			InterviewTeamSoid = interviewer.InterviewTeamSoid;
			Meal = interviewer.Meal;
			Notes = interviewer.Notes;

		}
	}
}
