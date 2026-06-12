using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using MigraDoc;
using MigraDoc.DocumentObjectModel.Shapes;
using PdfSharp;
using PdfSharp.Pdf;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class PdfInterviewEvaluationForm_0 : PdfWriter
	{
		private float _lineHeight = 0.24f;

		public PdfInterviewEvaluationForm_0(params string[] folderNames) : base(folderNames)
		{
			FileName = "Interview Evaluation Form" + string.Format(" {0:yyyy-MM-dd-HH-mm-ss}", DateTime.Now);
		}

		public override void TestDocument()
		{
			base.TestDocument();
			var pageSetup = _document.DefaultPageSetup.Clone();
			pageSetup.PageFormat = PageFormat.A0;
			pageSetup.Orientation = Orientation.Landscape;
			pageSetup.TopMargin = Unit.FromInch(0.2);
			pageSetup.BottomMargin = Unit.FromInch(0.2);
			pageSetup.LeftMargin = Unit.FromInch(0.2);
			pageSetup.RightMargin = Unit.FromInch(0.2);
			_document.LastSection.PageSetup = pageSetup;
			var mgrCandidates = new DataAccessLayer.Nomination.CandidateManager();
			var candidates = mgrCandidates.GetCandidateList().Where(c => c.Year == _year).Take(2);
			SetStyles();
			foreach (var candidate in candidates)
			{
				_document.LastSection.AddPageBreak();
				CreatePage(candidate);
			}
			SaveFile();
		}

		private void CreatePage(CommonLayer.Data.Model.Nomination.Candidate candidate)
		{
			var mgrApplications = new DataAccessLayer.Nomination.ApplicationManager();
			var application = mgrApplications.GetApplication(candidate.ApplicationSoid);
			var titleFrame = _document.LastSection.AddTextFrame();
			titleFrame.RelativeHorizontal = RelativeHorizontal.Margin;
			titleFrame.RelativeVertical = RelativeVertical.Margin;
			titleFrame.Top = "0.1in";
			titleFrame.Left = ShapePosition.Left;
			titleFrame.Width = "10in";
			titleFrame.Height = "0.5in";
			var titleParagraph = titleFrame.AddParagraph();
			titleParagraph.AddText("THE NORTHERN CALIFORNIA SCHOLARSHIP FOUNDATIONS");
			titleParagraph.Style = "PageHeader";
			var subTitleParagraph = titleFrame.AddParagraph();
			subTitleParagraph.AddText(string.Format($"{_year} INTERVIEW EVALUATION FORM"));
			subTitleParagraph.Style = "PageSubTitle";

			#region Candidate
			var candidateFrame = _document.LastSection.AddTextFrame();
			candidateFrame.Height = new Unit(0.6f, UnitType.Inch);
			candidateFrame.Left = ShapePosition.Left;
			candidateFrame.RelativeHorizontal = RelativeHorizontal.Margin;
			candidateFrame.RelativeVertical = RelativeVertical.Margin;
			candidateFrame.Top = new Unit(0.5f, UnitType.Inch);
			candidateFrame.Width = new Unit(8.5f, UnitType.Inch);
			//candidateFrame.FillFormat.Color = new Color(204, 204, 204);
			var candidateTable = new Table();
			candidateTable.AddColumn(Unit.FromInch(1.80f)).Format.Alignment = ParagraphAlignment.Left;
			candidateTable.AddColumn(Unit.FromInch(5.50f)).Format.Alignment = ParagraphAlignment.Left;
			candidateTable.AddColumn(Unit.FromInch(1.20f)).Format.Alignment = ParagraphAlignment.Left;
			candidateTable.AddColumn(Unit.FromInch(2.10f)).Format.Alignment = ParagraphAlignment.Left;
			candidateFrame.Add(candidateTable);
			AddCellParagraph(candidateTable, 0, 0, "Rank / Name / High School").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 0, 0, "SAT / GPA / College / Major / Career").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 0, 1, "Activities / Work").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 0, 2, "Family Income").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 0, 2, "$ / Yr. Available").Style = "ReportCellTitle";
			candidateTable.Rows[0].Height = Unit.FromInch(0.75);
			candidateTable.Rows[0].HeightRule = RowHeightRule.Exactly;
			AddCellParagraph(candidateTable, 1, 0, FormatContent(candidate.Rank + " - " + application.NameFirst + " " + application.NameLast)).Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 0, FormatContent(application.SchoolName)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, FormatContent(application.AddrCity)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, FormatContent(application.SATTotal.ToString())).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, FormatContent(string.Format("{0} / {1}", application.GPAWeighted, application.GPANonWeighted))).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, FormatContent(application.ApplicationSelf.University)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, FormatContent(application.ApplicationSelf.Major)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, FormatContent(application.ApplicationSelf.Profession)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, "Masonic Affiliation").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 0, FormatContent(application.ApplicationSelf.MasonicRelatives, "NONE")).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 1, "[Offices] - " + FormatContent(application.ApplicationSelf.StudentBodyOffices)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 1, "[Community] - " + FormatContent(application.ApplicationSelf.Community)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 1, "[Clubs] - " + FormatContent(application.ApplicationSelf.Clubs)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 1, "[Arts] - " + FormatContent(application.ApplicationSelf.MusicAndDrama)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 1, "[Sports] - " + FormatContent(application.ApplicationSelf.Sports)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 1, "[Church] - " + FormatContent(application.ApplicationSelf.ChurchActivities)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 2, "Total AGI").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 2, FormatContent(string.Format(CultureInfo.InvariantCulture, "$ {0:#,##0.00}", application.ApplicationParents.FatherAGI + application.ApplicationParents.MotherAGI))).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 2, "Contributions").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 2, FormatContent(string.Format("$ {0:#,##0.00}", application.ApplicationParents.YearlyContribution))).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 2, FormatContent(string.Format("$ {0:#,##0.00}", application.ApplicationSelf.OtherSource))).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 3, "Parents' Professions").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 3, "F: " + application.ApplicationParents.FatherProfession).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 3, "M: " + application.ApplicationParents.MotherProfession).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 3, "Marital Status").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 3, FormatContent(application.ApplicationParents.ParentMaritalStatus)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 3, "Dependents").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 3, string.Format("{0} Deps", application.ApplicationDependents.Count)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 3, "Support Amount").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 3, "F: " + application.ApplicationParents.FatherSupportAmount).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 3, "M: " + application.ApplicationParents.MotherSupportAmount).Style = "ReportCell";
			candidateTable[1, 0].Row.Height = new Unit(4f, UnitType.Inch);
			candidateTable[1, 0].Row.HeightRule = RowHeightRule.Exactly;
			#region Thin Borders
			for (int i = 0; i < candidateTable.Rows.Count; i++)
			{
				for (int j = 0; j < candidateTable.Columns.Count; j++)
				{
					AddBorder(candidateTable, i, j, new Color(0, 0, 0), 1.0f);
				}
			}
			#endregion
			#region Thick Borders
			for (int i = 0; i < candidateTable.Rows.Count; i++)
			{
				AddBorder(candidateTable, i, 0, new Color(0, 0, 0), .0f, .0f, .0f, 2.0f);
				AddBorder(candidateTable, i, candidateTable.Columns.Count - 1, new Color(0, 0, 0), .0f, 2.0f, .0f, .0f);
			}
			for (int j = 0; j < candidateTable.Columns.Count; j++)
			{
				candidateTable[0,j].Shading.Color = new Color(204, 204, 204);
				AddBorder(candidateTable, 0, j, new Color(0, 0, 0), 2.0f, .0f, .0f, .0f);
				AddBorder(candidateTable, candidateTable.Rows.Count - 1, j, new Color(0, 0, 0), .0f, .0f, 2.0f, .0f);
			}
			//candidateTable[2, 0].Shading.Color = new Color(204, 204, 204);
			#endregion
			#endregion

			#region Cartouche	
			var reportFrame = _document.LastSection.AddTextFrame();
			reportFrame.Height = new Unit(6.00f, UnitType.Inch);
			reportFrame.Left = ShapePosition.Left;
			reportFrame.RelativeHorizontal = RelativeHorizontal.Margin;
			reportFrame.RelativeVertical = RelativeVertical.Margin;
			reportFrame.Top = new Unit(3f, UnitType.Inch);
			reportFrame.Width = new Unit(8.5f, UnitType.Inch);
			reportFrame.FillFormat.Color = new Color(255, 255, 255);
			var reportTable = new Table();
			reportTable.AddColumn(Unit.FromInch(2.30)).Format.Alignment = ParagraphAlignment.Left;
			reportTable.AddColumn(Unit.FromInch(1.10)).Format.Alignment = ParagraphAlignment.Left;
			reportTable.AddColumn(Unit.FromInch(1.10)).Format.Alignment = ParagraphAlignment.Left;
			reportTable.AddColumn(Unit.FromInch(1.10)).Format.Alignment = ParagraphAlignment.Left;
			reportTable.AddColumn(Unit.FromInch(1.10)).Format.Alignment = ParagraphAlignment.Left;
			reportTable.AddColumn(Unit.FromInch(0.20)).Format.Alignment = ParagraphAlignment.Left;
			reportTable.AddColumn(Unit.FromInch(1.00)).Format.Alignment = ParagraphAlignment.Left;
			reportTable.AddColumn(Unit.FromInch(2.70)).Format.Alignment = ParagraphAlignment.Left;
			reportFrame.Add(reportTable);
			#region Table 1
			AddCellParagraph(reportTable, 0, 0, "PERSONAL QUALIFICATIONS").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 0, 1, "OUTSTANDING").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 0, 2, "GOOD").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 0, 3, "AVERAGE").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 0, 4, "BELOW AVG").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 1, 0, "");
			reportTable[0, 0].MergeDown = 1;
			reportTable[0, 1].MergeDown = 1;
			reportTable[0, 2].MergeDown = 1;
			reportTable[0, 3].MergeDown = 1;
			reportTable[0, 4].MergeDown = 1;
			reportTable[0, 0].VerticalAlignment = VerticalAlignment.Center;
			reportTable[0, 1].VerticalAlignment = VerticalAlignment.Center;
			reportTable[0, 2].VerticalAlignment = VerticalAlignment.Center;
			reportTable[0, 3].VerticalAlignment = VerticalAlignment.Center;
			reportTable[0, 4].VerticalAlignment = VerticalAlignment.Center;
			reportTable.Rows[0].Height = Unit.FromInch(0.15);
			reportTable.Rows[0].HeightRule = RowHeightRule.Exactly;
			AddCellParagraph(reportTable, 2, 0, "Appearance").Style = "ReportCell";
			AddCellParagraph(reportTable, 3, 0, "Enthousiasm for Chosen Field").Style = "ReportCell";
			AddCellParagraph(reportTable, 4, 0, "Leadership Potential").Style = "ReportCell";
			AddCellParagraph(reportTable, 5, 0, "Health").Style = "ReportCell";
			AddCellParagraph(reportTable, 6, 0, "Other").Style = "ReportCell";
			AddCellParagraph(reportTable, 7, 0, "Overall Personal Qualifications").Style = "ReportCell";
			#region Thin Borders
			for (int i = 0; i < 8; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					AddBorder(reportTable, i, j, new Color(0, 0, 0), 1.0f);
					reportTable[i, j].Format.Alignment = ParagraphAlignment.Center;
				}
			}
			reportTable.Rows[1].Height = Unit.FromInch(0.15);
			reportTable.Rows[1].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[2].Height = Unit.FromInch(0.15);
			reportTable.Rows[2].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[3].Height = Unit.FromInch(0.15);
			reportTable.Rows[3].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[4].Height = Unit.FromInch(0.15);
			reportTable.Rows[4].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[5].Height = Unit.FromInch(0.15);
			reportTable.Rows[5].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[6].Height = Unit.FromInch(0.15);
			reportTable.Rows[6].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[7].Height = Unit.FromInch(0.15);
			reportTable.Rows[7].HeightRule = RowHeightRule.Exactly;
			#endregion
			#region Thick Borders
			for (int j = 0; j < 5; j++)
			{
				reportTable[0, j].Shading.Color = new Color(204, 204, 204);
				AddBorder(reportTable, 0, j, new Color(0, 0, 0), 1.5f, .0f, .0f, .0f);
				AddBorder(reportTable, 7, j, new Color(0, 0, 0), .0f, .0f, 1.5f, .0f);
			}
			for (int i = 0; i < 8; i++)
			{
				reportTable[i, 0].Shading.Color = new Color(204, 204, 204);
				AddBorder(reportTable, i, 0, new Color(0, 0, 0), .0f, .0f, .0f, 1.5f);
				AddBorder(reportTable, i, 4, new Color(0, 0, 0), .0f, 1.5f, .0f, .0f);
			}
			#endregion
			#endregion
			#region Table 2
			AddCellParagraph(reportTable, 8, 0, "FINANCIAL NEED").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 8, 1, "AMOUNT").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 8, 2, "RENEWABLE?").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 9, 0, "");
			reportTable[8, 0].MergeDown = 1;
			reportTable[8, 1].MergeDown = 1;
			reportTable[8, 2].MergeDown = 1;
			reportTable[8, 2].MergeRight = 1;
			reportTable.Rows[8].Height = Unit.FromInch(0.10);
			reportTable.Rows[8].HeightRule = RowHeightRule.Exactly;
			AddCellParagraph(reportTable, 11, 0, "Cal Grant?   YES     NO").Style = "ReportCellTitleLight";
			AddCellParagraph(reportTable, 11, 0, "Name(s) of Private Scholarship(s):").Style = "ReportCellTitleLight";
			AddCellParagraph(reportTable, 12, 0, "1.").Style = "ReportCellTitleLight";
			AddCellParagraph(reportTable, 13, 0, "2.").Style = "ReportCellTitleLight";
			AddCellParagraph(reportTable, 14, 0, "3.").Style = "ReportCellTitleLight";
			AddCellParagraph(reportTable, 15, 0, "Other:").Style = "ReportCellTitleLight";
			AddCellParagraph(reportTable, 16, 0, "TOTAL FINANCIAL NEED").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 17, 0, "");
			reportTable[16, 0].MergeDown = 1;
			reportTable[16, 0].VerticalAlignment = VerticalAlignment.Center;
			AddCellParagraph(reportTable, 16, 1, "VERY GREAT").Style = "ReportCellTitleCenter";
			AddCellParagraph(reportTable, 16, 2, "GREAT").Style = "ReportCellTitleCenter";
			AddCellParagraph(reportTable, 16, 3, "SOME").Style = "ReportCellTitleCenter";
			#region Thin Borders
			for (int i = 8; i < 18; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					AddBorder(reportTable, i, j, new Color(0, 0, 0), 1.0f);
				}
			}
			reportTable.Rows[9].Height = Unit.FromInch(0.15);
			reportTable.Rows[9].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[10].Height = Unit.FromInch(0.15);
			reportTable.Rows[10].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[11].Height = Unit.FromInch(0.15);
			reportTable.Rows[11].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[12].Height = Unit.FromInch(0.15);
			reportTable.Rows[12].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[13].Height = Unit.FromInch(0.15);
			reportTable.Rows[13].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[14].Height = Unit.FromInch(0.15);
			reportTable.Rows[14].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[15].Height = Unit.FromInch(0.15);
			reportTable.Rows[15].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[16].Height = Unit.FromInch(0.15);
			reportTable.Rows[16].HeightRule = RowHeightRule.Exactly;
			reportTable.Rows[17].Height = Unit.FromInch(0.15);
			reportTable.Rows[17].HeightRule = RowHeightRule.Exactly;
			#endregion
			#region Thick Borders
			for (int j = 0; j < 4; j++)
			{
				reportTable[9, j].Shading.Color = new Color(204, 204, 204);
				reportTable[16, j].Shading.Color = new Color(204, 204, 204);
				AddBorder(reportTable, 9, j, new Color(0, 0, 0), 1.5f, .0f, .0f, .0f);
				AddBorder(reportTable, 17, j, new Color(0, 0, 0), .0f, .0f, 1.5f, .0f);
			}
			for (int i = 9; i < 18; i++)
			{
				AddBorder(reportTable, i, 0, new Color(0, 0, 0), .0f, .0f, .0f, 1.5f);
				AddBorder(reportTable, i, 3, new Color(0, 0, 0), .0f, 1.5f, .0f, .0f);
			}
			#endregion
			#endregion
			#region Table 3
			AddCellParagraph(reportTable, 19, 0, "OVERALL SCHOLASTIC POTENTIAL").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 19, 1, "OUTSTANDING").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 19, 2, "GOOD").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 19, 3, "AVERAGE").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 19, 4, "BELOW AVG").Style = "ReportCellTitleCenterThick";
			AddCellParagraph(reportTable, 20, 0, "");
			AddCellParagraph(reportTable, 21, 0, "");
			reportTable.Rows[19].Height = Unit.FromInch(0.10);
			reportTable.Rows[19].HeightRule = RowHeightRule.Exactly;
			reportTable[19, 0].MergeDown = 1;
			reportTable[19, 1].MergeDown = 1;
			reportTable[19, 2].MergeDown = 1;
			reportTable[19, 3].MergeDown = 1;
			reportTable[19, 4].MergeDown = 1;
			reportTable[19, 0].VerticalAlignment = VerticalAlignment.Center;
			reportTable[19, 1].VerticalAlignment = VerticalAlignment.Center;
			reportTable[19, 2].VerticalAlignment = VerticalAlignment.Center;
			reportTable[19, 3].VerticalAlignment = VerticalAlignment.Center;
			reportTable[19, 4].VerticalAlignment = VerticalAlignment.Center;
			#region Thin borders
			for (int i = 19; i < 21; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					AddBorder(reportTable, i, j, new Color(0, 0, 0), 1.0f);
				}
			}
			#endregion
			#region Thick Borders
			for (int j = 0; j < 5; j++)
			{
				reportTable[19, j].Shading.Color = new Color(204, 204, 204);
				AddBorder(reportTable, 19, j, new Color(0, 0, 0), 1.5f, .0f, .0f, .0f);
				AddBorder(reportTable, 21, j, new Color(0, 0, 0), .0f, .0f, 1.5f, .0f);
			}
			AddBorder(reportTable, 19, 0, new Color(0, 0, 0), .0f, .0f, .0f, 1.5f);
			AddBorder(reportTable, 19, 4, new Color(0, 0, 0), .0f, 1.5f, .0f, .0f);
			AddBorder(reportTable, 19, 4, new Color(0, 0, 0), .0f, 1.5f, .0f, .0f);
			#endregion
			#endregion
			#region Notes
			AddCellParagraph(reportTable, 0, 6, "NOTES").Style = "ReportCellTitle";
			AddCellParagraph(reportTable, 16, 6, "FINAL RANK").Style = "ReportCellTitle";
			reportTable[17, 6].MergeDown = 1;
			reportTable[17, 7].MergeDown = 1;
			reportTable[17, 6].VerticalAlignment = VerticalAlignment.Center;
			AddCellParagraph(reportTable, 19, 6, "Interviewer:").Style = "ReportCellTitle";
			AddCellParagraph(reportTable, 21, 6, "Interviewer:").Style = "ReportCellTitle";
			for (int i = 0; i < 17; i++)
			{
				reportTable[i, 6].MergeRight = 1;
				AddBorder(reportTable, i, 6, new Color(0, 0, 0), .0f, .0f, 1.0f, .0f);
			}
			reportTable[16, 6].Shading.Color = new Color(204, 204, 204);
			AddBorder(reportTable, 16, 6, new Color(0, 0, 0), 2.0f, .0f, 2.0f, 2.0f);
			AddBorder(reportTable, 16, 7, new Color(0, 0, 0), 2.0f, 2.0f, 2.0f, .0f);
			AddBorder(reportTable, 19, 7, new Color(0, 0, 0), .0f, .0f, 1.0f, .0f);
			AddBorder(reportTable, 21, 7, new Color(0, 0, 0), .0f, .0f, 1.0f, .0f);
			#endregion
			#endregion
		}

		private void SetStyles()
		{
			var style = _document.Styles.AddStyle("PageHeader", "Normal");
//			style.Font.Name = "Arial";
			style.Font.Size = 12;
			style.Font.Bold = true;
			style.Font.Color = Color.Parse("black");
			style.ParagraphFormat.SpaceAfter = 0;
			style.ParagraphFormat.Alignment = ParagraphAlignment.Center;

			style = _document.Styles.AddStyle("PageSubTitle", "Normal");
//			style.Font.Name = "Arial";
			style.Font.Size = 10;
			style.Font.Bold = true;
			style.ParagraphFormat.SpaceAfter = 0;
			style.ParagraphFormat.Alignment = ParagraphAlignment.Center;

			style = _document.Styles.AddStyle("ReportCellTitle", "Normal");
//			style.Font.Name = "Arial";
			style.Font.Size = 8;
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
//			style.Font.Name = "Arial";
			style.Font.Size = 7;
			style.Font.Bold = false;
			//style.ParagraphFormat.SpaceBefore = new Unit(0.02f, UnitType.Inch);
		}
	}
}
