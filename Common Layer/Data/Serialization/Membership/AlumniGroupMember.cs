using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Serialization.Membership
{
	public partial class AlumniGroupMember : Model
	{
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }


		public AlumniGroupMember() { }

		public AlumniGroupMember(Data.Model.Membership.AlumniGroupMember alumniGroupMember)
		{
			Soid = alumniGroupMember.Soid;
			CreatedOn = alumniGroupMember.CreatedOn;
			MemberSoid = alumniGroupMember.MemberSoid;
			MemberName = alumniGroupMember.MemberName;

		}
	}
}
