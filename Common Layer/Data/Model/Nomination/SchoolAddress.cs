using NCSF.Portal.CommonLayer.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class SchoolAddress
	{
		public string FullAddressWithType
		{
			get
			{
				string address = "";
				if (!Type.IsNullOrEmpty())
					address = "[" + Type + "] ";
				address += Street;
				if (!Line2.IsNullOrEmpty())
					address += ", " + Line2;
				address += " - " + City + ", CA " + Zip;
				return address;
			}
		}
	}
}
