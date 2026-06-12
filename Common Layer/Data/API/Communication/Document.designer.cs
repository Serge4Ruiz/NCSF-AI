using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class Document : Model
	{
		public string DocumentBatchSoid { set; get; }
		public string MemberSoid { set; get; }
		public int Year { set; get; }
		public string YearInCollege { set; get; }
		public string AdvisorSoid { set; get; }
		public string DocumentName { set; get; }
		public DateTime? MailedOn { set; get; }
		public DateTime? EmailedOn { set; get; }
		public string Content { set; get; }
		public string EmailSentSoid { set; get; }
		public DateTime? ViewedOn { set; get; }
		public DateTime? CompletedOn { set; get; }
		public DateTime? RepliedOn { set; get; }
		public DateTime? DueOn { set; get; }
		public string DueDate { set; get; }
		public Guid Reference { set; get; }


		public Document() { }

		public Document(Data.Model.Communication.Document document)
		{
			Soid = document.Soid;
			CreatedOn = document.CreatedOn;
			CreatedBy = document.CreatedBy;
			CreatedID = document.CreatedID;
			CreatedAt = document.CreatedAt;
			DocumentBatchSoid = document.DocumentBatchSoid;
			MemberSoid = document.MemberSoid;
			Year = document.Year;
			YearInCollege = document.YearInCollege;
			AdvisorSoid = document.AdvisorSoid;
			DocumentName = document.DocumentName;
			MailedOn = document.MailedOn;
			EmailedOn = document.EmailedOn;
			Content = document.Content;
			EmailSentSoid = document.EmailSentSoid;
			ViewedOn = document.ViewedOn;
			CompletedOn = document.CompletedOn;
			RepliedOn = document.RepliedOn;
			DueOn = document.DueOn;
			DueDate = document.DueDate;
			Reference = document.Reference;

		}
	}
}
