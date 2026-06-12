using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Nomination
{
	public partial class ApplicationField : Model
	{
		public string Section { set; get; }
		public int? Order { set; get; }
		public string Name { set; get; }
		public string DataType { set; get; }
		public int? Size { set; get; }
		public int? Width { set; get; }
		public bool? AllowNull { set; get; }
		public bool? Mandatory { set; get; }
		public string Label { set; get; }
		public string InputType { set; get; }
		public string Parameters { set; get; }
		public int? ConditionalOn { set; get; }
		public bool? Visible { set; get; }
		public bool? Admin { set; get; }
		public string Category1 { set; get; }
		public string Category2 { set; get; }
		public string StudentInfo { set; get; }
		public string Validation { set; get; }
		public string Instructions { set; get; }

	}
}
