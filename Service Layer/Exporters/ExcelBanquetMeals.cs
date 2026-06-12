using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	/// <summary>
	/// Exports all the Nominations
	/// </summary>
	public class ExcelBanquetMeals : ExcelWriter
	{
		CommonLayer.Data.Model.Banquets.Banquet _banquet;

		public ExcelBanquetMeals(string banquetSoid)
			: base(_year.ToString(), "Banquets")
		{
			var mgrBanquetProcesses = new DataAccessLayer.Banquets.BanquetProcessManager();
			var banquetProcess = mgrBanquetProcesses.GetBanquetProcessList().FirstOrDefault(b => b.Year == DateTime.Today.Year);
			if (banquetProcess == null)
			{
				Save();
				return;
			}
			_banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			if (_banquet == null)
			{
				Save();
				return;
			}
			FileName = string.Format("Banquet_{0}_Meals-{1:yyyy-MM-dd}", _banquet.BanquetAreaName, DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			int colIndex = 1;
			_xlPkg.Workbook.Worksheets.Delete(0);
			_ws = _xlPkg.Workbook.Worksheets.Add("Guests");
			_ws.Cells[1, colIndex++].Value = "First Name";
			_ws.Cells[1, colIndex++].Value = "Last Name";
			_ws.Cells[1, colIndex++].Value = "Year in College";
			_ws.Cells[1, colIndex++].Value = "Advisor";
			_ws.Cells[1, colIndex++].Value = "Table";
			if (!_banquet.MealChoices.IsNullOrEmpty())
			{
				foreach (string meal in _banquet.MealChoices.Split(','))
					_ws.Cells[1, colIndex++].Value = meal;
			}
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			int rowIndex = 2;
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			foreach (var member in _banquet.RollCall.Where(a => a.Attending))
			{
				var mbr = mgrMembers.GetMember(member.MemberSoid);
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = mbr.NameFirst;
				_ws.Cells[rowIndex, colIndex++].Value = mbr.NameLast;
				_ws.Cells[rowIndex, colIndex++].Value = member.YearInCollege;
				_ws.Cells[rowIndex, colIndex++].Value = member.AdvisorName;
				_ws.Cells[rowIndex, colIndex++].Value = member.TableNumber;
				if (!_banquet.MealChoices.IsNullOrEmpty())
				{
					foreach (string meal in _banquet.MealChoices.Split(','))
						_ws.Cells[rowIndex, colIndex++].Value = member.Preference == meal ? 1 : 0;
				}
				rowIndex++;
				foreach (var guest in member.Guests)
				{
					colIndex = 1;
					_ws.Cells[rowIndex, colIndex++].Value = "    " + guest.Name;
					_ws.Cells[rowIndex, colIndex++].Value = "";
					_ws.Cells[rowIndex, colIndex++].Value = "    " + guest.Relationship;
					_ws.Cells[rowIndex, colIndex++].Value = guest.TableNumber;
					if (!_banquet.MealChoices.IsNullOrEmpty())
					{
						foreach (string meal in _banquet.MealChoices.Split(','))
							_ws.Cells[rowIndex, colIndex++].Value = guest.MealChoice == meal ? 1 : 0;
					}
					rowIndex++;
				}
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			_ws.Cells[rowIndex, 4].Value = "Total";
			_ws.Cells[rowIndex, 5].Formula = string.Format("=Sum(E2:E{0})", rowIndex - 1);
			_ws.Cells[rowIndex, 6].Formula = string.Format("=Sum(F2:F{0})", rowIndex - 1);
			_ws.Cells[rowIndex, 7].Formula = string.Format("=Sum(G2:G{0})", rowIndex - 1);
			_ws.Cells[rowIndex, 1, rowIndex, colIndex].Style.Font.Bold = true;

			_ws = _xlPkg.Workbook.Worksheets.Add("Not RSVP'd");
			colIndex = 1;
			_ws.Cells[1, colIndex++].Value = "First Name";
			_ws.Cells[1, colIndex++].Value = "Last Name";
			_ws.Cells[1, colIndex++].Value = "Phone Number";
			_ws.Cells[1, colIndex++].Value = "Email Address";
			rowIndex = 2;
			foreach (var attendee in _banquet.RollCall.Where(a => !a.RSVP))
			{
				var member = mgrMembers.GetMember(attendee.MemberSoid);
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = member.NameFirst;
				_ws.Cells[rowIndex, colIndex++].Value = member.NameLast;
				_ws.Cells[rowIndex, colIndex++].Value = member.PrimaryPhoneNumber;
				_ws.Cells[rowIndex, colIndex++].Value = member.PrimaryEmailAddress;
				rowIndex++;
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			Save();
		}
	}
}
