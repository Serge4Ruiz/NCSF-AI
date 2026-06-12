using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public class InterviewerTeam
	{
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public string TeamName { set; get; }
		public string TeamSoid { set; get; }
		public bool IsTrustee { set; get; }
		public bool IsAdvisor { set; get; }
	}
}
