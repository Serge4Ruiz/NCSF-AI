using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public class MemberReportItem
	{
		#region Properties
		public string NameFull { set; get; }
		public string NameFirst { set; get; }
		public string NameLast { set; get; }
		public string Street { set; get; }
		public string Line2 { set; get; }
		public string City { set; get; }
		public string State { set; get; }
		public string ZipCode { set; get; }
		public string PhoneNumber { set; get; }
		public string EmailAddress { set; get; }
		public string DateOfBirth { set; get; }
		public string Type { set; get; }
		public string BanquetAreaName { set; get; }
		public string Foundation { set; get; }
		public string University { set; get; }
		public string Major { set; get; }
		public string YearInCollege { set; get; }
		public string AdvisorName { set; get; }
		public string Occupation { set; get; }
		public string Expertise { set; get; }
		public string Company { set; get; }
		public string HighSchool { set; get; }
		public string SpouseName { set; get; }
		public string CheckTotal { set; get; }
		public string GPA { set; get; }
		#endregion

		/// <summary>
		/// 
		/// </summary>
		/// <param name="member"></param>
		public MemberReportItem(Data.Model.Membership.Member member)
		{
			NameFull = member.NameFull;
			NameFirst = member.NameFirst;
			NameLast = member.NameLast;
			var address = member.PrimaryAddress;
			Street = address.Street;
			Line2 = address.Line2;
			City = address.City;
			State = address.State;
			ZipCode = address.ZipCode;
			PhoneNumber = member.PrimaryPhoneNumber;
			EmailAddress = member.PrimaryEmailAddress;
			DateOfBirth = member.DateOfBirth;
			Type = member.ComputedType();
			BanquetAreaName = member.BanquetAreaName;
			Foundation = member.Foundation;
			University = member.University;
			Major = member.Major;
			YearInCollege = member.YearInCollege;
			AdvisorName = member.AdvisorName;
			Occupation = member.Occupation;
			Expertise = member.Expertise;
			Company = member.Company;
			HighSchool = member.HighSchool;
			SpouseName = member.SpouseName;
			CheckTotal = member.CheckTotalToDate;
			GPA = member.GPA;
		}
	}
}
