using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MigraDoc;
using MigraDoc.DocumentObjectModel.Shapes;
using PdfSharp;
using PdfSharp.Pdf;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class PdfSelectionStudentSheetBase : PdfWriter
	{
		protected CommonLayer.Data.Model.Nomination.Application _application;

		public PdfSelectionStudentSheetBase(params string[] folderNames) : base(folderNames)
		{
		}

		/// <summary>
		///
		/// </summary>
		public override void TestDocument()
		{
			base.TestDocument();
			var pageSetup = _document.DefaultPageSetup.Clone();
			pageSetup.Orientation = Orientation.Portrait;
			pageSetup.PageWidth = new Unit(8.5, UnitType.Inch);
			pageSetup.PageHeight = new Unit(17, UnitType.Inch);
			pageSetup.TopMargin = new Unit(1.0f, UnitType.Inch);
			pageSetup.RightMargin = new Unit(0.25f, UnitType.Inch);
			pageSetup.BottomMargin = new Unit(0.25f, UnitType.Inch);
			pageSetup.LeftMargin = new Unit(0.25f, UnitType.Inch);
			pageSetup.HeaderDistance = new Unit(0.2f, UnitType.Inch);
			_document.LastSection.PageSetup = pageSetup;
			SetStyles();
		}

		/// <summary>
		/// Adds the page header with title and rank
		/// </summary>
		protected void AddPageHeader()
		{
			var headerTable = new Table();
			headerTable.Borders.Visible = false;
			headerTable.AddColumn(new Unit(6.5, UnitType.Inch));
			headerTable.AddColumn(new Unit(1.5, UnitType.Inch));
			var row = headerTable.AddRow();
			var titleCell = row.Cells[0];
			var titleParagraph = titleCell.AddParagraph();
			titleParagraph.AddText("THE NORTHERN CALIFORNIA SCHOLARSHIP FOUNDATIONS");
			titleParagraph.Style = "PageHeader";
			titleParagraph.Format.Alignment = ParagraphAlignment.Left;
			var subTitleParagraph = titleCell.AddParagraph();
			subTitleParagraph.AddText(string.Format("{0} SELECTION STUDENT SHEET", _year));
			subTitleParagraph.Style = "PageSubTitle";
			subTitleParagraph.Format.Alignment = ParagraphAlignment.Left;
			var rankCell = row.Cells[1];
			rankCell.VerticalAlignment = MigraDoc.DocumentObjectModel.Tables.VerticalAlignment.Center;
			var rankParagraph = rankCell.AddParagraph();
			rankParagraph.AddFormattedText($"{_application.Rank}", "RankStyle");
			_document.LastSection.Add(headerTable);
			_document.LastSection.AddParagraph(); // spacing after header
		}

		/// <summary>
		/// 
		/// </summary>
		public void BuildApplicationPage()
		{
			AddPageHeader();
			#region Applicant
			var section = new DataSection() { Title = "Personal Information" };
			section.AddDataPoint("First Name", _application.NameFirst);
			section.AddDataPoint("Last Name", _application.NameLast);
			section.AddDataPoint("Address", _application.Address, true);
			section.AddDataPoint("Phone Number", $"[{_application.PhoneType}] {_application.PhoneNumber}", true);
			section.AddDataPoint("Email Address", _application.EmailAddress);
			section.AddDataPoint("Birth Date", _application.ApplicationSelf.BirthdayDate, true);
			section.AddDataPoint("Birth Place", _application.ApplicationSelf.BirthPlace);
			section.AddDataPoint("Gender", _application.ApplicationSelf.GenderName);
			section.AddDataPoint("Marital Status", _application.ApplicationSelf.MaritalStatus);
			section.AddDataPoint("School Name", _application.SchoolName, true);
			section.AddDataPoint("Graduated On", _application.ApplicationSelf.GraduationDate);
			WriteSection(section); //G. Error
			section = new DataSection() { Title = "Goals" };
			section.AddDataPoint("University", _application.ApplicationSelf.University, true);
			section.AddDataPoint("Enrollment On", _application.ApplicationSelf.EnrollmentDate);
			section.AddDataPoint("Major", _application.ApplicationSelf.Major);
			section.AddDataPoint("Profession", _application.ApplicationSelf.Profession);
			WriteSection(section);
			section = new DataSection() { Title = "Activities" };
			section.AddDataPoint("Clubs", _application.ApplicationSelf.Clubs, true);
			section.AddDataPoint("Student Body Offices", _application.ApplicationSelf.StudentBodyOffices, true);
			section.AddDataPoint("Music And Drama", _application.ApplicationSelf.MusicAndDrama, true);
			section.AddDataPoint("Sports", _application.ApplicationSelf.Sports, true);
			section.AddDataPoint("Church Activities", _application.ApplicationSelf.ChurchActivities, true);
			section.AddDataPoint("Community", _application.ApplicationSelf.Community, true);
			section.AddDataPoint("Other", _application.ApplicationSelf.Other, true);
			section.AddDataPoint("Job", _application.ApplicationSelf.Job, true);
			section.AddDataPoint("Job Hrs Per Week", _application.ApplicationSelf.JobHrsPerWeek);
			WriteSection(section);
			section = new DataSection() { Title = "Financials" };
			section.AddDataPoint("Assets", _application.ApplicationSelf.Assets.ToString("#,##0.00"), true);
			section.AddDataPoint("Applications", _application.ApplicationSelf.Applications, true);
			section.AddDataPoint("Scholarship Granted", _application.ApplicationSelf.ScholarshipGrantedFlag);
			section.AddDataPoint("Scholarship Amount", _application.ApplicationSelf.ScholarshipAmount.ToString("#,##0.00"));
			section.AddDataPoint("Scholarship Renewable", _application.ApplicationSelf.ScholarshipRenewableFlag);
			section.AddDataPoint("Other Source?", _application.ApplicationSelf.IsOtherSourceFlag, true);
			section.AddDataPoint("Other Source", _application.ApplicationSelf.OtherSource);
			WriteSection(section);
			#endregion
			#region Parents
			section = new DataSection() { Title = "Parents" };
			section.AddDataPoint("Marital Status", _application.ApplicationParents.ParentMaritalStatus, true);
			section.AddDataPoint("Joint AGI", _application.ApplicationParents.JointAGI.ToString("#,##0.00"));
			section.AddDataPoint("Monthly Income :", null, true);
			section.AddDataPoint("Welfare", _application.ApplicationParents.MoIncWelfare.ToString("#,##0.00"), true);
			section.AddDataPoint("AFDC", _application.ApplicationParents.MoIncAFDC.ToString("#,##0.00"));
			section.AddDataPoint("Pension", _application.ApplicationParents.MoIncPension.ToString("#,##0.00"));
			section.AddDataPoint("Investments", _application.ApplicationParents.MoIncInvestments.ToString("#,##0.00"));
			section.AddDataPoint("Worker Comp", _application.ApplicationParents.MoIncWorkerComp.ToString("#,##0.00"));
			section.AddDataPoint("Child Support", _application.ApplicationParents.MoIncChildSupport.ToString("#,##0.00"));
			section.AddDataPoint("Other", _application.ApplicationParents.MoIncOther.ToString("#,##0.00"));
			section.AddDataPoint("Other Detail", _application.ApplicationParents.MoInOtherDetail, true);
			section.AddDataPoint("Home Status", _application.ApplicationParents.HomeStatus, true);
			section.AddDataPoint("Home Value", _application.ApplicationParents.HomeValue.ToString("#,##0.00"));
			section.AddDataPoint("Mortgage", _application.ApplicationParents.Mortgage.ToString("#,##0.00"));
			section.AddDataPoint("Yearly Contribution", _application.ApplicationParents.YearlyContribution.ToString("#,##0.00"));
			section.AddDataPoint("Need Comment", _application.ApplicationParents.NeedComment, true);
			WriteSection(section);
			section = new DataSection() { Title = "Parent #1" };
			section.AddDataPoint("Name", _application.ApplicationParents.FatherName, true);
			section.AddDataPoint("Birth Place", _application.ApplicationParents.FatherBirthPlace);
			section.AddDataPoint("US Citizen", _application.ApplicationParents.FatherCitizenship);
			section.AddDataPoint("Address", _application.ApplicationParents.FatherAddress, true);
			section.AddDataPoint("Phone Number", _application.ApplicationParents.FatherPhoneNumber);
			section.AddDataPoint("Profession", _application.ApplicationParents.FatherProfession, true);
			section.AddDataPoint("Gross Income", _application.ApplicationParents.FatherAGI.ToString("#,##0.00"));
			section.AddDataPoint("Electronic Signature", _application.ApplicationParents.FatherSignFlag, true);
			section.AddDataPoint("Signed By", _application.ApplicationParents.FatherSignedName);
			section.AddDataPoint("Signed On", _application.ApplicationParents.FatherSignDate);
			WriteSection(section);
			section = new DataSection() { Title = "Parent #2" };
			section.AddDataPoint("Name", _application.ApplicationParents.MotherName, true);
			section.AddDataPoint("Birth Place", _application.ApplicationParents.MotherBirthPlace);
			section.AddDataPoint("US Citizen", _application.ApplicationParents.MotherCitizenship);
			section.AddDataPoint("Address", _application.ApplicationParents.MotherAddress, true);
			section.AddDataPoint("Phone Number", _application.ApplicationParents.MotherPhoneNumber);
			section.AddDataPoint("Profession", _application.ApplicationParents.MotherProfession, true);
			section.AddDataPoint("Gross Income", _application.ApplicationParents.MotherAGI.ToString("#,##0.00"));
			section.AddDataPoint("Electronic Signature", _application.ApplicationParents.MotherSignFlag, true);
			section.AddDataPoint("Signed By", _application.ApplicationParents.MotherSignedName);
			section.AddDataPoint("Signed On", _application.ApplicationParents.MotherSignDate);
			WriteSection(section);
			#endregion
			#region Dependents
			section = new DataSection() { Title = "Dependents" };
			WriteSection(section);
			if (_application.ApplicationDependents == null || _application.ApplicationDependents.Count == 0)
			{
				var p = new Paragraph();
				p.AddFormattedText("No dependents", "Value");
				_document.LastSection.Add(p);
			}
			else
			{
				var tbl = AddTable(1.5f, 1.0f, 0.8f, 0.7f, 0.7f, 3.0f);
				AddCellParagraph(tbl, 0, 1, "Full Name", "THead");
				AddCellParagraph(tbl, 0, 2, "Relationship", "THead");
				AddCellParagraph(tbl, 0, 3, "Birth Year", "THead");
				AddCellParagraph(tbl, 0, 4, "Father %", "THead");
				AddCellParagraph(tbl, 0, 5, "Mother %", "THead");
				AddCellParagraph(tbl, 0, 6, "Comment", "THead");
				int index = 1;
				foreach (var dependent in _application.ApplicationDependents)
				{
					AddCellParagraph(tbl, index, 1, dependent.FullName);
					AddCellParagraph(tbl, index, 2, dependent.Relationship);
					AddCellParagraph(tbl, index, 3, dependent.BirthYear.ToString());
					AddCellParagraph(tbl, index, 4, dependent.FatherDegree.ToString());
					AddCellParagraph(tbl, index, 5, dependent.MotherDegree.ToString());
					AddCellParagraph(tbl, index, 6, dependent.Comment ?? "");
					index++;
				}
			}
			#endregion
		}

		/// <summary>
		/// 
		/// </summary>
		protected void SetStyles()
		{
			_document.Styles["Normal"].ParagraphFormat.SpaceAfter = Unit.FromPoint(3);
			_document.Styles["Normal"].ParagraphFormat.SpaceBefore = Unit.Zero;
			_document.Styles["Normal"].Font.Name = "Verdana";
			//_document.Styles["Normal"].ParagraphFormat.LineSpacing = Unit.FromPoint(13);
			_document.Styles["Normal"].ParagraphFormat.KeepTogether = true;
			//_document.Styles["Normal"].ParagraphFormat.;
			_document.Styles["Normal"].ParagraphFormat.Font.Size = Unit.FromPoint(8.5);

			var style = _document.Styles.AddStyle("SectionHeader", "Normal");
			//style.Font.Name = "Arial";
			style.Font.Size = Unit.FromPoint(11);
			style.Font.Bold = false;
			style.Font.Color = Color.Parse("black");
			style.ParagraphFormat.Alignment = ParagraphAlignment.Left;

			style = _document.Styles.AddStyle("PageHeader", "Normal");
			style.Font.Name = "Arial";
			style.Font.Size = 14;
			style.Font.Bold = true;
			style.Font.Color = Color.Parse("black");
			style.ParagraphFormat.Alignment = ParagraphAlignment.Center;

			style = _document.Styles.AddStyle("PageSubTitle", "Normal");
			style.Font.Name = "Arial";
			style.Font.Size = 12;
			style.Font.Bold = true;
			style.ParagraphFormat.Alignment = ParagraphAlignment.Center;

			style = _document.Styles.AddStyle("RankStyle", "Normal");
			style.Font.Name = "Arial";
			style.Font.Size = 24;
			style.Font.Bold = true;
			style.Font.Color = Colors.Black;
			style.ParagraphFormat.Alignment = ParagraphAlignment.Right;

			style = _document.Styles.AddStyle("ReportCellTitle", "Normal");
			style.Font.Name = "Arial";
			style.Font.Size = 10;
			style.Font.Bold = true;
			style.ParagraphFormat.SpaceBefore = new Unit(0.02f, UnitType.Inch);

			style = _document.Styles.AddStyle("ReportCellTitleRight", "ReportCellTitle");
			style.ParagraphFormat.Alignment = ParagraphAlignment.Right;

			style = _document.Styles.AddStyle("ReportCellTitleLight", "ReportCellTitle");
			style.Font.Bold = false;

			style = _document.Styles.AddStyle("ReportCellTitleCenter", "ReportCellTitle");
			style.ParagraphFormat.Alignment = ParagraphAlignment.Center;

			style = _document.Styles.AddStyle("ReportCellTitleCenterThick", "ReportCellTitleCenter");

			style = _document.Styles.AddStyle("ReportCell", "Normal");
			style.Font.Name = "Arial";
			style.Font.Size = 9;
			style.Font.Bold = false;
			//style.ParagraphFormat.SpaceBefore = new Unit(0.02f, UnitType.Inch);

			// Label
			style = _document.Styles.AddStyle("Label", "Normal");
			style.ParagraphFormat.Font.Color = Colors.Gray;
			style.ParagraphFormat.Font.Size = Unit.FromPoint(7.5);

			// Value
			style = _document.Styles.AddStyle("Value", "Normal");
			style.ParagraphFormat.Font.Color = Colors.Black;
			style.ParagraphFormat.Font.Size = Unit.FromPoint(8.5);

			// THead
			style = _document.Styles.AddStyle("THead", "Normal");
			style.ParagraphFormat.Font.Color = Colors.Gray;
			style.ParagraphFormat.Font.Size = Unit.FromPoint(7.5);
			style.ParagraphFormat.SpaceAfter = Unit.FromPoint(3);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="section"></param>
		protected void WriteSection(DataSection section)
		{
			if (!section.Title.IsNullOrEmpty())
			{
				var p = new Paragraph();
				p.AddFormattedText(section.Title, "SectionHeader");
				_document.LastSection.Add(p);
			}
			foreach (var line in section.Lines)
				WriteLine(line);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="line"></param>
		protected void WriteLine(Line line)
		{
			var p = new Paragraph();
			foreach (var dataPoint in line.DataPoints)
			{
				p.AddFormattedText(dataPoint.Label, "Label");
				p.AddFormattedText(" ");
				p.AddFormattedText(dataPoint.Value, "Value");
				p.AddFormattedText("     ");
			}
			_document.LastSection.Add(p);
			//_document.LastSection.AddParagraph(Environment.NewLine);
		}

		protected class DataSection
		{
			public string Title { set; get; }
			public List<Line> Lines { set; get; } = new List<Line>();

			/// <summary>
			///
			/// </summary>
			/// <param name="label"></param>
			/// <param name="value"></param>
			/// <param name="prependLineBreak"></param>
			public void AddDataPoint(string label, string value, bool prependLineBreak = false)
			{
				if (Lines.Count == 0 || prependLineBreak)
					Lines.Add(new Line());
				var line = Lines.Last();
				line.DataPoints.Add(new DataPoint() { Label = label, Value = (value ?? "") });
			}
		}

		protected class Line
		{
			public List<DataPoint> DataPoints { set; get; } = new List<DataPoint>();
		}

		protected class DataPoint
		{
			public string Label { set; get; }
			public string Value { set; get; }
		}
	}
}
