using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class Interview
	{
		public string PricePerMile
		{
			get
			{
				if (MPG == 0) return "0.00";
				return string.Format("{0:0.00}", FuelPrice / MPG);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public List<InterviewerTeam> Interviewers()
		{
			List<InterviewerTeam> interviewerTeams = new List<InterviewerTeam>();
			foreach (var team in InterviewTeams)
			{
				foreach (var interviewer in team.Interviewers)
				{
					var interviewerTeam = new InterviewerTeam();
					interviewerTeam.MemberName = interviewer.MemberName;
					interviewerTeam.MemberSoid = interviewer.MemberSoid;
					interviewerTeam.TeamName = team.Name;
					interviewerTeam.TeamSoid = team.Soid;
					interviewerTeam.IsTrustee = interviewer.IsTrustee;
					interviewerTeam.IsAdvisor = interviewer.IsAdvisor;
					interviewerTeams.Add(interviewerTeam);
				}
			}
			return interviewerTeams;
		}
	}
}
