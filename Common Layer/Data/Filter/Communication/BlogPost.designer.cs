using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class BlogPost : Model
	{
		public bool? Active { set; get; }
		public string Author { set; get; }
		public DateTime? PublishOn { set; get; }
		public string Subject { set; get; }
		public string Synopsis { set; get; }
		public string Body { set; get; }
		public string Tags { set; get; }
		public string Category { set; get; }

	}
}
