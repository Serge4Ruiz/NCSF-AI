using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class ApplicationFamily : Model
	{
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


		public ApplicationFamily() { }

		public ApplicationFamily(Data.Model.NominationProcess.ApplicationFamily applicationFamily)
		{
			Soid = applicationFamily.Soid;
			CreatedOn = applicationFamily.CreatedOn;
			CreatedBy = applicationFamily.CreatedBy;
			CreatedID = applicationFamily.CreatedID;
			CreatedAt = applicationFamily.CreatedAt;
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
	}
}
