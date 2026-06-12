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
	public partial class ApplicationParent : Model, IModel
	{
		public const string FIELD_RELATIONSHIP = "Relationship";
		public const string FIELD_NAME = "Name";
		public const string FIELD_BIRTHPLACE = "BirthPlace";
		public const string FIELD_ISUS = "IsUS";
		public const string FIELD_CITIZENSHIP = "Citizenship";
		public const string FIELD_ADDRSTREET = "AddrStreet";
		public const string FIELD_ADDRCITY = "AddrCity";
		public const string FIELD_ADDRSTATE = "AddrState";
		public const string FIELD_ADDRZIP = "AddrZip";
		public const string FIELD_PHONENUMBER = "PhoneNumber";
		public const string FIELD_PROFESSION = "Profession";
		public const string FIELD_AGI = "AGI";
		public const string FIELD_SUPPORTS = "Supports";
		public const string FIELD_SUPPORTAMOUNT = "SupportAmount";
		public const string FIELD_SIGNEDON = "SignedOn";
		public const string FIELD_SIGNEDNAME = "SignedName";


		public enum Fields
		{
			Relationship,
			Name,
			BirthPlace,
			IsUS,
			Citizenship,
			AddrStreet,
			AddrCity,
			AddrState,
			AddrZip,
			PhoneNumber,
			Profession,
			AGI,
			Supports,
			SupportAmount,
			SignedOn,
			SignedName,

		}



		public string Relationship { set; get; }
		public string Name { set; get; }
		public string BirthPlace { set; get; }
		public bool IsUS { set; get; }
		public string Citizenship { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZip { set; get; }
		public string PhoneNumber { set; get; }
		public string Profession { set; get; }
		public float AGI { set; get; }
		public bool Supports { set; get; }
		public float SupportAmount { set; get; }
		public string SignedOn { set; get; }
		public string SignedName { set; get; }


		public ApplicationParent() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Relationship": return Relationship;
				case "Name": return Name;
				case "BirthPlace": return BirthPlace;
				case "IsUS": return IsUS;
				case "Citizenship": return Citizenship;
				case "AddrStreet": return AddrStreet;
				case "AddrCity": return AddrCity;
				case "AddrState": return AddrState;
				case "AddrZip": return AddrZip;
				case "PhoneNumber": return PhoneNumber;
				case "Profession": return Profession;
				case "AGI": return AGI;
				case "Supports": return Supports;
				case "SupportAmount": return SupportAmount;
				case "SignedOn": return SignedOn;
				case "SignedName": return SignedName;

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
					case "Relationship": _changed = Relationship != _data; Relationship = _data; break;
					case "Name": _changed = Name != _data; Name = _data; break;
					case "BirthPlace": _changed = BirthPlace != _data; BirthPlace = _data; break;
					case "IsUS": bool bIsUS = false; if (bool.TryParse(_data, out bIsUS)) {  _changed = IsUS != bIsUS; IsUS = bIsUS; }; break;
					case "Citizenship": _changed = Citizenship != _data; Citizenship = _data; break;
					case "AddrStreet": _changed = AddrStreet != _data; AddrStreet = _data; break;
					case "AddrCity": _changed = AddrCity != _data; AddrCity = _data; break;
					case "AddrState": _changed = AddrState != _data; AddrState = _data; break;
					case "AddrZip": _changed = AddrZip != _data; AddrZip = _data; break;
					case "PhoneNumber": _changed = PhoneNumber != _data; PhoneNumber = _data; break;
					case "Profession": _changed = Profession != _data; Profession = _data; break;
					case "AGI": float fAGI = 0f; if (float.TryParse(_data, out fAGI)) { _changed = AGI != fAGI; AGI = fAGI; }; break;
					case "Supports": bool bSupports = false; if (bool.TryParse(_data, out bSupports)) {  _changed = Supports != bSupports; Supports = bSupports; }; break;
					case "SupportAmount": float fSupportAmount = 0f; if (float.TryParse(_data, out fSupportAmount)) { _changed = SupportAmount != fSupportAmount; SupportAmount = fSupportAmount; }; break;
					case "SignedOn": _changed = SignedOn != _data; SignedOn = _data; break;
					case "SignedName": _changed = SignedName != _data; SignedName = _data; break;

				}
				updateResult = new CommonLayer.Core.Utility.UpdateResult() { FieldName = _fieldName, Soid = Soid, Value = _value, Data = _data, Display = _display, Changed = _changed };
			}
			return updateResult;
		}

		public override string ToCardString()
		{
			int fieldNameMaxWidth = 15;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine(base.ToCardString());
			sb.AppendLine("Relationship ".PadRight(fieldNameMaxWidth, '.') + " " + Relationship);
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("BirthPlace ".PadRight(fieldNameMaxWidth, '.') + " " + BirthPlace);
			sb.AppendLine("IsUS ".PadRight(fieldNameMaxWidth, '.') + " " + IsUS.ToString());
			sb.AppendLine("Citizenship ".PadRight(fieldNameMaxWidth, '.') + " " + Citizenship);
			sb.AppendLine("AddrStreet ".PadRight(fieldNameMaxWidth, '.') + " " + AddrStreet);
			sb.AppendLine("AddrCity ".PadRight(fieldNameMaxWidth, '.') + " " + AddrCity);
			sb.AppendLine("AddrState ".PadRight(fieldNameMaxWidth, '.') + " " + AddrState);
			sb.AppendLine("AddrZip ".PadRight(fieldNameMaxWidth, '.') + " " + AddrZip);
			sb.AppendLine("PhoneNumber ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumber);
			sb.AppendLine("Profession ".PadRight(fieldNameMaxWidth, '.') + " " + Profession);
			sb.AppendLine("AGI ".PadRight(fieldNameMaxWidth, '.') + " " + AGI.ToString());
			sb.AppendLine("Supports ".PadRight(fieldNameMaxWidth, '.') + " " + Supports.ToString());
			sb.AppendLine("SupportAmount ".PadRight(fieldNameMaxWidth, '.') + " " + SupportAmount.ToString());
			sb.AppendLine("SignedOn ".PadRight(fieldNameMaxWidth, '.') + " " + SignedOn);
			sb.AppendLine("SignedName ".PadRight(fieldNameMaxWidth, '.') + " " + SignedName);

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Relationship [" + Relationship + "]< ");
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">BirthPlace [" + BirthPlace + "]< ");
			sb.Append(">IsUS [" + IsUS.ToString() + "]< ");
			sb.Append(">Citizenship [" + Citizenship + "]< ");
			sb.Append(">AddrStreet [" + AddrStreet + "]< ");
			sb.Append(">AddrCity [" + AddrCity + "]< ");
			sb.Append(">AddrState [" + AddrState + "]< ");
			sb.Append(">AddrZip [" + AddrZip + "]< ");
			sb.Append(">PhoneNumber [" + PhoneNumber + "]< ");
			sb.Append(">Profession [" + Profession + "]< ");
			sb.Append(">AGI [" + AGI.ToString() + "]< ");
			sb.Append(">Supports [" + Supports.ToString() + "]< ");
			sb.Append(">SupportAmount [" + SupportAmount.ToString() + "]< ");
			sb.Append(">SignedOn [" + SignedOn + "]< ");
			sb.Append(">SignedName [" + SignedName + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
