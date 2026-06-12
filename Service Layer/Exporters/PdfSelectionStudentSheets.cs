using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using MigraDoc;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Tables;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class PdfSelectionStudentSheets : PdfSelectionStudentSheetBase
	{
		public PdfSelectionStudentSheets(params string[] folderNames) : base(folderNames)
		{
			FileName = $"Selection Student Sheets - {DateTime.Now:yyyy-MM-dd-HH-mm-ss}";
		}

		/// <summary>
		/// 
		/// </summary>
		public override void TestDocument()
		{
			base.TestDocument();
			var mgrApplication = new DataAccessLayer.Nomination.ApplicationManager();
			var applications = mgrApplication.GetApplicationList().Where(a => a.Year == DateTime.Today.Year && a.CompletedDate != null);
			foreach (var application in applications)
			{
				_application = application;
				base.BuildApplicationPage();
				_document.LastSection.AddPageBreak();
			}
			SaveFile();
		}

		/// <summary>
		/// 
		/// </summary>
		public virtual MemoryStream CreateApplicationSheets()
		{
			base.TestDocument();
			var mgrApplication = new DataAccessLayer.Nomination.ApplicationManager();
			var applications = mgrApplication.GetApplicationList().Where(a => a.Year == DateTime.Today.Year && a.CompletedDate != null);
			foreach (var application in applications)
			{
				_application = application;
				base.BuildApplicationPage();
				_document.LastSection.AddPageBreak();
			}
			return GetFile();
		}
	}
}
