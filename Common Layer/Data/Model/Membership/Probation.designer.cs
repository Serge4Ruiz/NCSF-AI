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
	public partial class Probation : Model, IModel
	{
		public const string FIELD_STUDENTSOID = "StudentSoid";
		public const string FIELD_STARTEDON = "StartedOn";
		public const string FIELD_FINISHEDON = "FinishedOn";
		public const string FIELD_REASON = "Reason";
		public const string FIELD_COMMENTS = "Comments";


		public enum Fields
		{
			StudentSoid,
			StartedOn,
			FinishedOn,
			Reason,
			Comments,

		}



		public string StudentSoid { set; get; }
		public DateTime StartedOn { set; get; }
		public DateTime? FinishedOn { set; get; }
		public string Reason { set; get; }
		public string Comments { set; get; }


		public Probation() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "StudentSoid": return StudentSoid;
				case "StartedOn": return StartedOn;
				case "FinishedOn": return FinishedOn;
				case "Reason": return Reason;
				case "Comments": return Comments;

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
					case "StudentSoid": _changed = StudentSoid != _data; StudentSoid = _data; break;
					case "StartedOn": DateTime dateStartedOn = new DateTime(); if (DateTime.TryParse(_data, out dateStartedOn)) { _changed = StartedOn != dateStartedOn; StartedOn = dateStartedOn; }; break;
					case "FinishedOn": DateTime dateFinishedOn = new DateTime(); if (DateTime.TryParse(_data, out dateFinishedOn)) { _changed = FinishedOn != dateFinishedOn; FinishedOn = dateFinishedOn; }; break;
					case "Reason": _changed = Reason != _data; Reason = _data; break;
					case "Comments": _changed = Comments != _data; Comments = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 13;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("StudentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + StudentSoid);
			sb.AppendLine("StartedOn ".PadRight(fieldNameMaxWidth, '.') + " " + StartedOn.ToString());
			sb.AppendLine("FinishedOn ".PadRight(fieldNameMaxWidth, '.') + " " + FinishedOn.ToString());
			sb.AppendLine("Reason ".PadRight(fieldNameMaxWidth, '.') + " " + Reason);
			sb.AppendLine("Comments ".PadRight(fieldNameMaxWidth, '.') + " " + Comments);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">StudentSoid [" + StudentSoid + "]< ");
			sb.Append(">StartedOn [" + StartedOn.ToString() + "]< ");
			sb.Append(">FinishedOn [" + FinishedOn.ToString() + "]< ");
			sb.Append(">Reason [" + Reason + "]< ");
			sb.Append(">Comments [" + Comments + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
