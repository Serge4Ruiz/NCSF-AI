using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Membership
{
	public partial class MemberChange : Model
	{
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public string ObjectName { set; get; }
		public string RecordSoid { set; get; }
		public string FieldName { set; get; }
		public string OldValue { set; get; }
		public string NewValue { set; get; }

	}
}
