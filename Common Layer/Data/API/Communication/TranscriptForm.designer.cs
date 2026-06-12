using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class TranscriptForm : Model
	{
		public string DocumentSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public float GPA { set; get; }
		public DateTime? SentOn { set; get; }
		public string Notes { set; get; }


		public TranscriptForm() { }

		public TranscriptForm(Data.Model.Communication.TranscriptForm transcriptForm)
		{
			Soid = transcriptForm.Soid;
			CreatedOn = transcriptForm.CreatedOn;
			CreatedBy = transcriptForm.CreatedBy;
			CreatedID = transcriptForm.CreatedID;
			CreatedAt = transcriptForm.CreatedAt;
			DocumentSoid = transcriptForm.DocumentSoid;
			MemberSoid = transcriptForm.MemberSoid;
			MemberName = transcriptForm.MemberName;
			GPA = transcriptForm.GPA;
			SentOn = transcriptForm.SentOn;
			Notes = transcriptForm.Notes;

		}
	}
}
