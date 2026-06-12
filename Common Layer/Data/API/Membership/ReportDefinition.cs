using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public class ReportDefinition
	{
		public Dictionary<string, string> Criteria { set; get; } = new Dictionary<string, string>();
		public List<string> FieldNames { set; get; } = new List<string>();
	}
}
