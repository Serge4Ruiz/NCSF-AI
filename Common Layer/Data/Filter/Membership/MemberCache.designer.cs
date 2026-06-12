using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class MemberCache : Model
	{
		public string Type { set; get; }
		public string NameFull { set; get; }
		public string AdvisorName { set; get; }
		public string Foundation { set; get; }
		public string BanquetAreaName { set; get; }
		public string University { set; get; }
		public string YearInCollege { set; get; }
		public DateTime? AwardedOn { set; get; }
		public bool? IsCandidate { set; get; }
		public bool? IsStudent { set; get; }
		public bool? IsGraduated { set; get; }
		public bool? IsAdvisor { set; get; }
		public bool? IsTrustee { set; get; }
		public bool? IsDonor { set; get; }
		public bool? IsStaff { set; get; }
		public bool? IsInactive { set; get; }
		public bool? OnProbation { set; get; }
		public bool? OnLeave { set; get; }

	}
}
