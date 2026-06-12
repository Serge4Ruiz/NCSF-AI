using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public class MemberChangePicture
	{
		public string Soid { set; get; }
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public string NewValue { set; get; }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="member"></param>
		public MemberChangePicture(Data.Model.Membership.MemberChange member)
		{
			Soid = member.Soid;
			MemberName = member.MemberName;
			MemberSoid = member.MemberSoid;
			NewValue = member.NewValue;
		}
	}
}
