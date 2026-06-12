using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class University : Model
	{
		public string Name { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZipCode { set; get; }
		public int Students { set; get; }
		public int Advisors { set; get; }


		public University() { }

		public University(Data.Model.Membership.University university)
		{
			Soid = university.Soid;
			CreatedOn = university.CreatedOn;
			CreatedBy = university.CreatedBy;
			CreatedID = university.CreatedID;
			CreatedAt = university.CreatedAt;
			Name = university.Name;
			AddrStreet = university.AddrStreet;
			AddrCity = university.AddrCity;
			AddrState = university.AddrState;
			AddrZipCode = university.AddrZipCode;
			Students = university.Students;
			Advisors = university.Advisors;

		}
	}
}
