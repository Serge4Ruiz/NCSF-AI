using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public class TeamMembers
	{
			public string TeamSoid { set; get; }
			public List<string> MemberSoidList { set; get; } = new List<string>();
	}
}
