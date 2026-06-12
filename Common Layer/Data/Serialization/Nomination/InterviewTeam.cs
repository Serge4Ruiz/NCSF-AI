using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Serialization.Nomination
{
	public partial class InterviewTeam : Model
	{
		public string InterviewSoid { set; get; }
		public int Order { set; get; }
		public string Name { set; get; }
		public string Color { set; get; }
		public int InterviewersCount { set; get; }


		public InterviewTeam() { }

		public InterviewTeam(Data.Model.Nomination.InterviewTeam interviewTeam)
		{
			Soid = interviewTeam.Soid;
			CreatedOn = interviewTeam.CreatedOn;
			InterviewSoid = interviewTeam.InterviewSoid;
			Order = interviewTeam.Order;
			Name = interviewTeam.Name;
			Color = interviewTeam.Color;
			InterviewersCount = interviewTeam.Interviewers.Count();

		}
	}
}
