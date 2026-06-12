using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Analytics
{
	public partial class AccountLogin : Model
	{
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public DateTime? LoggedInOn { set; get; }
		public string Browser { set; get; }
		public DateTime? LoggedOffOn { set; get; }

	}
}
