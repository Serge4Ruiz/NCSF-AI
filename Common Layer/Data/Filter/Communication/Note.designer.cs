using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class Note : Model
	{
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string AccountSoid { set; get; }
		public DateTime? TakenOn { set; get; }
		public string Content { set; get; }

	}
}
