using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination.Model
{
	[BsonIgnoreExtraElements]
	public partial class ApplicationParents : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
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

		#endregion

		public ApplicationParents()
			: base()
		{
		}

		public ApplicationParents(CommonLayer.Data.Model.Nomination.ApplicationParents applicationParents, string userSoid, string userName) : base(applicationParents)
		{
			if (applicationParents == null)
				return;
			if (applicationParents.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(applicationParents.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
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

		public CommonLayer.Data.Model.Nomination.ApplicationParents ToModel()
		{
			var applicationParents = new CommonLayer.Data.Model.Nomination.ApplicationParents();
			applicationParents.Soid = Id.ToString();
			foreach (var update in Updates)
				applicationParents.Updates.Add(update.ToModel());
			applicationParents.CreatedAt = CreatedAt;
			applicationParents.CreatedBy = CreatedBy;
			applicationParents.CreatedID = CreatedID;
			applicationParents.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				applicationParents.Modifications.Add(update.ToModel());
			applicationParents.ParentMaritalStatus = ParentMaritalStatus;
			applicationParents.FatherRelationship = FatherRelationship;
			applicationParents.FatherName = FatherName;
			applicationParents.FatherBirthPlace = FatherBirthPlace;
			applicationParents.FatherIsUS = FatherIsUS;
			applicationParents.FatherCitizenship = FatherCitizenship;
			applicationParents.FatherAddrStreet = FatherAddrStreet;
			applicationParents.FatherAddrCity = FatherAddrCity;
			applicationParents.FatherAddrState = FatherAddrState;
			applicationParents.FatherAddrZip = FatherAddrZip;
			applicationParents.FatherPhoneNumber = FatherPhoneNumber;
			applicationParents.FatherProfession = FatherProfession;
			applicationParents.FatherAGI = FatherAGI;
			applicationParents.FatherSupports = FatherSupports;
			applicationParents.FatherSupportFlag = FatherSupportFlag;
			applicationParents.FatherSupportAmount = FatherSupportAmount;
			applicationParents.MotherRelationship = MotherRelationship;
			applicationParents.MotherName = MotherName;
			applicationParents.MotherBirthPlace = MotherBirthPlace;
			applicationParents.MotherIsUS = MotherIsUS;
			applicationParents.MotherCitizenship = MotherCitizenship;
			applicationParents.MotherAddrStreet = MotherAddrStreet;
			applicationParents.MotherAddrCity = MotherAddrCity;
			applicationParents.MotherAddrState = MotherAddrState;
			applicationParents.MotherAddrZip = MotherAddrZip;
			applicationParents.MotherPhoneNumber = MotherPhoneNumber;
			applicationParents.MotherProfession = MotherProfession;
			applicationParents.MotherAGI = MotherAGI;
			applicationParents.MotherSupports = MotherSupports;
			applicationParents.MotherSupportFlag = MotherSupportFlag;
			applicationParents.MotherSupportAmount = MotherSupportAmount;
			applicationParents.JointAGI = JointAGI;
			applicationParents.MoIncWelfare = MoIncWelfare;
			applicationParents.MoIncAFDC = MoIncAFDC;
			applicationParents.MoIncPension = MoIncPension;
			applicationParents.MoIncInvestments = MoIncInvestments;
			applicationParents.MoIncWorkerComp = MoIncWorkerComp;
			applicationParents.MoIncChildSupport = MoIncChildSupport;
			applicationParents.MoIncOther = MoIncOther;
			applicationParents.MoInOtherDetail = MoInOtherDetail;
			applicationParents.HomeStatus = HomeStatus;
			applicationParents.RentOrOwn = RentOrOwn;
			applicationParents.HomeValue = HomeValue;
			applicationParents.Mortgage = Mortgage;
			applicationParents.YearlyContribution = YearlyContribution;
			applicationParents.NeedComment = NeedComment;
			applicationParents.FatherSigned = FatherSigned;
			applicationParents.FatherSignFlag = FatherSignFlag;
			applicationParents.FatherSignedName = FatherSignedName;
			applicationParents.FatherSignDate = FatherSignDate;
			applicationParents.FatherDate = FatherDate;
			applicationParents.MotherSigned = MotherSigned;
			applicationParents.MotherSignFlag = MotherSignFlag;
			applicationParents.MotherSignedName = MotherSignedName;
			applicationParents.MotherSignDate = MotherSignDate;
			applicationParents.MotherDate = MotherDate;

			return applicationParents;
		}
	}
}
