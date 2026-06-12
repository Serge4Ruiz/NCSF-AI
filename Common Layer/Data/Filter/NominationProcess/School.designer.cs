using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.NominationProcess
{
	public partial class School : Model
	{
		public string Name { set; get; }
		public string District { set; get; }
		public string Contact { set; get; }
		public Guid? AccessCode { set; get; }
		public string Username { set; get; }
		public string Password { set; get; }
		public string Notes { set; get; }
		public bool? Active { set; get; }
		public bool? Verified { set; get; }

	}
}
