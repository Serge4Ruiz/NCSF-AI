using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class ApplicationParents : Model
	{
		public string ParentMaritalStatus { set; get; }
		public string FatherRelationship { set; get; }
		public string FatherName { set; get; }
		public string FatherBirthPlace { set; get; }
		public bool FatherIsUS { set; get; }
		public string FatherCitizenship { set; get; }
		public string FatherAddrStreet { set; get; }
		public string FatherAddrCity { set; get; }
		public string FatherAddrState { set; get; }
		public string FatherAddrZip { set; get; }
		public string FatherPhoneNumber { set; get; }
		public string FatherProfession { set; get; }
		public float FatherAGI { set; get; }
		public bool FatherSupports { set; get; }
		public string FatherSupportFlag { set; get; }
		public float FatherSupportAmount { set; get; }
		public string MotherRelationship { set; get; }
		public string MotherName { set; get; }
		public string MotherBirthPlace { set; get; }
		public bool MotherIsUS { set; get; }
		public string MotherCitizenship { set; get; }
		public string MotherAddrStreet { set; get; }
		public string MotherAddrCity { set; get; }
		public string MotherAddrState { set; get; }
		public string MotherAddrZip { set; get; }
		public string MotherPhoneNumber { set; get; }
		public string MotherProfession { set; get; }
		public float MotherAGI { set; get; }
		public bool MotherSupports { set; get; }
		public string MotherSupportFlag { set; get; }
		public float MotherSupportAmount { set; get; }
		public float JointAGI { set; get; }
		public float MoIncWelfare { set; get; }
		public float MoIncAFDC { set; get; }
		public float MoIncPension { set; get; }
		public float MoIncInvestments { set; get; }
		public float MoIncWorkerComp { set; get; }
		public float MoIncChildSupport { set; get; }
		public float MoIncOther { set; get; }
		public string MoInOtherDetail { set; get; }
		public string HomeStatus { set; get; }
		public string RentOrOwn { set; get; }
		public float HomeValue { set; get; }
		public float Mortgage { set; get; }
		public float YearlyContribution { set; get; }
		public string NeedComment { set; get; }
		public bool FatherSigned { set; get; }
		public string FatherSignFlag { set; get; }
		public string FatherSignedName { set; get; }
		public string FatherSignDate { set; get; }
		public DateTime? FatherDate { set; get; }
		public bool MotherSigned { set; get; }
		public string MotherSignFlag { set; get; }
		public string MotherSignedName { set; get; }
		public string MotherSignDate { set; get; }
		public DateTime? MotherDate { set; get; }


		public ApplicationParents() { }

		public ApplicationParents(Data.Model.Nomination.ApplicationParents applicationParents)
		{
			Soid = applicationParents.Soid;
			CreatedOn = applicationParents.CreatedOn;
			CreatedBy = applicationParents.CreatedBy;
			CreatedID = applicationParents.CreatedID;
			CreatedAt = applicationParents.CreatedAt;
			ParentMaritalStatus = applicationParents.ParentMaritalStatus;
			FatherRelationship = applicationParents.FatherRelationship;
			FatherName = applicationParents.FatherName;
			FatherBirthPlace = applicationParents.FatherBirthPlace;
			FatherIsUS = applicationParents.FatherIsUS;
			FatherCitizenship = applicationParents.FatherCitizenship;
			FatherAddrStreet = applicationParents.FatherAddrStreet;
			FatherAddrCity = applicationParents.FatherAddrCity;
			FatherAddrState = applicationParents.FatherAddrState;
			FatherAddrZip = applicationParents.FatherAddrZip;
			FatherPhoneNumber = applicationParents.FatherPhoneNumber;
			FatherProfession = applicationParents.FatherProfession;
			FatherAGI = applicationParents.FatherAGI;
			FatherSupports = applicationParents.FatherSupports;
			FatherSupportFlag = applicationParents.FatherSupportFlag;
			FatherSupportAmount = applicationParents.FatherSupportAmount;
			MotherRelationship = applicationParents.MotherRelationship;
			MotherName = applicationParents.MotherName;
			MotherBirthPlace = applicationParents.MotherBirthPlace;
			MotherIsUS = applicationParents.MotherIsUS;
			MotherCitizenship = applicationParents.MotherCitizenship;
			MotherAddrStreet = applicationParents.MotherAddrStreet;
			MotherAddrCity = applicationParents.MotherAddrCity;
			MotherAddrState = applicationParents.MotherAddrState;
			MotherAddrZip = applicationParents.MotherAddrZip;
			MotherPhoneNumber = applicationParents.MotherPhoneNumber;
			MotherProfession = applicationParents.MotherProfession;
			MotherAGI = applicationParents.MotherAGI;
			MotherSupports = applicationParents.MotherSupports;
			MotherSupportFlag = applicationParents.MotherSupportFlag;
			MotherSupportAmount = applicationParents.MotherSupportAmount;
			JointAGI = applicationParents.JointAGI;
			MoIncWelfare = applicationParents.MoIncWelfare;
			MoIncAFDC = applicationParents.MoIncAFDC;
			MoIncPension = applicationParents.MoIncPension;
			MoIncInvestments = applicationParents.MoIncInvestments;
			MoIncWorkerComp = applicationParents.MoIncWorkerComp;
			MoIncChildSupport = applicationParents.MoIncChildSupport;
			MoIncOther = applicationParents.MoIncOther;
			MoInOtherDetail = applicationParents.MoInOtherDetail;
			HomeStatus = applicationParents.HomeStatus;
			RentOrOwn = applicationParents.RentOrOwn;
			HomeValue = applicationParents.HomeValue;
			Mortgage = applicationParents.Mortgage;
			YearlyContribution = applicationParents.YearlyContribution;
			NeedComment = applicationParents.NeedComment;
			FatherSigned = applicationParents.FatherSigned;
			FatherSignFlag = applicationParents.FatherSignFlag;
			FatherSignedName = applicationParents.FatherSignedName;
			FatherSignDate = applicationParents.FatherSignDate;
			FatherDate = applicationParents.FatherDate;
			MotherSigned = applicationParents.MotherSigned;
			MotherSignFlag = applicationParents.MotherSignFlag;
			MotherSignedName = applicationParents.MotherSignedName;
			MotherSignDate = applicationParents.MotherSignDate;
			MotherDate = applicationParents.MotherDate;

		}
	}
}
