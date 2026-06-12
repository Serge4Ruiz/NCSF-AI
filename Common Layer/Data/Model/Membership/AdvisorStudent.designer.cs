using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public partial class AdvisorStudent : Model, IModel
	{
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_PHONENUMBER = "PhoneNumber";
		public const string FIELD_EMAILADDRESS = "EmailAddress";
		public const string FIELD_YEARINCOLLEGE = "YearInCollege";
		public const string FIELD_TRANSCRIPTLIST = "TranscriptList";


		public enum Fields
		{
			MemberName,
			MemberSoid,
			PhoneNumber,
			EmailAddress,
			YearInCollege,
			TranscriptList,

		}

		private List<AdvisorStudentTranscript> _transcriptList;


		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public string PhoneNumber { set; get; }
		public string EmailAddress { set; get; }
		public string YearInCollege { set; get; }
		public List<AdvisorStudentTranscript> TranscriptList { set { _transcriptList = value; } get { return _transcriptList ?? (_transcriptList = new List<AdvisorStudentTranscript>()); } }


		public AdvisorStudent() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberName": return MemberName;
				case "MemberSoid": return MemberSoid;
				case "PhoneNumber": return PhoneNumber;
				case "EmailAddress": return EmailAddress;
				case "YearInCollege": return YearInCollege;
				case "TranscriptList": return TranscriptList;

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
					case "MemberName": _changed = MemberName != _data; MemberName = _data; break;
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "PhoneNumber": _changed = PhoneNumber != _data; PhoneNumber = _data; break;
					case "EmailAddress": _changed = EmailAddress != _data; EmailAddress = _data; break;
					case "YearInCollege": _changed = YearInCollege != _data; YearInCollege = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 16;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("PhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumber);
			sb.AppendLine("EmailAddress ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddress);
			sb.AppendLine("YearInCollege ".PadRight(fieldNameMaxWidth, '.') + " " + YearInCollege);
			sb.AppendLine("TranscriptList ".PadRight(fieldNameMaxWidth, '.') + " " + TranscriptList.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">PhoneNumber [" + PhoneNumber + "]< ");
			sb.Append(">EmailAddress [" + EmailAddress + "]< ");
			sb.Append(">YearInCollege [" + YearInCollege + "]< ");
			sb.Append(">TranscriptList [" + TranscriptList.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
