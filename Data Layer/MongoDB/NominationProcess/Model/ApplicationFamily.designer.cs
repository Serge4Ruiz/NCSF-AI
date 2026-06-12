using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess.Model
{
	[BsonIgnoreExtraElements]
	public partial class ApplicationFamily : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string ParentMaritalStatus { set; get; }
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

		#endregion

		public ApplicationFamily()
			: base()
		{
		}

		public ApplicationFamily(CommonLayer.Data.Model.NominationProcess.ApplicationFamily applicationFamily, string userSoid, string userName) : base(applicationFamily)
		{
			if (applicationFamily == null)
				return;
			if (applicationFamily.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(applicationFamily.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			ParentMaritalStatus = applicationFamily.ParentMaritalStatus;
			JointAGI = applicationFamily.JointAGI;
			MoIncWelfare = applicationFamily.MoIncWelfare;
			MoIncAFDC = applicationFamily.MoIncAFDC;
			MoIncPension = applicationFamily.MoIncPension;
			MoIncInvestments = applicationFamily.MoIncInvestments;
			MoIncWorkerComp = applicationFamily.MoIncWorkerComp;
			MoIncChildSupport = applicationFamily.MoIncChildSupport;
			MoIncOther = applicationFamily.MoIncOther;
			MoInOtherDetail = applicationFamily.MoInOtherDetail;
			HomeStatus = applicationFamily.HomeStatus;
			RentOrOwn = applicationFamily.RentOrOwn;
			HomeValue = applicationFamily.HomeValue;
			Mortgage = applicationFamily.Mortgage;
			YearlyContribution = applicationFamily.YearlyContribution;
			NeedComment = applicationFamily.NeedComment;

		}

		public CommonLayer.Data.Model.NominationProcess.ApplicationFamily ToModel()
		{
			var applicationFamily = new CommonLayer.Data.Model.NominationProcess.ApplicationFamily();
			applicationFamily.Soid = Id.ToString();
			foreach (var update in Updates)
				applicationFamily.Updates.Add(update.ToModel());
			applicationFamily.CreatedAt = CreatedAt;
			applicationFamily.CreatedBy = CreatedBy;
			applicationFamily.CreatedID = CreatedID;
			applicationFamily.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				applicationFamily.Modifications.Add(update.ToModel());
			applicationFamily.ParentMaritalStatus = ParentMaritalStatus;
			applicationFamily.JointAGI = JointAGI;
			applicationFamily.MoIncWelfare = MoIncWelfare;
			applicationFamily.MoIncAFDC = MoIncAFDC;
			applicationFamily.MoIncPension = MoIncPension;
			applicationFamily.MoIncInvestments = MoIncInvestments;
			applicationFamily.MoIncWorkerComp = MoIncWorkerComp;
			applicationFamily.MoIncChildSupport = MoIncChildSupport;
			applicationFamily.MoIncOther = MoIncOther;
			applicationFamily.MoInOtherDetail = MoInOtherDetail;
			applicationFamily.HomeStatus = HomeStatus;
			applicationFamily.RentOrOwn = RentOrOwn;
			applicationFamily.HomeValue = HomeValue;
			applicationFamily.Mortgage = Mortgage;
			applicationFamily.YearlyContribution = YearlyContribution;
			applicationFamily.NeedComment = NeedComment;

			return applicationFamily;
		}
	}
}
