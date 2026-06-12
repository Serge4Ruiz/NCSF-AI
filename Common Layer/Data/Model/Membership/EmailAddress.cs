using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public partial class EmailAddress
	{
		public string Full
		{
			get { return string.Format("[{0}] {1}", Name, Address); }
		}
	}
}
