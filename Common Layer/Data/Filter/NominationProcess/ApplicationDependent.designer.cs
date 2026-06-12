using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class ApplicationDependent : Model
	{
		public string FullName { set; get; }
		public string Relationship { set; get; }
		public int? BirthYear { set; get; }
		public float? Parent1Degree { set; get; }
		public float? Parent2Degree { set; get; }
		public string Comment { set; get; }

	}
}
