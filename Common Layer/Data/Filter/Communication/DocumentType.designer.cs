using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Communication
{
	public partial class DocumentType : Model
	{
		public string Category { set; get; }
		public string DocumentName { set; get; }
		public string FileName { set; get; }
		public string Description { set; get; }
		public string Url { set; get; }
		public bool? FromCode { set; get; }
		public bool? ForStudent { set; get; }
		public bool? ForAdvisor { set; get; }
		public bool? ForTrustee { set; get; }
		public bool? ForGraduates { set; get; }
		public string Content { set; get; }
		public string ResponseControl { set; get; }

	}
}
