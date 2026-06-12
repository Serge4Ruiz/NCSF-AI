using NCSF.Portal.CommonLayer.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class Application
	{
		public string Token
		{
			get
			{
				return ($"{Soid}.{UserName.Base64Encode()}.Applicant").Base64Encode();
			}
		}

		public string NameFull
		{
			get
			{
				if (NameMiddle.IsNullOrEmpty())
					return string.Format("{0} {1}", NameFirst, NameLast);
				return string.Format("{0} {1} {2}", NameFirst, NameMiddle.Substring(0, 1), NameLast);
			}
		}

		public string Address
		{
			get
			{
				return string.Format("{0} - {1}, {2} {3}", AddrStreet, AddrCity, AddrState, AddrZip);
			}
		}

		public void Inform(string letterSentOn)
		{
			if (!LetterSentDate.IsNullOrEmpty())
				return;
			LetterSentDate = letterSentOn;
			ComputeStatus();
		}

		public void Start()
		{
			StartedDate = DateTimeHelper.TimestampPST;
			ComputeStatus();
		}

		public void Submit()
		{
			SubmittedDate = DateTimeHelper.TimestampPST;
			ComputeStatus();
		}

		public void Unsubmit()
		{
			SubmittedDate = null;
			ComputeStatus();
		}

		public void Complete()
		{
			if (SubmittedDate != null)
			{
				CompletedDate = DateTimeHelper.TimestampPST;
				ComputeStatus();
			}
		}

		public void Restore()
		{
			CompletedDate = null;
			ComputeStatus();
		}

		public void AdjustTimestamp(string fieldName, string rule)
		{
			switch (rule)
			{
				case "set":
					string timestamp = DateTimeHelper.TimestampPST;
					switch (fieldName)
					{
						case "LetterSentDate": LetterSentDate = timestamp; break;
						case "StartedDate": StartedDate = timestamp; break;
						case "SubmittedDate": SubmittedDate = timestamp; break;
						case "CompletedDate": CompletedDate = timestamp; break;
					}
					break;
				case "unset":
					switch (fieldName)
					{
						case "LetterSentDate": LetterSentDate = null; break;
						case "StartedDate": StartedDate = null; break;
						case "SubmittedDate": SubmittedDate = null; break;
						case "CompletedDate": CompletedDate = null; break;
					}
					break;
			}
			ComputeStatus();
		}

		public void ToggleDecision(string decision)
		{
			Decision = decision;
			string timestamp = DateTimeHelper.TimestampPST;
			switch (decision)
			{
				case "Approved":
				case "Underachiever":
					ApprovedDate = timestamp;
					RejectedDate = null;
					break;
				case "Rejected":
					ApprovedDate = null;
					RejectedDate = timestamp;
					break;
				case "Pending":
				case "Alternate":
				case "Declined":
				case "NotConsidered":
					ApprovedDate = null;
					RejectedDate = null;
					break;
			}
		}

		public void ResetDecision()
		{
			ApprovedDate = null;
			RejectedDate = null;
			Decision = null;
		}

		/// <summary>
		/// Sets the Status based on dates
		/// </summary>
		public void ComputeStatus()
		{
			Status = "Created";
			if (LetterSentDate != null)
				Status = "Informed";
			if (StartedDate != null)
				Status = "In Progress";
			if (SubmittedDate != null)
				Status = "Submitted";
			if (CompletedDate != null)
				Status = "Complete";
		}

		/// <summary>
		/// 
		/// </summary>
		partial void TransformData()
		{
			switch (_fieldName)
			{
				case FIELD_PHONENUMBER:
					_data = _data.ToPhoneNumber();
					break;
				case FIELD_LETTERSENTDATE:
				case FIELD_SUBMITTEDDATE:
				case FIELD_COMPLETEDDATE:
					ComputeStatus();
					break;
			}
		}
	}
}
