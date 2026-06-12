using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.NominationProcess
{
	public partial class ApplicationFamily : Model, IModel
	{
		public const string FIELD_PARENTMARITALSTATUS = "ParentMaritalStatus";
		public const string FIELD_JOINTAGI = "JointAGI";
		public const string FIELD_MOINCWELFARE = "MoIncWelfare";
		public const string FIELD_MOINCAFDC = "MoIncAFDC";
		public const string FIELD_MOINCPENSION = "MoIncPension";
		public const string FIELD_MOINCINVESTMENTS = "MoIncInvestments";
		public const string FIELD_MOINCWORKERCOMP = "MoIncWorkerComp";
		public const string FIELD_MOINCCHILDSUPPORT = "MoIncChildSupport";
		public const string FIELD_MOINCOTHER = "MoIncOther";
		public const string FIELD_MOINOTHERDETAIL = "MoInOtherDetail";
		public const string FIELD_HOMESTATUS = "HomeStatus";
		public const string FIELD_RENTOROWN = "RentOrOwn";
		public const string FIELD_HOMEVALUE = "HomeValue";
		public const string FIELD_MORTGAGE = "Mortgage";
		public const string FIELD_YEARLYCONTRIBUTION = "YearlyContribution";
		public const string FIELD_NEEDCOMMENT = "NeedComment";


		public enum Fields
		{
			ParentMaritalStatus,
			JointAGI,
			MoIncWelfare,
			MoIncAFDC,
			MoIncPension,
			MoIncInvestments,
			MoIncWorkerComp,
			MoIncChildSupport,
			MoIncOther,
			MoInOtherDetail,
			HomeStatus,
			RentOrOwn,
			HomeValue,
			Mortgage,
			YearlyContribution,
			NeedComment,

		}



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


		public ApplicationFamily() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "ParentMaritalStatus": return ParentMaritalStatus;
				case "JointAGI": return JointAGI;
				case "MoIncWelfare": return MoIncWelfare;
				case "MoIncAFDC": return MoIncAFDC;
				case "MoIncPension": return MoIncPension;
				case "MoIncInvestments": return MoIncInvestments;
				case "MoIncWorkerComp": return MoIncWorkerComp;
				case "MoIncChildSupport": return MoIncChildSupport;
				case "MoIncOther": return MoIncOther;
				case "MoInOtherDetail": return MoInOtherDetail;
				case "HomeStatus": return HomeStatus;
				case "RentOrOwn": return RentOrOwn;
				case "HomeValue": return HomeValue;
				case "Mortgage": return Mortgage;
				case "YearlyContribution": return YearlyContribution;
				case "NeedComment": return NeedComment;

			}
			return base.GetValue(fieldName);
		}

		public override CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string fieldName, string data)
		{
			var updateResult = base.Update(userName, userSoid, fieldName, data);
			if (!updateResult.Changed)
			{
				_userName = userName;
				_userSoid = userSoid;
				_fieldName = fieldName;
				_data = data;
				_display = data;
				var value = GetValue(_fieldName);
				_value = value == null ? null : value.ToString();
				TransformData();
				switch (fieldName)
				{
					case "ParentMaritalStatus": _changed = ParentMaritalStatus != _data; ParentMaritalStatus = _data; break;
					case "JointAGI": float fJointAGI = 0f; if (float.TryParse(_data, out fJointAGI)) { _changed = JointAGI != fJointAGI; JointAGI = fJointAGI; }; break;
					case "MoIncWelfare": float fMoIncWelfare = 0f; if (float.TryParse(_data, out fMoIncWelfare)) { _changed = MoIncWelfare != fMoIncWelfare; MoIncWelfare = fMoIncWelfare; }; break;
					case "MoIncAFDC": float fMoIncAFDC = 0f; if (float.TryParse(_data, out fMoIncAFDC)) { _changed = MoIncAFDC != fMoIncAFDC; MoIncAFDC = fMoIncAFDC; }; break;
					case "MoIncPension": float fMoIncPension = 0f; if (float.TryParse(_data, out fMoIncPension)) { _changed = MoIncPension != fMoIncPension; MoIncPension = fMoIncPension; }; break;
					case "MoIncInvestments": float fMoIncInvestments = 0f; if (float.TryParse(_data, out fMoIncInvestments)) { _changed = MoIncInvestments != fMoIncInvestments; MoIncInvestments = fMoIncInvestments; }; break;
					case "MoIncWorkerComp": float fMoIncWorkerComp = 0f; if (float.TryParse(_data, out fMoIncWorkerComp)) { _changed = MoIncWorkerComp != fMoIncWorkerComp; MoIncWorkerComp = fMoIncWorkerComp; }; break;
					case "MoIncChildSupport": float fMoIncChildSupport = 0f; if (float.TryParse(_data, out fMoIncChildSupport)) { _changed = MoIncChildSupport != fMoIncChildSupport; MoIncChildSupport = fMoIncChildSupport; }; break;
					case "MoIncOther": float fMoIncOther = 0f; if (float.TryParse(_data, out fMoIncOther)) { _changed = MoIncOther != fMoIncOther; MoIncOther = fMoIncOther; }; break;
					case "MoInOtherDetail": _changed = MoInOtherDetail != _data; MoInOtherDetail = _data; break;
					case "HomeStatus": _changed = HomeStatus != _data; HomeStatus = _data; break;
					case "RentOrOwn": _changed = RentOrOwn != _data; RentOrOwn = _data; break;
					case "HomeValue": float fHomeValue = 0f; if (float.TryParse(_data, out fHomeValue)) { _changed = HomeValue != fHomeValue; HomeValue = fHomeValue; }; break;
					case "Mortgage": float fMortgage = 0f; if (float.TryParse(_data, out fMortgage)) { _changed = Mortgage != fMortgage; Mortgage = fMortgage; }; break;
					case "YearlyContribution": float fYearlyContribution = 0f; if (float.TryParse(_data, out fYearlyContribution)) { _changed = YearlyContribution != fYearlyContribution; YearlyContribution = fYearlyContribution; }; break;
					case "NeedComment": _changed = NeedComment != _data; NeedComment = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 21;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("ParentMaritalStatus ".PadRight(fieldNameMaxWidth, '.') + " " + ParentMaritalStatus);
			sb.AppendLine("JointAGI ".PadRight(fieldNameMaxWidth, '.') + " " + JointAGI.ToString());
			sb.AppendLine("MoIncWelfare ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncWelfare.ToString());
			sb.AppendLine("MoIncAFDC ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncAFDC.ToString());
			sb.AppendLine("MoIncPension ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncPension.ToString());
			sb.AppendLine("MoIncInvestments ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncInvestments.ToString());
			sb.AppendLine("MoIncWorkerComp ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncWorkerComp.ToString());
			sb.AppendLine("MoIncChildSupport ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncChildSupport.ToString());
			sb.AppendLine("MoIncOther ".PadRight(fieldNameMaxWidth, '.') + " " + MoIncOther.ToString());
			sb.AppendLine("MoInOtherDetail ".PadRight(fieldNameMaxWidth, '.') + " " + MoInOtherDetail);
			sb.AppendLine("HomeStatus ".PadRight(fieldNameMaxWidth, '.') + " " + HomeStatus);
			sb.AppendLine("RentOrOwn ".PadRight(fieldNameMaxWidth, '.') + " " + RentOrOwn);
			sb.AppendLine("HomeValue ".PadRight(fieldNameMaxWidth, '.') + " " + HomeValue.ToString());
			sb.AppendLine("Mortgage ".PadRight(fieldNameMaxWidth, '.') + " " + Mortgage.ToString());
			sb.AppendLine("YearlyContribution ".PadRight(fieldNameMaxWidth, '.') + " " + YearlyContribution.ToString());
			sb.AppendLine("NeedComment ".PadRight(fieldNameMaxWidth, '.') + " " + NeedComment);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">ParentMaritalStatus [" + ParentMaritalStatus + "]< ");
			sb.Append(">JointAGI [" + JointAGI.ToString() + "]< ");
			sb.Append(">MoIncWelfare [" + MoIncWelfare.ToString() + "]< ");
			sb.Append(">MoIncAFDC [" + MoIncAFDC.ToString() + "]< ");
			sb.Append(">MoIncPension [" + MoIncPension.ToString() + "]< ");
			sb.Append(">MoIncInvestments [" + MoIncInvestments.ToString() + "]< ");
			sb.Append(">MoIncWorkerComp [" + MoIncWorkerComp.ToString() + "]< ");
			sb.Append(">MoIncChildSupport [" + MoIncChildSupport.ToString() + "]< ");
			sb.Append(">MoIncOther [" + MoIncOther.ToString() + "]< ");
			sb.Append(">MoInOtherDetail [" + MoInOtherDetail + "]< ");
			sb.Append(">HomeStatus [" + HomeStatus + "]< ");
			sb.Append(">RentOrOwn [" + RentOrOwn + "]< ");
			sb.Append(">HomeValue [" + HomeValue.ToString() + "]< ");
			sb.Append(">Mortgage [" + Mortgage.ToString() + "]< ");
			sb.Append(">YearlyContribution [" + YearlyContribution.ToString() + "]< ");
			sb.Append(">NeedComment [" + NeedComment + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
