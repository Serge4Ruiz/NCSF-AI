using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using MigraDoc;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Tables;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class PdfInterviewEvaluationForm : PdfWriter
	{
		private CommonLayer.Data.Model.Nomination.Application _application;

		public PdfInterviewEvaluationForm(params string[] folderNames) : base(folderNames)
		{
			FileName = "Interview Evaluation Form" + string.Format(" {0:yyyy-MM-dd-HH-mm-ss}", DateTime.Now);
		}

		/// <summary>
		/// 
		/// </summary>
		public override void TestDocument()
		{
			base.TestDocument();
			SetStyles();
			var pageSetup = _document.DefaultPageSetup.Clone();
			pageSetup.PageFormat = PageFormat.A0;
			pageSetup.Orientation = Orientation.Landscape;
			pageSetup.TopMargin = Unit.FromInch(0.2);
			pageSetup.BottomMargin = Unit.FromInch(0.2);
			pageSetup.LeftMargin = Unit.FromInch(0.2);
			pageSetup.RightMargin = Unit.FromInch(0.2);
			_document.LastSection.PageSetup = pageSetup;
			var mgrCandidates = new DataAccessLayer.Nomination.CandidateManager();
			var candidates = mgrCandidates.GetCandidateList().Where(c => c.Year == _year).OrderBy(c => c.Rank).ToList();
			bool isFirstPage = true;
			foreach (var candidate in candidates)
			{
				if (!isFirstPage)
					_document.LastSection.AddPageBreak();
				isFirstPage = false;
				CreatePage(candidate);
			}
			SaveFile();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="candidate"></param>
		private void CreatePage(CommonLayer.Data.Model.Nomination.Candidate candidate)
		{
			var mgrApplications = new DataAccessLayer.Nomination.ApplicationManager();
			try
			{
				_application = mgrApplications.GetApplication(candidate.ApplicationSoid) ?? new CommonLayer.Data.Model.Nomination.Application();
			}
			catch
			{
				_application = new CommonLayer.Data.Model.Nomination.Application();
			}
			CreateHeaderFrame(new HeaderData(candidate.Rank.ToString(), "PageRank"));
			CreateHeaderFrame(new HeaderData(candidate.FullName ?? "", "PageName"));
			var titleData = new HeaderData("THE NORTHERN CALIFORNIA SCHOLARSHIP FOUNDATIONS", "PageHeader");
			titleData.AddHeaderData($"{_year} INTERVIEW EVALUATION FORM", "PageSubTitle");
			CreateHeaderFrame(titleData);
			CreateCandidateInfo();
			CreateCartouche();
			CreateNotes();
			CreateCandidateAttributes();
			CreateSignatures();
		}

		private void CreateHeaderFrame(HeaderData data)
		{
			var frame = _document.LastSection.AddTextFrame();
			frame.RelativeHorizontal = RelativeHorizontal.Margin;
			frame.RelativeVertical = RelativeVertical.Margin;
			frame.Top = "0.1in";
			frame.Left = ShapePosition.Left;
			frame.Width = "10.5in";
			frame.Height = "0.5in";
			foreach (var paragraphData in data.ParagraphList)
			{
				var paragraph = frame.AddParagraph();
				paragraph.AddText(paragraphData.Content);
				paragraph.Style = paragraphData.StyleName;
			}
		}

		private void CreateCandidateInfo()
		{
			var candidateFrame = _document.LastSection.AddTextFrame();
			candidateFrame.Height = new Unit(0.6f, UnitType.Inch);
			candidateFrame.Left = ShapePosition.Left;
			candidateFrame.RelativeHorizontal = RelativeHorizontal.Margin;
			candidateFrame.RelativeVertical = RelativeVertical.Margin;
			candidateFrame.Top = new Unit(0.5f, UnitType.Inch);
			candidateFrame.Width = new Unit(8.5f, UnitType.Inch);
			//candidateFrame.FillFormat.Color = new Color(204, 204, 204);
			var candidateTable = new Table();
			candidateTable.AddColumn(Unit.FromInch(2.50f)).Format.Alignment = ParagraphAlignment.Left;
			candidateTable.AddColumn(Unit.FromInch(1.25f)).Format.Alignment = ParagraphAlignment.Left;
			candidateTable.AddColumn(Unit.FromInch(2.75f)).Format.Alignment = ParagraphAlignment.Left;
			candidateFrame.Add(candidateTable);
			AddCellParagraph(candidateTable, 0, 0, "Rank / Name / High School").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 0, 0, "SAT / GPA / College / Major / Career").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 0, 1, "Activities / Work").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 0, 2, "Family Income").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 0, 2, "$ / Yr. Available").Style = "ReportCellTitle";
			candidateTable.Rows[0].Height = Unit.FromInch(0.35);
			candidateTable.Rows[0].HeightRule = RowHeightRule.Exactly;
			AddCellParagraph(candidateTable, 1, 0, "School / City").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 0, _application.SchoolName ?? "").Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, _application.AddrCity ?? "").Style = "ReportCell";
			//AddCellParagraph(candidateTable, 1, 0, FormatContent(application.SATTotal.ToString())).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, $"GPA {_application.GPAWeighted.ToString("#.00")} / {_application.GPANonWeighted.ToString("#.00")}").Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, "University / Major / Profession").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 0, _application.ApplicationSelf?.University ?? "").Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, _application.ApplicationSelf?.Major ?? "").Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, _application.ApplicationSelf?.Profession ?? "").Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 0, "Masonic Affiliation").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 0, FormatContent(_application.ApplicationSelf?.MasonicRelatives, "NONE")).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 1, "Total AGI").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 1, FormatContent(string.Format(CultureInfo.InvariantCulture, "$ {0:#,##0.00}", (_application.ApplicationParents?.FatherAGI ?? 0) + (_application.ApplicationParents?.MotherAGI ?? 0)))).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 1, "Contributions").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 1, FormatContent(string.Format("$ {0:#,##0.00}", _application.ApplicationParents?.YearlyContribution ?? 0))).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 1, "Other Source").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 1, FormatContent(string.Format("$ {0:#,##0.00}", _application.ApplicationSelf?.OtherSource ?? "0"))).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 2, "Parents' Professions").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 2, "#1: " + (_application.ApplicationParents?.FatherProfession ?? "")).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 2, "#2: " + (_application.ApplicationParents?.MotherProfession ?? "")).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 2, "Marital Status").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 2, FormatContent(_application.ApplicationParents?.ParentMaritalStatus)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 2, "Dependents").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 2, string.Format("{0} Deps", _application.ApplicationDependents?.Count ?? 0)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 2, "Support Amount").Style = "ReportCellTitle";
			AddCellParagraph(candidateTable, 1, 2, string.Format("#1: $ {0:#,##0.00}", _application.ApplicationParents?.FatherSupportAmount ?? 0)).Style = "ReportCell";
			AddCellParagraph(candidateTable, 1, 2, string.Format("#2: $ {0:#,##0.00}", _application.ApplicationParents?.MotherSupportAmount ?? 0)).Style = "ReportCell";
			candidateTable[1, 0].Row.Height = new Unit(1.6f, UnitType.Inch);
			candidateTable[1, 0].Row.HeightRule = RowHeightRule.Exactly;
			AddInnerBorder(candidateTable);
			AddOutterBorder(candidateTable);
			//candidateTable[2, 0].Shading.Color = new Color(204, 204, 204);
		}

		private void CreateCandidateAttributes()
		{
			var frame = _document.LastSection.AddTextFrame();
			frame.Height = new Unit(6.0f, UnitType.Inch);
			frame.Left = new Unit(6.6f, UnitType.Inch);
			frame.RelativeHorizontal = RelativeHorizontal.Margin;
			frame.RelativeVertical = RelativeVertical.Margin;
			frame.Top = new Unit(0.5f, UnitType.Inch);
			frame.Width = new Unit(3.8f, UnitType.Inch);
			AddAttributeGroup(frame, "[Offices]", _application.ApplicationSelf?.StudentBodyOffices);
			AddAttributeGroup(frame, "[Community]", _application.ApplicationSelf?.Community);
			AddAttributeGroup(frame, "[Clubs]", _application.ApplicationSelf?.Clubs);
			AddAttributeGroup(frame, "[Arts]", _application.ApplicationSelf?.MusicAndDrama);
			AddAttributeGroup(frame, "[Sports]", _application.ApplicationSelf?.Sports);
			AddAttributeGroup(frame, "[Church]", _application.ApplicationSelf?.ChurchActivities);
		}

		private void AddAttributeGroup(TextFrame frame, string label, string content)
		{
			var para = frame.AddParagraph($"{label} - {FormatContent(content)}");
			para.Style = "ReportCell";
			para.Format.SpaceAfter = Unit.FromInch(0.08);
			para.Format.Borders.Bottom.Color = new Color(200, 200, 200);
			para.Format.Borders.Bottom.Width = Unit.FromPoint(0.5);
		}

		private void CreateCartouche()
		{
			var table0Headers = new List<string>() { "PERSONAL QUALIFICATIONS", "OUTSTANDING", "GOOD", "AVERAGE", "BELOW AVG" };
			var table0RowHeader = new List<string> { "Appearance", "Enthousiasm for Chosen Field", "Leadership Potential", "Health", "Other", "Overall Personal Qualifications" };
			Table table0 = CreateInputTable(2.6f, table0Headers, table0RowHeader);
			var table1HeaderLabels = new List<string>() { "FINANCIAL NEED", "AMOUNT", "RENEWABLE?", "RENEWABLE?" };
			var table1RowHeaders = new List<string> { "Cal Grant?   YES     NO", "Name(s) of Private Scholarship(s):", "1.", "2.", "3.", "Other:", "TOTAL FINANCIAL NEED", "" };
			Table table1 = CreateInputTable(4.15f, table1HeaderLabels, table1RowHeaders);
			table1[7, 0].MergeDown = 1;
			AddCellParagraph(table1, 7, 1, "VERY GREAT").Style = "ReportCellTitleCenter";
			AddCellParagraph(table1, 7, 2, "GREAT").Style = "ReportCellTitleCenter";
			AddCellParagraph(table1, 7, 3, "SOME").Style = "ReportCellTitleCenter";
			table1.Rows[7].Cells[1].Shading.Color = new Color(204, 204, 204);
			table1.Rows[7].Cells[2].Shading.Color = new Color(204, 204, 204);
			table1.Rows[7].Cells[3].Shading.Color = new Color(204, 204, 204);
			var table2HeaderLabels = new List<string>() { "OVERALL SCHOLASTIC POTENTIAL", "OUTSTANDING", "GOOD", "AVERAGE", "BELOW AVG" };
			var table2RowHeaders = new List<string> { "" };
			Table table2 = CreateInputTable(6.10f, table2HeaderLabels, table2RowHeaders);
			table2[0, 0].MergeDown = 1;
		}

		private Table CreateInputTable(float top, List<string> headerLabels, List<string> rowHeaders)
		{
			var frame = _document.LastSection.AddTextFrame();
			frame.Height = new Unit(6.00f, UnitType.Inch);
			frame.Left = ShapePosition.Left;
			frame.RelativeHorizontal = RelativeHorizontal.Margin;
			frame.RelativeVertical = RelativeVertical.Margin;
			frame.Top = new Unit(top, UnitType.Inch);
			frame.Width = new Unit(8.5f, UnitType.Inch);
			frame.FillFormat.Color = new Color(255, 255, 255);
			var table = frame.AddTable();
			for (int i = 0; i < headerLabels.Count; i++)
			{
				double width = 2.1f;
				if (i > 0)
					width = 1.1f;
				table.AddColumn(Unit.FromInch(width)).Format.Alignment = ParagraphAlignment.Left;
			}
			for (int i = 0; i < headerLabels.Count; i++)
			{
				AddCellParagraph(table, 0, i, headerLabels[i]).Style = "ReportCellTitleCenterThick";
			}
			for (int j = 0; j < rowHeaders.Count; j++)
			{
				AddCellParagraph(table, j + 1, 0, rowHeaders[j]).Style = "ReportCell";
			}
			for (int i = 0; i < headerLabels.Count; i++)
			{
				for (int j = 0; j <= rowHeaders.Count; j++)
				{
					table[j, i].VerticalAlignment = VerticalAlignment.Center;
					table.Rows[j].Cells[0].Shading.Color = new Color(204, 204, 204);
				}
			}
			table.Rows[0].Height = Unit.FromInch(0.25f);
			table.Rows[0].HeightRule = RowHeightRule.Exactly;
			AddInnerBorder(table);
			AddOutterBorder(table);
			return table;
		}

		private void CreateNotes()
		{
			var frame = _document.LastSection.AddTextFrame();
			frame.Height = new Unit(1.8f, UnitType.Inch);
			frame.Left = ShapePosition.Left;
			frame.RelativeHorizontal = RelativeHorizontal.Margin;
			frame.RelativeVertical = RelativeVertical.Margin;
			frame.Top = new Unit(6.7f, UnitType.Inch);
			frame.Width = new Unit(6.6f, UnitType.Inch);
			frame.FillFormat.Color = new Color(255, 255, 255);
			var table = new Table();
			table.AddColumn(Unit.FromInch(6.4f)).Format.Alignment = ParagraphAlignment.Left;
			for (int i = 0; i < 6; i++)
			{
				Row row = table.AddRow();
				row.Height = Unit.FromInch(0.18);
				row.HeightRule = RowHeightRule.Exactly;
				Cell cell = row.Cells[0];
				if (i == 0)
					cell.AddParagraph("NOTES").Style = "ReportCellTitle";
				cell.Borders.Bottom.Color = new Color(90, 90, 90);
				cell.Borders.Bottom.Style = BorderStyle.Single;
				cell.Borders.Bottom.Width = new Unit(1.0f, UnitType.Point);
			}
			frame.Add(table);
		}

		private void CreateRankingBox()
		{
			var frame = _document.LastSection.AddTextFrame();
			frame.Height = new Unit(0.5f, UnitType.Inch);
			frame.Left = new Unit(1.0f, UnitType.Inch);
			frame.RelativeHorizontal = RelativeHorizontal.Margin;
			frame.RelativeVertical = RelativeVertical.Margin;
			frame.Top = new Unit(0.1f, UnitType.Inch);
			frame.Width = new Unit(5f, UnitType.Inch);
			var table = frame.AddTable();
			table.AddColumn(Unit.FromInch(1f)).Format.Alignment = ParagraphAlignment.Left;
			AddCellParagraph(table, 0, 0, "");
			table.Rows[0].Height = Unit.FromInch(0.25f);
			table.Rows[0].HeightRule = RowHeightRule.Exactly;
			AddOutterBorder(table);
			table.Rows[0].Cells[0].Shading.Color = new Color(255, 255, 255);
		}

		private void CreateSignatures()
		{
			var frame = _document.LastSection.AddTextFrame();
			frame.Height = new Unit(0.5f, UnitType.Inch);
			frame.Left = ShapePosition.Left;
			frame.RelativeHorizontal = RelativeHorizontal.Margin;
			frame.RelativeVertical = RelativeVertical.Margin;
			frame.Top = new Unit(8f, UnitType.Inch);
			frame.Width = new Unit(6.6f, UnitType.Inch);
			frame.FillFormat.Color = new Color(255, 255, 255);
			var table = new Table();
			table.AddColumn(Unit.FromInch(3.2f)).Format.Alignment = ParagraphAlignment.Left;
			table.AddColumn(Unit.FromInch(3.2f)).Format.Alignment = ParagraphAlignment.Left;
			Row row = table.AddRow();
			row.Height = Unit.FromInch(0.15);
			row.HeightRule = RowHeightRule.Exactly;
			for (int i = 0; i < 2; i++)
			{
				Cell cell = row.Cells[i];
				cell.AddParagraph($"Interviewer #{i + 1}").Style = "ReportCellTitle";
				cell.Borders.Bottom.Color = new Color(90, 90, 90);
				cell.Borders.Bottom.Style = BorderStyle.Single;
				cell.Borders.Bottom.Width = new Unit(1.0f, UnitType.Point);
			}
			frame.Add(table);
		}

		private void AddInnerBorder(Table table)
		{
			for (int i = 0; i < table.Rows.Count; i++)
			{
				for (int j = 0; j < table.Columns.Count; j++)
				{
					AddBorder(table, i, j, new Color(0, 0, 0), 1.0f);
				}
			}
		}

		private void AddOutterBorder(Table table)
		{
			for (int i = 0; i < table.Rows.Count; i++)
			{
				AddBorder(table, i, 0, new Color(0, 0, 0), .0f, .0f, .0f, 2.0f);
				AddBorder(table, i, table.Columns.Count - 1, new Color(0, 0, 0), .0f, 2.0f, .0f, .0f);
			}
			for (int j = 0; j < table.Columns.Count; j++)
			{
				table[0, j].Shading.Color = new Color(204, 204, 204);
				AddBorder(table, 0, j, new Color(0, 0, 0), 2.0f, .0f, .0f, .0f);
				AddBorder(table, table.Rows.Count - 1, j, new Color(0, 0, 0), .0f, .0f, 2.0f, .0f);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		private void SetStyles()
		{
			var style = _document.Styles.AddStyle("PageHeader", "Normal");
			style.Font.Name = "Arial";
			style.Font.Size = 12;
			style.Font.Bold = true;
			style.Font.Color = Color.Parse("black");
			style.ParagraphFormat.SpaceAfter = 0;
			style.ParagraphFormat.Alignment = ParagraphAlignment.Center;

			style = _document.Styles.AddStyle("PageRank", "PageHeader");
			style.ParagraphFormat.Alignment = ParagraphAlignment.Left;

			style = _document.Styles.AddStyle("PageName", "PageHeader");
			style.ParagraphFormat.Alignment = ParagraphAlignment.Right;

			style = _document.Styles.AddStyle("PageSubTitle", "Normal");
			style.Font.Name = "Arial";
			style.Font.Size = 10;
			style.Font.Bold = true;
			style.ParagraphFormat.SpaceAfter = 0;
			style.ParagraphFormat.Alignment = ParagraphAlignment.Center;

			style = _document.Styles.AddStyle("ReportCellTitle", "Normal");
			style.Font.Name = "Arial";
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
			style.Font.Name = "Arial";
			style.Font.Size = 7;
			style.Font.Bold = false;
			style.Font.Color = Colors.Black;
			//style.ParagraphFormat.SpaceBefore = new Unit(0.02f, UnitType.Inch);

		}

		internal class HeaderData
		{
			internal List<Paragraph> ParagraphList { set; get; } = new List<Paragraph>();

			internal HeaderData() { }

			internal HeaderData(string content, string styleName)
			{
				ParagraphList.Add(new Paragraph(content, styleName));
			}

			internal void AddHeaderData(string content, string styleName)
			{
				ParagraphList.Add(new Paragraph(content, styleName));
			}

			internal class Paragraph
			{
				internal string Content { set; get; }
				internal string StyleName { set; get; }

				internal Paragraph() { }

				internal Paragraph(string content, string styleName)
				{
					Content = content;
					StyleName = styleName;
				}
			}
		}

		internal class CardinalSizes
		{
			internal float top;
			internal float left;
			internal float right;
			internal float bottom;

			internal CardinalSizes() { }

			internal CardinalSizes(float top, float right, float bottom, float left)
			{
				this.top = top;
				this.left = left;
				this.right = right;
				this.bottom = bottom;
			}
		}
	}
}
