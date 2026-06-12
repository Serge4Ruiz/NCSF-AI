using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public class MemberChangesForUser
	{
		public string UserSoid { set; get; }
		public long TotalCount { set; get; }
		public int TotalUserCount { set; get; }
		public List<MemberChange> MemberChanges { set; get; }
	}
}
