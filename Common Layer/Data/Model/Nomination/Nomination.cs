using NCSF.Portal.CommonLayer.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class Nomination
	{
		public string NameFull
		{
			get
			{
				string name = NameFirst;
				if (!NameMiddle.IsNullOrEmpty())
					name += " " + NameMiddle;
				if (!NameLast.IsNullOrEmpty())
					name += " " + NameLast;
				return name;
			}
		}

		public string Address
		{
			get
			{
				string address = AddrStreet;
				if (!AddrLine2.IsNullOrEmpty())
					address += ", " + AddrLine2;
				address += " - " + AddrCity + ", CA " + AddrZip;
				return address;
			}
		}

		public string Status
		{
			get
			{
				if (SubmittedOn.HasValue)
				{
					if (CompletedOn.HasValue)
						return "Nomination Accepted";
					else
						return "Nomination Submitted (not verified)";
				}
				else
					return "In Progress (incomplete)";
			}
		}

		public string FullName
		{
			get
			{
				string firstName = (NameFirst ?? "").Trim();
				string lastName = (NameLast ?? "").Trim();
				string fullName = $"{firstName} {lastName}".Trim();
				return fullName;
			}
		}

		public bool IsComplete
		{
			get
			{
				if (!SubmittedOn.HasValue)
					return false;
				if (!CompletedOn.HasValue)
					return false;
				if (FullName.IsNullOrEmpty())
					return false;
				return true;
			}
		}
	}
}
