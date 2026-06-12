using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class School : Model, IModel
	{
		public const string FIELD_NAME = "Name";
		public const string FIELD_DISTRICT = "District";
		public const string FIELD_CONTACT = "Contact";
		public const string FIELD_ACCESSCODE = "AccessCode";
		public const string FIELD_USERNAME = "UserName";
		public const string FIELD_PASSWORD = "Password";
		public const string FIELD_LINENUMBER = "LineNumber";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_ACTIVE = "Active";
		public const string FIELD_VERIFIED = "Verified";
		public const string FIELD_ADDRESSES = "Addresses";
		public const string FIELD_PHONENUMBERS = "PhoneNumbers";
		public const string FIELD_EMAILADDRESSES = "EmailAddresses";
		public const string FIELD_STUDENTS = "Students";


		public enum Fields
		{
			Name,
			District,
			Contact,
			AccessCode,
			UserName,
			Password,
			LineNumber,
			Notes,
			Active,
			Verified,
			Addresses,
			PhoneNumbers,
			EmailAddresses,
			Students,

		}

		private List<SchoolAddress> _addresses;
		private List<SchoolPhoneNumber> _phoneNumbers;
		private List<SchoolEmailAddress> _emailAddresses;
		private List<SchoolStudent> _students;


		public string Name { set; get; }
		public string District { set; get; }
		public string Contact { set; get; }
		public Guid AccessCode { set; get; }
		public string UserName { set; get; }
		public string Password { set; get; }
		public int LineNumber { set; get; }
		public string Notes { set; get; }
		public bool Active { set; get; }
		public bool Verified { set; get; }
		public List<SchoolAddress> Addresses { set { _addresses = value; } get { return _addresses ?? (_addresses = new List<SchoolAddress>()); } }
		public List<SchoolPhoneNumber> PhoneNumbers { set { _phoneNumbers = value; } get { return _phoneNumbers ?? (_phoneNumbers = new List<SchoolPhoneNumber>()); } }
		public List<SchoolEmailAddress> EmailAddresses { set { _emailAddresses = value; } get { return _emailAddresses ?? (_emailAddresses = new List<SchoolEmailAddress>()); } }
		public List<SchoolStudent> Students { set { _students = value; } get { return _students ?? (_students = new List<SchoolStudent>()); } }


		public School() {
			AccessCode = Guid.NewGuid();
		}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "Name": return Name;
				case "District": return District;
				case "Contact": return Contact;
				case "AccessCode": return AccessCode;
				case "UserName": return UserName;
				case "Password": return Password;
				case "LineNumber": return LineNumber;
				case "Notes": return Notes;
				case "Active": return Active;
				case "Verified": return Verified;
				case "Addresses": return Addresses;
				case "PhoneNumbers": return PhoneNumbers;
				case "EmailAddresses": return EmailAddresses;
				case "Students": return Students;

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
					case "Name": _changed = Name != _data; Name = _data; break;
					case "District": _changed = District != _data; District = _data; break;
					case "Contact": _changed = Contact != _data; Contact = _data; break;

					case "UserName": _changed = UserName != _data; UserName = _data; break;
					case "Password": var password = new Password(data); _changed = !password.Match(Password); if (_changed) { Password = password.Value; _data = password.Value; _display = password.Value; } break;
					case "LineNumber": int iLineNumber = 0; if (int.TryParse(_data, out iLineNumber)) { _changed = LineNumber != iLineNumber; LineNumber = iLineNumber; }; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "Active": bool bActive = false; if (bool.TryParse(_data, out bActive)) {  _changed = Active != bActive; Active = bActive; }; break;
					case "Verified": bool bVerified = false; if (bool.TryParse(_data, out bVerified)) {  _changed = Verified != bVerified; Verified = bVerified; }; break;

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
			sb.AppendLine("Name ".PadRight(fieldNameMaxWidth, '.') + " " + Name);
			sb.AppendLine("District ".PadRight(fieldNameMaxWidth, '.') + " " + District);
			sb.AppendLine("Contact ".PadRight(fieldNameMaxWidth, '.') + " " + Contact);
			sb.AppendLine("AccessCode ".PadRight(fieldNameMaxWidth, '.') + " " + AccessCode.ToString());
			sb.AppendLine("UserName ".PadRight(fieldNameMaxWidth, '.') + " " + UserName);
			sb.AppendLine("Password ".PadRight(fieldNameMaxWidth, '.') + " " + Password);
			sb.AppendLine("LineNumber ".PadRight(fieldNameMaxWidth, '.') + " " + LineNumber.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("Active ".PadRight(fieldNameMaxWidth, '.') + " " + Active.ToString());
			sb.AppendLine("Verified ".PadRight(fieldNameMaxWidth, '.') + " " + Verified.ToString());
			sb.AppendLine("Addresses ".PadRight(fieldNameMaxWidth, '.') + " " + Addresses.Count() + " items");
			sb.AppendLine("PhoneNumbers ".PadRight(fieldNameMaxWidth, '.') + " " + PhoneNumbers.Count() + " items");
			sb.AppendLine("EmailAddresses ".PadRight(fieldNameMaxWidth, '.') + " " + EmailAddresses.Count() + " items");
			sb.AppendLine("Students ".PadRight(fieldNameMaxWidth, '.') + " " + Students.Count() + " items");

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">Name [" + Name + "]< ");
			sb.Append(">District [" + District + "]< ");
			sb.Append(">Contact [" + Contact + "]< ");
			sb.Append(">AccessCode [" + AccessCode.ToString() + "]< ");
			sb.Append(">UserName [" + UserName + "]< ");
			sb.Append(">Password [" + Password + "]< ");
			sb.Append(">LineNumber [" + LineNumber.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">Active [" + Active.ToString() + "]< ");
			sb.Append(">Verified [" + Verified.ToString() + "]< ");
			sb.Append(">Addresses [" + Addresses.Count() + " items]< ");
			sb.Append(">PhoneNumbers [" + PhoneNumbers.Count() + " items]< ");
			sb.Append(">EmailAddresses [" + EmailAddresses.Count() + " items]< ");
			sb.Append(">Students [" + Students.Count() + " items]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
