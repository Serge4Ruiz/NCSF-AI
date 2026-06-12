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
	public partial class Note : Model, IModel
	{
		public const string FIELD_STUDENTSOID = "StudentSoid";
		public const string FIELD_STUDENTNAME = "StudentName";
		public const string FIELD_ADVISORSOID = "AdvisorSoid";
		public const string FIELD_ADVISORNAME = "AdvisorName";
		public const string FIELD_CONTENT = "Content";
		public const string FIELD_REVIEWED = "Reviewed";
		public const string FIELD_REVIEWEDBY = "ReviewedBy";
		public const string FIELD_REVIEWEDON = "ReviewedOn";
		public const string FIELD_COMMENTS = "Comments";


		public enum Fields
		{
			StudentSoid,
			StudentName,
			AdvisorSoid,
			AdvisorName,
			Content,
			Reviewed,
			ReviewedBy,
			ReviewedOn,
			Comments,

		}



		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public string Content { set; get; }
		public bool Reviewed { set; get; }
		public string ReviewedBy { set; get; }
		public DateTime? ReviewedOn { set; get; }
		public string Comments { set; get; }


		public Note() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "StudentSoid": return StudentSoid;
				case "StudentName": return StudentName;
				case "AdvisorSoid": return AdvisorSoid;
				case "AdvisorName": return AdvisorName;
				case "Content": return Content;
				case "Reviewed": return Reviewed;
				case "ReviewedBy": return ReviewedBy;
				case "ReviewedOn": return ReviewedOn;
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
					case "StudentName": _changed = StudentName != _data; StudentName = _data; break;
					case "AdvisorSoid": _changed = AdvisorSoid != _data; AdvisorSoid = _data; break;
					case "AdvisorName": _changed = AdvisorName != _data; AdvisorName = _data; break;
					case "Content": _changed = Content != _data; Content = _data; break;
					case "Reviewed": bool bReviewed = false; if (bool.TryParse(_data, out bReviewed)) {  _changed = Reviewed != bReviewed; Reviewed = bReviewed; }; break;
					case "ReviewedBy": _changed = ReviewedBy != _data; ReviewedBy = _data; break;
					case "ReviewedOn": DateTime dateReviewedOn = new DateTime(); if (DateTime.TryParse(_data, out dateReviewedOn)) { _changed = ReviewedOn != dateReviewedOn; ReviewedOn = dateReviewedOn; }; break;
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
			sb.AppendLine("StudentName ".PadRight(fieldNameMaxWidth, '.') + " " + StudentName);
			sb.AppendLine("AdvisorSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorSoid);
			sb.AppendLine("AdvisorName ".PadRight(fieldNameMaxWidth, '.') + " " + AdvisorName);
			sb.AppendLine("Content ".PadRight(fieldNameMaxWidth, '.') + " " + Content);
			sb.AppendLine("Reviewed ".PadRight(fieldNameMaxWidth, '.') + " " + Reviewed.ToString());
			sb.AppendLine("ReviewedBy ".PadRight(fieldNameMaxWidth, '.') + " " + ReviewedBy);
			sb.AppendLine("ReviewedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ReviewedOn.ToString());
			sb.AppendLine("Comments ".PadRight(fieldNameMaxWidth, '.') + " " + Comments);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">StudentSoid [" + StudentSoid + "]< ");
			sb.Append(">StudentName [" + StudentName + "]< ");
			sb.Append(">AdvisorSoid [" + AdvisorSoid + "]< ");
			sb.Append(">AdvisorName [" + AdvisorName + "]< ");
			sb.Append(">Content [" + Content + "]< ");
			sb.Append(">Reviewed [" + Reviewed.ToString() + "]< ");
			sb.Append(">ReviewedBy [" + ReviewedBy + "]< ");
			sb.Append(">ReviewedOn [" + ReviewedOn.ToString() + "]< ");
			sb.Append(">Comments [" + Comments + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
