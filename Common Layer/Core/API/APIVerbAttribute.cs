using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Core
{
	public class APIVerbAttribute : Attribute
	{
		public string Verb { set; get; }
	}
}
