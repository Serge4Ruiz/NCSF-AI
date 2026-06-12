using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class InterviewTeam : Model
	{
		public string InterviewSoid { set; get; }
		public int Order { set; get; }
		public string Name { set; get; }
		public string Color { set; get; }
		public int InterviewersCount { set; get; }


		public InterviewTeam() { }

		public InterviewTeam(Data.Model.NominationProcess.InterviewTeam interviewTeam)
		{
			Soid = interviewTeam.Soid;
			CreatedOn = interviewTeam.CreatedOn;
			CreatedBy = interviewTeam.CreatedBy;
			CreatedID = interviewTeam.CreatedID;
			CreatedAt = interviewTeam.CreatedAt;
			InterviewSoid = interviewTeam.InterviewSoid;
			Order = interviewTeam.Order;
			Name = interviewTeam.Name;
			Color = interviewTeam.Color;
			InterviewersCount = interviewTeam.Interviewers.Count();

		}
	}
}
