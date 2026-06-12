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
	public partial class MemberChangeReviewer : Model, IModel
	{
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_REVIEWEDON = "ReviewedOn";


		public enum Fields
		{
			MemberSoid,
			MemberName,
			ReviewedOn,

		}



		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public DateTime ReviewedOn { set; get; }


		public MemberChangeReviewer() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "MemberSoid": return MemberSoid;
				case "MemberName": return MemberName;
				case "ReviewedOn": return ReviewedOn;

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
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "MemberName": _changed = MemberName != _data; MemberName = _data; break;
					case "ReviewedOn": DateTime dateReviewedOn = new DateTime(); if (DateTime.TryParse(_data, out dateReviewedOn)) { _changed = ReviewedOn != dateReviewedOn; ReviewedOn = dateReviewedOn; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 12;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("ReviewedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ReviewedOn.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">ReviewedOn [" + ReviewedOn.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
