using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MigraDoc;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Tables;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class PdfSelectionStudentSheet : PdfSelectionStudentSheetBase
	{
		public PdfSelectionStudentSheet(string applicationSoid, params string[] folderNames) : base(folderNames)
		{
			var mgrApplication = new DataAccessLayer.Nomination.ApplicationManager();
			_application = mgrApplication.GetApplication(applicationSoid);
			FileName = $"Selection Student Sheet - {_application.NameFull} - {DateTime.Now:yyyy-MM-dd-HH-mm-ss}";
		}

		public override void TestDocument()
		{
			base.TestDocument();
			base.BuildApplicationPage();
			SaveFile();
		}
	}
}
