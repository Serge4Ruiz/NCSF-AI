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
	public partial class Nomination : Model, IModel
	{
		public const string FIELD_SCHOOLSOID = "SchoolSoid";
		public const string FIELD_SCHOOLNAME = "SchoolName";
		public const string FIELD_SUBMITTEDON = "SubmittedOn";
		public const string FIELD_DOCSSENTON = "DocsSentOn";
		public const string FIELD_COMPLETEDON = "CompletedOn";
		public const string FIELD_RECOMMENDEDBY = "RecommendedBy";
		public const string FIELD_COUNSELORPHONENUMBER = "CounselorPhoneNumber";
		public const string FIELD_COUNSELOREMAILADDRESS = "CounselorEmailAddress";
		public const string FIELD_SCHOOLTITLE = "SchoolTitle";
		public const string FIELD_MASONICSPONSOR = "MasonicSponsor";
		public const string FIELD_MASONNAME = "MasonName";
		public const string FIELD_MASONPHONENUMBER = "MasonPhoneNumber";
		public const string FIELD_MASONICLODGES = "MasonicLodges";
		public const string FIELD_MASONICTITLES = "MasonicTitles";
		public const string FIELD_MASONICTIE = "MasonicTie";


		public enum Fields
		{
			SchoolSoid,
			SchoolName,
			SubmittedOn,
			DocsSentOn,
			CompletedOn,
			RecommendedBy,
			CounselorPhoneNumber,
			CounselorEmailAddress,
			SchoolTitle,
			MasonicSponsor,
			MasonName,
			MasonPhoneNumber,
			MasonicLodges,
			MasonicTitles,
			MasonicTie,

		}



		public string SchoolSoid { set; get; }
		public string SchoolName { set; get; }
		public string SubmittedOn { set; get; }
		public string DocsSentOn { set; get; }
		public string CompletedOn { set; get; }
		public string RecommendedBy { set; get; }
		public string CounselorPhoneNumber { set; get; }
		public string CounselorEmailAddress { set; get; }
		public string SchoolTitle { set; get; }
		public string MasonicSponsor { set; get; }
		public string MasonName { set; get; }
		public string MasonPhoneNumber { set; get; }
		public string MasonicLodges { set; get; }
		public string MasonicTitles { set; get; }
		public string MasonicTie { set; get; }


		public Nomination() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "SchoolSoid": return SchoolSoid;
				case "SchoolName": return SchoolName;
				case "SubmittedOn": return SubmittedOn;
				case "DocsSentOn": return DocsSentOn;
				case "CompletedOn": return CompletedOn;
				case "RecommendedBy": return RecommendedBy;
				case "CounselorPhoneNumber": return CounselorPhoneNumber;
				case "CounselorEmailAddress": return CounselorEmailAddress;
				case "SchoolTitle": return SchoolTitle;
				case "MasonicSponsor": return MasonicSponsor;
				case "MasonName": return MasonName;
				case "MasonPhoneNumber": return MasonPhoneNumber;
				case "MasonicLodges": return MasonicLodges;
				case "MasonicTitles": return MasonicTitles;
				case "MasonicTie": return MasonicTie;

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
					case "SchoolSoid": _changed = SchoolSoid != _data; SchoolSoid = _data; break;
					case "SchoolName": _changed = SchoolName != _data; SchoolName = _data; break;
					case "SubmittedOn": _changed = SubmittedOn != _data; SubmittedOn = _data; break;
					case "DocsSentOn": _changed = DocsSentOn != _data; DocsSentOn = _data; break;
					case "CompletedOn": _changed = CompletedOn != _data; CompletedOn = _data; break;
					case "RecommendedBy": _changed = RecommendedBy != _data; RecommendedBy = _data; break;
					case "CounselorPhoneNumber": _changed = CounselorPhoneNumber != _data; CounselorPhoneNumber = _data; break;
					case "CounselorEmailAddress": _changed = CounselorEmailAddress != _data; CounselorEmailAddress = _data; break;
					case "SchoolTitle": _changed = SchoolTitle != _data; SchoolTitle = _data; break;
					case "MasonicSponsor": _changed = MasonicSponsor != _data; MasonicSponsor = _data; break;
					case "MasonName": _changed = MasonName != _data; MasonName = _data; break;
					case "MasonPhoneNumber": _changed = MasonPhoneNumber != _data; MasonPhoneNumber = _data; break;
					case "MasonicLodges": _changed = MasonicLodges != _data; MasonicLodges = _data; break;
					case "MasonicTitles": _changed = MasonicTitles != _data; MasonicTitles = _data; break;
					case "MasonicTie": _changed = MasonicTie != _data; MasonicTie = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 23;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("SchoolSoid ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolSoid);
			sb.AppendLine("SchoolName ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolName);
			sb.AppendLine("SubmittedOn ".PadRight(fieldNameMaxWidth, '.') + " " + SubmittedOn);
			sb.AppendLine("DocsSentOn ".PadRight(fieldNameMaxWidth, '.') + " " + DocsSentOn);
			sb.AppendLine("CompletedOn ".PadRight(fieldNameMaxWidth, '.') + " " + CompletedOn);
			sb.AppendLine("RecommendedBy ".PadRight(fieldNameMaxWidth, '.') + " " + RecommendedBy);
			sb.AppendLine("CounselorPhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + CounselorPhoneNumber);
			sb.AppendLine("CounselorEmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + CounselorEmailAddress);
			sb.AppendLine("SchoolTitle ".PadRight(fieldNameMaxWidth, '.') + " " + SchoolTitle);
			sb.AppendLine("MasonicSponsor ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicSponsor);
			sb.AppendLine("MasonName ".PadRight(fieldNameMaxWidth, '.') + " " + MasonName);
			sb.AppendLine("MasonPhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + MasonPhoneNumber);
			sb.AppendLine("MasonicLodges ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicLodges);
			sb.AppendLine("MasonicTitles ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicTitles);
			sb.AppendLine("MasonicTie ".PadRight(fieldNameMaxWidth, '.') + " " + MasonicTie);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">SchoolSoid [" + SchoolSoid + "]< ");
			sb.Append(">SchoolName [" + SchoolName + "]< ");
			sb.Append(">SubmittedOn [" + SubmittedOn + "]< ");
			sb.Append(">DocsSentOn [" + DocsSentOn + "]< ");
			sb.Append(">CompletedOn [" + CompletedOn + "]< ");
			sb.Append(">RecommendedBy [" + RecommendedBy + "]< ");
			sb.Append(">CounselorPhoneNumber [" + CounselorPhoneNumber + "]< ");
			sb.Append(">CounselorEmailAddress [" + CounselorEmailAddress + "]< ");
			sb.Append(">SchoolTitle [" + SchoolTitle + "]< ");
			sb.Append(">MasonicSponsor [" + MasonicSponsor + "]< ");
			sb.Append(">MasonName [" + MasonName + "]< ");
			sb.Append(">MasonPhoneNumber [" + MasonPhoneNumber + "]< ");
			sb.Append(">MasonicLodges [" + MasonicLodges + "]< ");
			sb.Append(">MasonicTitles [" + MasonicTitles + "]< ");
			sb.Append(">MasonicTie [" + MasonicTie + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
