using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Nomination
{
	public partial class InterviewTeam : Model
	{
		public string InterviewSoid { set; get; }
		public int? Order { set; get; }
		public string Name { set; get; }
		public string Color { set; get; }

	}
}
