using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Admin
{
	public partial class TaskComment : Model
	{
		public string AuthorSoid { set; get; }
		public string AuthorName { set; get; }
		public string Content { set; get; }

	}
}
