using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Admin
{
	public partial class TaskHistory : Model
	{
		public string FieldName { set; get; }
		public string OldValue { set; get; }
		public string NewValue { set; get; }
		public string ChangeBySoid { set; get; }
		public string ChangeByName { set; get; }

	}
}
