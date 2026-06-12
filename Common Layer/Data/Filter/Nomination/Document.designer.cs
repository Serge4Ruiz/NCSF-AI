using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Nomination
{
	public partial class Document : Model
	{
		public string DocumentType { set; get; }
		public string FileName { set; get; }
		public string Extension { set; get; }
		public string FileType { set; get; }
		public long? Length { set; get; }
		public string MimeType { set; get; }
		public string Reference { set; get; }
		public string DeletedOn { set; get; }
		public string DeleteID { set; get; }
		public string DeletedBy { set; get; }

	}
}
