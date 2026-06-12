using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Admin
{
	public partial class TaskAttachment : Model
	{
		public string FileName { set; get; }
		public int? Size { set; get; }
		public Guid? Reference { set; get; }
		public string PostedBySoid { set; get; }
		public string PostedByName { set; get; }

	}
}
