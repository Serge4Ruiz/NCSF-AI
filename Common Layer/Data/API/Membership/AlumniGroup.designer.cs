using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class AlumniGroup : Model
	{
		public int Year { set; get; }
		public int Order { set; get; }
		public string GroupName { set; get; }
		public int CheckCount { set; get; }
		public float CheckAmount { set; get; }
		public int MembersCount { set; get; }


		public AlumniGroup() { }

		public AlumniGroup(Data.Model.Membership.AlumniGroup alumniGroup)
		{
			Soid = alumniGroup.Soid;
			CreatedOn = alumniGroup.CreatedOn;
			CreatedBy = alumniGroup.CreatedBy;
			CreatedID = alumniGroup.CreatedID;
			CreatedAt = alumniGroup.CreatedAt;
			Year = alumniGroup.Year;
			Order = alumniGroup.Order;
			GroupName = alumniGroup.GroupName;
			CheckCount = alumniGroup.CheckCount;
			CheckAmount = alumniGroup.CheckAmount;
			MembersCount = alumniGroup.Members.Count();

		}
	}
}
