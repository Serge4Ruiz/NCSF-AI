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
	public partial class MemberPicture : Model, IModel
	{
		public const string FIELD_ORIGINALFILENAME = "OriginalFileName";
		public const string FIELD_ORIGINALSIZE = "OriginalSize";
		public const string FIELD_ORIGINALWIDTH = "OriginalWidth";
		public const string FIELD_ORIGINALHEIGHT = "OriginalHeight";
		public const string FIELD_REFERENCE = "Reference";
		public const string FIELD_SIZE = "Size";
		public const string FIELD_APPROVEDON = "ApprovedOn";
		public const string FIELD_APPROVEDBYSOID = "ApprovedBySoid";
		public const string FIELD_REJECTEDON = "RejectedOn";
		public const string FIELD_REJECTEDBYSOID = "RejectedBySoid";
		public const string FIELD_STATUS = "Status";


		public enum Fields
		{
			OriginalFileName,
			OriginalSize,
			OriginalWidth,
			OriginalHeight,
			Reference,
			Size,
			ApprovedOn,
			ApprovedBySoid,
			RejectedOn,
			RejectedBySoid,
			Status,

		}



		public string OriginalFileName { set; get; }
		public int OriginalSize { set; get; }
		public int OriginalWidth { set; get; }
		public int OriginalHeight { set; get; }
		public Guid Reference { set; get; }
		public int Size { set; get; }
		public DateTime? ApprovedOn { set; get; }
		public string ApprovedBySoid { set; get; }
		public DateTime? RejectedOn { set; get; }
		public string RejectedBySoid { set; get; }
		public int Status { set; get; }


		public MemberPicture() {
			Reference = Guid.NewGuid();
		}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "OriginalFileName": return OriginalFileName;
				case "OriginalSize": return OriginalSize;
				case "OriginalWidth": return OriginalWidth;
				case "OriginalHeight": return OriginalHeight;
				case "Reference": return Reference;
				case "Size": return Size;
				case "ApprovedOn": return ApprovedOn;
				case "ApprovedBySoid": return ApprovedBySoid;
				case "RejectedOn": return RejectedOn;
				case "RejectedBySoid": return RejectedBySoid;
				case "Status": return Status;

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
					case "OriginalFileName": _changed = OriginalFileName != _data; OriginalFileName = _data; break;
					case "OriginalSize": int iOriginalSize = 0; if (int.TryParse(_data, out iOriginalSize)) { _changed = OriginalSize != iOriginalSize; OriginalSize = iOriginalSize; }; break;
					case "OriginalWidth": int iOriginalWidth = 0; if (int.TryParse(_data, out iOriginalWidth)) { _changed = OriginalWidth != iOriginalWidth; OriginalWidth = iOriginalWidth; }; break;
					case "OriginalHeight": int iOriginalHeight = 0; if (int.TryParse(_data, out iOriginalHeight)) { _changed = OriginalHeight != iOriginalHeight; OriginalHeight = iOriginalHeight; }; break;

					case "Size": int iSize = 0; if (int.TryParse(_data, out iSize)) { _changed = Size != iSize; Size = iSize; }; break;
					case "ApprovedOn": DateTime dateApprovedOn = new DateTime(); if (DateTime.TryParse(_data, out dateApprovedOn)) { _changed = ApprovedOn != dateApprovedOn; ApprovedOn = dateApprovedOn; }; break;
					case "ApprovedBySoid": _changed = ApprovedBySoid != _data; ApprovedBySoid = _data; break;
					case "RejectedOn": DateTime dateRejectedOn = new DateTime(); if (DateTime.TryParse(_data, out dateRejectedOn)) { _changed = RejectedOn != dateRejectedOn; RejectedOn = dateRejectedOn; }; break;
					case "RejectedBySoid": _changed = RejectedBySoid != _data; RejectedBySoid = _data; break;
					case "Status": int iStatus = 0; if (int.TryParse(_data, out iStatus)) { _changed = Status != iStatus; Status = iStatus; }; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 18;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("OriginalFileName ".PadRight(fieldNameMaxWidth, '.') + " " + OriginalFileName);
			sb.AppendLine("OriginalSize ".PadRight(fieldNameMaxWidth, '.') + " " + OriginalSize.ToString());
			sb.AppendLine("OriginalWidth ".PadRight(fieldNameMaxWidth, '.') + " " + OriginalWidth.ToString());
			sb.AppendLine("OriginalHeight ".PadRight(fieldNameMaxWidth, '.') + " " + OriginalHeight.ToString());
			sb.AppendLine("Reference ".PadRight(fieldNameMaxWidth, '.') + " " + Reference.ToString());
			sb.AppendLine("Size ".PadRight(fieldNameMaxWidth, '.') + " " + Size.ToString());
			sb.AppendLine("ApprovedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ApprovedOn.ToString());
			sb.AppendLine("ApprovedBySoid ".PadRight(fieldNameMaxWidth, '.') + " " + ApprovedBySoid);
			sb.AppendLine("RejectedOn ".PadRight(fieldNameMaxWidth, '.') + " " + RejectedOn.ToString());
			sb.AppendLine("RejectedBySoid ".PadRight(fieldNameMaxWidth, '.') + " " + RejectedBySoid);
			sb.AppendLine("Status ".PadRight(fieldNameMaxWidth, '.') + " " + Status.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">OriginalFileName [" + OriginalFileName + "]< ");
			sb.Append(">OriginalSize [" + OriginalSize.ToString() + "]< ");
			sb.Append(">OriginalWidth [" + OriginalWidth.ToString() + "]< ");
			sb.Append(">OriginalHeight [" + OriginalHeight.ToString() + "]< ");
			sb.Append(">Reference [" + Reference.ToString() + "]< ");
			sb.Append(">Size [" + Size.ToString() + "]< ");
			sb.Append(">ApprovedOn [" + ApprovedOn.ToString() + "]< ");
			sb.Append(">ApprovedBySoid [" + ApprovedBySoid + "]< ");
			sb.Append(">RejectedOn [" + RejectedOn.ToString() + "]< ");
			sb.Append(">RejectedBySoid [" + RejectedBySoid + "]< ");
			sb.Append(">Status [" + Status.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
