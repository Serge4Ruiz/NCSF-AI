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
	public partial class Check : Model, IModel
	{
		public const string FIELD_STUDENTNAME = "StudentName";
		public const string FIELD_STUDENTSOID = "StudentSoid";
		public const string FIELD_YEARINCOLLEGE = "YearInCollege";
		public const string FIELD_AMOUNT = "Amount";
		public const string FIELD_CHECKNUMBER = "CheckNumber";
		public const string FIELD_RECIPIENT = "Recipient";
		public const string FIELD_ADDRESSSOID = "AddressSoid";
		public const string FIELD_PRINTEDON = "PrintedOn";
		public const string FIELD_PRINTEDONDATE = "PrintedOnDate";
		public const string FIELD_SENTON = "SentOn";
		public const string FIELD_RETURNEDON = "ReturnedOn";
		public const string FIELD_COMMENTS = "Comments";
		public const string FIELD_CASHED = "Cashed";
		public const string FIELD_FILEMAKERPROSOID = "FileMakerProSoid";
		public const string FIELD_ERROR = "Error";


		public enum Fields
		{
			StudentName,
			StudentSoid,
			YearInCollege,
			Amount,
			CheckNumber,
			Recipient,
			AddressSoid,
			PrintedOn,
			PrintedOnDate,
			SentOn,
			ReturnedOn,
			Comments,
			Cashed,
			FileMakerProSoid,
			Error,

		}



		public string StudentName { set; get; }
		public string StudentSoid { set; get; }
		public string YearInCollege { set; get; }
		public float Amount { set; get; }
		public string CheckNumber { set; get; }
		public string Recipient { set; get; }
		public string AddressSoid { set; get; }
		public DateTime? PrintedOn { set; get; }
		public string PrintedOnDate { set; get; }
		public DateTime? SentOn { set; get; }
		public DateTime? ReturnedOn { set; get; }
		public string Comments { set; get; }
		public bool Cashed { set; get; }
		public string FileMakerProSoid { set; get; }
		public string Error { set; get; }


		public Check() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "StudentName": return StudentName;
				case "StudentSoid": return StudentSoid;
				case "YearInCollege": return YearInCollege;
				case "Amount": return Amount;
				case "CheckNumber": return CheckNumber;
				case "Recipient": return Recipient;
				case "AddressSoid": return AddressSoid;
				case "PrintedOn": return PrintedOn;
				case "PrintedOnDate": return PrintedOnDate;
				case "SentOn": return SentOn;
				case "ReturnedOn": return ReturnedOn;
				case "Comments": return Comments;
				case "Cashed": return Cashed;
				case "FileMakerProSoid": return FileMakerProSoid;
				case "Error": return Error;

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
					case "StudentName": _changed = StudentName != _data; StudentName = _data; break;
					case "StudentSoid": _changed = StudentSoid != _data; StudentSoid = _data; break;
					case "YearInCollege": _changed = YearInCollege != _data; YearInCollege = _data; break;
					case "Amount": float fAmount = 0f; if (float.TryParse(_data, out fAmount)) { _changed = Amount != fAmount; Amount = fAmount; }; break;
					case "CheckNumber": _changed = CheckNumber != _data; CheckNumber = _data; break;
					case "Recipient": _changed = Recipient != _data; Recipient = _data; break;
					case "AddressSoid": _changed = AddressSoid != _data; AddressSoid = _data; break;
					case "PrintedOn": DateTime datePrintedOn = new DateTime(); if (DateTime.TryParse(_data, out datePrintedOn)) { _changed = PrintedOn != datePrintedOn; PrintedOn = datePrintedOn; }; break;
					case "PrintedOnDate": _changed = PrintedOnDate != _data; PrintedOnDate = _data; break;
					case "SentOn": DateTime dateSentOn = new DateTime(); if (DateTime.TryParse(_data, out dateSentOn)) { _changed = SentOn != dateSentOn; SentOn = dateSentOn; }; break;
					case "ReturnedOn": DateTime dateReturnedOn = new DateTime(); if (DateTime.TryParse(_data, out dateReturnedOn)) { _changed = ReturnedOn != dateReturnedOn; ReturnedOn = dateReturnedOn; }; break;
					case "Comments": _changed = Comments != _data; Comments = _data; break;
					case "Cashed": bool bCashed = false; if (bool.TryParse(_data, out bCashed)) {  _changed = Cashed != bCashed; Cashed = bCashed; }; break;
					case "FileMakerProSoid": _changed = FileMakerProSoid != _data; FileMakerProSoid = _data; break;
					case "Error": _changed = Error != _data; Error = _data; break;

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
			sb.AppendLine("StudentName ".PadRight(fieldNameMaxWidth, '.') + " " + StudentName);
			sb.AppendLine("StudentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + StudentSoid);
			sb.AppendLine("YearInCollege ".PadRight(fieldNameMaxWidth, '.') + " " + YearInCollege);
			sb.AppendLine("Amount ".PadRight(fieldNameMaxWidth, '.') + " " + Amount.ToString());
			sb.AppendLine("CheckNumber ".PadRight(fieldNameMaxWidth, '.') + " " + CheckNumber);
			sb.AppendLine("Recipient ".PadRight(fieldNameMaxWidth, '.') + " " + Recipient);
			sb.AppendLine("AddressSoid ".PadRight(fieldNameMaxWidth, '.') + " " + AddressSoid);
			sb.AppendLine("PrintedOn ".PadRight(fieldNameMaxWidth, '.') + " " + PrintedOn.ToString());
			sb.AppendLine("PrintedOnDate ".PadRight(fieldNameMaxWidth, '.') + " " + PrintedOnDate);
			sb.AppendLine("SentOn ".PadRight(fieldNameMaxWidth, '.') + " " + SentOn.ToString());
			sb.AppendLine("ReturnedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ReturnedOn.ToString());
			sb.AppendLine("Comments ".PadRight(fieldNameMaxWidth, '.') + " " + Comments);
			sb.AppendLine("Cashed ".PadRight(fieldNameMaxWidth, '.') + " " + Cashed.ToString());
			sb.AppendLine("FileMakerProSoid ".PadRight(fieldNameMaxWidth, '.') + " " + FileMakerProSoid);
			sb.AppendLine("Error ".PadRight(fieldNameMaxWidth, '.') + " " + Error);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">StudentName [" + StudentName + "]< ");
			sb.Append(">StudentSoid [" + StudentSoid + "]< ");
			sb.Append(">YearInCollege [" + YearInCollege + "]< ");
			sb.Append(">Amount [" + Amount.ToString() + "]< ");
			sb.Append(">CheckNumber [" + CheckNumber + "]< ");
			sb.Append(">Recipient [" + Recipient + "]< ");
			sb.Append(">AddressSoid [" + AddressSoid + "]< ");
			sb.Append(">PrintedOn [" + PrintedOn.ToString() + "]< ");
			sb.Append(">PrintedOnDate [" + PrintedOnDate + "]< ");
			sb.Append(">SentOn [" + SentOn.ToString() + "]< ");
			sb.Append(">ReturnedOn [" + ReturnedOn.ToString() + "]< ");
			sb.Append(">Comments [" + Comments + "]< ");
			sb.Append(">Cashed [" + Cashed.ToString() + "]< ");
			sb.Append(">FileMakerProSoid [" + FileMakerProSoid + "]< ");
			sb.Append(">Error [" + Error + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
