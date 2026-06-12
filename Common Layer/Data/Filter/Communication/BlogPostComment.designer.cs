using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class BlogPostComment : Model
	{
		public string AuthorName { set; get; }
		public string Content { set; get; }

	}
}
