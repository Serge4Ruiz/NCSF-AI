using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class GraduateForm : Model
	{
		public string DocumentSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public bool? AddressChecked { set; get; }
		public string AwardsHonors { set; get; }
		public string Plans { set; get; }
		public bool? PotentialAdvisor { set; get; }
		public bool? Newsletter { set; get; }
		public string Notes { set; get; }
		public DateTime? CompletedOn { set; get; }
		public DateTime? ReceivedOn { set; get; }

	}
}
