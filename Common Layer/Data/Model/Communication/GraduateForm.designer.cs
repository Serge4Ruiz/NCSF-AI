using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.CommonLayer.Data.Model.Communication
{
	public partial class GraduateForm : Model, IModel
	{
		public const string FIELD_DOCUMENTSOID = "DocumentSoid";
		public const string FIELD_MEMBERSOID = "MemberSoid";
		public const string FIELD_MEMBERNAME = "MemberName";
		public const string FIELD_ADDRESSCHECKED = "AddressChecked";
		public const string FIELD_AWARDSHONORS = "AwardsHonors";
		public const string FIELD_PLANS = "Plans";
		public const string FIELD_POTENTIALADVISOR = "PotentialAdvisor";
		public const string FIELD_NEWSLETTER = "Newsletter";
		public const string FIELD_NOTES = "Notes";
		public const string FIELD_COMPLETEDON = "CompletedOn";
		public const string FIELD_RECEIVEDON = "ReceivedOn";


		public enum Fields
		{
			DocumentSoid,
			MemberSoid,
			MemberName,
			AddressChecked,
			AwardsHonors,
			Plans,
			PotentialAdvisor,
			Newsletter,
			Notes,
			CompletedOn,
			ReceivedOn,

		}



		public string DocumentSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public bool AddressChecked { set; get; }
		public string AwardsHonors { set; get; }
		public string Plans { set; get; }
		public bool PotentialAdvisor { set; get; }
		public bool Newsletter { set; get; }
		public string Notes { set; get; }
		public DateTime? CompletedOn { set; get; }
		public DateTime? ReceivedOn { set; get; }


		public GraduateForm() {}

		public override object GetValue(string fieldName)
		{
			switch (fieldName)
			{
				case "DocumentSoid": return DocumentSoid;
				case "MemberSoid": return MemberSoid;
				case "MemberName": return MemberName;
				case "AddressChecked": return AddressChecked;
				case "AwardsHonors": return AwardsHonors;
				case "Plans": return Plans;
				case "PotentialAdvisor": return PotentialAdvisor;
				case "Newsletter": return Newsletter;
				case "Notes": return Notes;
				case "CompletedOn": return CompletedOn;
				case "ReceivedOn": return ReceivedOn;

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
					case "DocumentSoid": _changed = DocumentSoid != _data; DocumentSoid = _data; break;
					case "MemberSoid": _changed = MemberSoid != _data; MemberSoid = _data; break;
					case "MemberName": _changed = MemberName != _data; MemberName = _data; break;
					case "AddressChecked": bool bAddressChecked = false; if (bool.TryParse(_data, out bAddressChecked)) {  _changed = AddressChecked != bAddressChecked; AddressChecked = bAddressChecked; }; break;
					case "AwardsHonors": _changed = AwardsHonors != _data; AwardsHonors = _data; break;
					case "Plans": _changed = Plans != _data; Plans = _data; break;
					case "PotentialAdvisor": bool bPotentialAdvisor = false; if (bool.TryParse(_data, out bPotentialAdvisor)) {  _changed = PotentialAdvisor != bPotentialAdvisor; PotentialAdvisor = bPotentialAdvisor; }; break;
					case "Newsletter": bool bNewsletter = false; if (bool.TryParse(_data, out bNewsletter)) {  _changed = Newsletter != bNewsletter; Newsletter = bNewsletter; }; break;
					case "Notes": _changed = Notes != _data; Notes = _data; break;
					case "CompletedOn": DateTime dateCompletedOn = new DateTime(); if (DateTime.TryParse(_data, out dateCompletedOn)) { _changed = CompletedOn != dateCompletedOn; CompletedOn = dateCompletedOn; }; break;
					case "ReceivedOn": DateTime dateReceivedOn = new DateTime(); if (DateTime.TryParse(_data, out dateReceivedOn)) { _changed = ReceivedOn != dateReceivedOn; ReceivedOn = dateReceivedOn; }; break;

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
			sb.AppendLine("DocumentSoid ".PadRight(fieldNameMaxWidth, '.') + " " + DocumentSoid);
			sb.AppendLine("MemberSoid ".PadRight(fieldNameMaxWidth, '.') + " " + MemberSoid);
			sb.AppendLine("MemberName ".PadRight(fieldNameMaxWidth, '.') + " " + MemberName);
			sb.AppendLine("AddressChecked ".PadRight(fieldNameMaxWidth, '.') + " " + AddressChecked.ToString());
			sb.AppendLine("AwardsHonors ".PadRight(fieldNameMaxWidth, '.') + " " + AwardsHonors);
			sb.AppendLine("Plans ".PadRight(fieldNameMaxWidth, '.') + " " + Plans);
			sb.AppendLine("PotentialAdvisor ".PadRight(fieldNameMaxWidth, '.') + " " + PotentialAdvisor.ToString());
			sb.AppendLine("Newsletter ".PadRight(fieldNameMaxWidth, '.') + " " + Newsletter.ToString());
			sb.AppendLine("Notes ".PadRight(fieldNameMaxWidth, '.') + " " + Notes);
			sb.AppendLine("CompletedOn ".PadRight(fieldNameMaxWidth, '.') + " " + CompletedOn.ToString());
			sb.AppendLine("ReceivedOn ".PadRight(fieldNameMaxWidth, '.') + " " + ReceivedOn.ToString());

			return sb.ToString();
		}

		public override string ToRowString()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append(base.ToRowString());
			sb.Append(">DocumentSoid [" + DocumentSoid + "]< ");
			sb.Append(">MemberSoid [" + MemberSoid + "]< ");
			sb.Append(">MemberName [" + MemberName + "]< ");
			sb.Append(">AddressChecked [" + AddressChecked.ToString() + "]< ");
			sb.Append(">AwardsHonors [" + AwardsHonors + "]< ");
			sb.Append(">Plans [" + Plans + "]< ");
			sb.Append(">PotentialAdvisor [" + PotentialAdvisor.ToString() + "]< ");
			sb.Append(">Newsletter [" + Newsletter.ToString() + "]< ");
			sb.Append(">Notes [" + Notes + "]< ");
			sb.Append(">CompletedOn [" + CompletedOn.ToString() + "]< ");
			sb.Append(">ReceivedOn [" + ReceivedOn.ToString() + "]< ");

			return sb.ToString();
		}

		partial void TransformData();
	}
}
