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
	/// Exports all the Applications
	/// </summary>
	public class ExcelApplications : ExcelWriter
	{
		public ExcelApplications()
			: base(_year.ToString(), "Nomination")
		{
			FileName = string.Format("Applications-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			int colAppsIndex = 1;
			int colDepsIndex = 1;
			_xlPkg.Workbook.Worksheets.Delete(0);
			var wsApps = _xlPkg.Workbook.Worksheets.Add("Applications");
			var wsDeps = _xlPkg.Workbook.Worksheets.Add("Dependents");
			#region Application
			wsApps.Cells[1, colAppsIndex++].Value = "Soid";
			wsApps.Cells[1, colAppsIndex++].Value = "Year";
			wsApps.Cells[1, colAppsIndex++].Value = "Name First";
			wsApps.Cells[1, colAppsIndex++].Value = "Name Last";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr Street";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr Line 2";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr City";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr State";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr Zip";
			wsApps.Cells[1, colAppsIndex++].Value = "Email Address";
			wsApps.Cells[1, colAppsIndex++].Value = "User Name";
			wsApps.Cells[1, colAppsIndex++].Value = "Password";
			wsApps.Cells[1, colAppsIndex++].Value = "Created On";
			wsApps.Cells[1, colAppsIndex++].Value = "Submitted On";
			wsApps.Cells[1, colAppsIndex++].Value = "Completed On";
			wsApps.Cells[1, colAppsIndex++].Value = "Approved On";
			wsApps.Cells[1, colAppsIndex++].Value = "Rejected On";
			wsApps.Cells[1, colAppsIndex++].Value = "Letter Sent On";
			wsApps.Cells[1, colAppsIndex++].Value = "Agreed On";
			wsApps.Cells[1, colAppsIndex++].Value = "Started On";
			wsApps.Cells[1, colAppsIndex++].Value = "Agreed By";
			wsApps.Cells[1, colAppsIndex++].Value = "Has IRS Return";
			wsApps.Cells[1, colAppsIndex++].Value = "Has Picture";
			wsApps.Cells[1, colAppsIndex++].Value = "Has Sat Act";
			wsApps.Cells[1, colAppsIndex++].Value = "Has Statement";
			wsApps.Cells[1, colAppsIndex++].Value = "Has Transcript";
			wsApps.Cells[1, colAppsIndex++].Value = "Status";
			wsApps.Cells[1, colAppsIndex++].Value = "GPA Non Weighted";
			wsApps.Cells[1, colAppsIndex++].Value = "GPA Weighted";
			wsApps.Cells[1, colAppsIndex++].Value = "Name Middle";
			wsApps.Cells[1, colAppsIndex++].Value = "Phone Number";
			wsApps.Cells[1, colAppsIndex++].Value = "Phone Type";
			wsApps.Cells[1, colAppsIndex++].Value = "SAT Total";
			wsApps.Cells[1, colAppsIndex++].Value = "School Name";
			wsApps.Cells[1, colAppsIndex++].Value = "School Soid";
			wsApps.Cells[1, colAppsIndex++].Value = "Nomination Process Soid";
			wsApps.Cells[1, colAppsIndex++].Value = "Nomination Soid";
			wsApps.Cells[1, colAppsIndex++].Value = "Rank";
			wsApps.Cells[1, colAppsIndex++].Value = "Reference";
			#endregion
			#region Self
			wsApps.Cells[1, colAppsIndex++].Value = "Asset Details";
			wsApps.Cells[1, colAppsIndex++].Value = "Assets";
			wsApps.Cells[1, colAppsIndex++].Value = "Birth Date";
			wsApps.Cells[1, colAppsIndex++].Value = "Birth Place";
			wsApps.Cells[1, colAppsIndex++].Value = "Church Activities";
			wsApps.Cells[1, colAppsIndex++].Value = "Citizenship";
			wsApps.Cells[1, colAppsIndex++].Value = "Clubs";
			wsApps.Cells[1, colAppsIndex++].Value = "Community";
			wsApps.Cells[1, colAppsIndex++].Value = "Cover Letter";
			wsApps.Cells[1, colAppsIndex++].Value = "Enrollment On";
			wsApps.Cells[1, colAppsIndex++].Value = "Gender";
			wsApps.Cells[1, colAppsIndex++].Value = "Graduation On";
			wsApps.Cells[1, colAppsIndex++].Value = "Highlighted Fields";
			wsApps.Cells[1, colAppsIndex++].Value = "Is Other Source";
			wsApps.Cells[1, colAppsIndex++].Value = "Job";
			wsApps.Cells[1, colAppsIndex++].Value = "Job Hrs Per Week";
			wsApps.Cells[1, colAppsIndex++].Value = "Marital Status";
			wsApps.Cells[1, colAppsIndex++].Value = "Masonic Relatives";
			wsApps.Cells[1, colAppsIndex++].Value = "Music And Drama";
			wsApps.Cells[1, colAppsIndex++].Value = "Other";
			wsApps.Cells[1, colAppsIndex++].Value = "Other Source";
			wsApps.Cells[1, colAppsIndex++].Value = "Profession";
			wsApps.Cells[1, colAppsIndex++].Value = "Scholarship Amount";
			wsApps.Cells[1, colAppsIndex++].Value = "Scholarship Granted";
			wsApps.Cells[1, colAppsIndex++].Value = "Scholarship Renewable";
			wsApps.Cells[1, colAppsIndex++].Value = "Soid";
			wsApps.Cells[1, colAppsIndex++].Value = "Sports";
			wsApps.Cells[1, colAppsIndex++].Value = "Student Body Offices";
			wsApps.Cells[1, colAppsIndex++].Value = "University";
			#endregion
			#region Parents
			wsApps.Cells[1, colAppsIndex++].Value = "Father Addr City";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Addr State";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Addr Street";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Addr Zip";
			wsApps.Cells[1, colAppsIndex++].Value = "Father AGI";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Birth Place";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Date";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Is US";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Name";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Phone Number";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Profession";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Relationship";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Signed";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Signed Name";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Support Amount";
			wsApps.Cells[1, colAppsIndex++].Value = "Father Supports";
			wsApps.Cells[1, colAppsIndex++].Value = "Home Status";
			wsApps.Cells[1, colAppsIndex++].Value = "Home Value";
			wsApps.Cells[1, colAppsIndex++].Value = "Joint AGI";
			wsApps.Cells[1, colAppsIndex++].Value = "Mo Inc AFDC";
			wsApps.Cells[1, colAppsIndex++].Value = "Mo Inc Child Support";
			wsApps.Cells[1, colAppsIndex++].Value = "Mo Inc Investments";
			wsApps.Cells[1, colAppsIndex++].Value = "Mo Inc Other";
			wsApps.Cells[1, colAppsIndex++].Value = "Mo Inc Pension";
			wsApps.Cells[1, colAppsIndex++].Value = "Mo Inc Welfare";
			wsApps.Cells[1, colAppsIndex++].Value = "Mo Inc Worker Comp";
			wsApps.Cells[1, colAppsIndex++].Value = "Mo In Other Detail";
			wsApps.Cells[1, colAppsIndex++].Value = "Mortgage";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Addr City";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Addr State";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Addr Street";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Addr Zip";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother AGI";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Birth Place";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Date";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Is US";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Name";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Phone Number";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Profession";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Relationship";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Signed";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Signed Name";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Support Amount";
			wsApps.Cells[1, colAppsIndex++].Value = "Mother Supports";
			wsApps.Cells[1, colAppsIndex++].Value = "Need Comment";
			wsApps.Cells[1, colAppsIndex++].Value = "Parent Marital Status";
			wsApps.Cells[1, colAppsIndex++].Value = "Rent Or Own";
			wsApps.Cells[1, colAppsIndex++].Value = "Soid";
			wsApps.Cells[1, colAppsIndex++].Value = "Yearly Contribution";
			#endregion
			#region Dependents
			wsDeps.Cells[1, colDepsIndex++].Value = "Application.Soid";
			wsDeps.Cells[1, colDepsIndex++].Value = "Soid";
			wsDeps.Cells[1, colDepsIndex++].Value = "Birth Year";
			wsDeps.Cells[1, colDepsIndex++].Value = "Comment";
			wsDeps.Cells[1, colDepsIndex++].Value = "Father Degree";
			wsDeps.Cells[1, colDepsIndex++].Value = "Full Name";
			wsDeps.Cells[1, colDepsIndex++].Value = "Mother Degree";
			wsDeps.Cells[1, colDepsIndex++].Value = "Relationship";
			#endregion
			wsApps.Cells[1, 1, 1, colAppsIndex - 1].Style.Font.Bold = true;
			wsDeps.Cells[1, 1, 1, colDepsIndex - 1].Style.Font.Bold = true;
			var mgrApplications = new DataAccessLayer.Nomination.ApplicationManager();
			var qry = mgrApplications.GetApplicationList().Where(a => a.Year == DateTime.Today.Year);
			int rowIndex = 2;
			int rowDepsIndex = 2;
			foreach (var application in qry)
			{
				colAppsIndex = 1;
				#region Application
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.Soid;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.Year;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.NameFirst;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.NameLast;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrStreet;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrLine2;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrCity;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrState;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrZip.ToZipCode();
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.EmailAddress.ToEmailAddress();
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.UserName;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.Password;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = (application.CreatedOn > DateTime.MinValue ? application.CreatedOn.ToString("MM/dd/yyyy HH:mm") : "");
				wsApps.Cells[rowIndex, colAppsIndex++].Value = (application.SubmittedDate);
				wsApps.Cells[rowIndex, colAppsIndex++].Value = (application.CompletedDate);
				wsApps.Cells[rowIndex, colAppsIndex++].Value = (application.ApprovedDate);
				wsApps.Cells[rowIndex, colAppsIndex++].Value = (application.RejectedDate);
				wsApps.Cells[rowIndex, colAppsIndex++].Value = (application.LetterSentDate);
				wsApps.Cells[rowIndex, colAppsIndex++].Value = (application.AgreedDate);
				wsApps.Cells[rowIndex, colAppsIndex++].Value = (application.StartedDate);
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AgreedBy;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.HasIRSReturn;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.HasPicture;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.HasSatAct;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.HasStatement;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.HasTranscript;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.Status;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.GPANonWeighted;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.GPAWeighted;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.NameMiddle;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.PhoneNumber;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.PhoneType;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.SATTotal;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.SchoolName;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.SchoolSoid;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.NominationProcessSoid;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.NominationSoid;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.Rank;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.Reference;
				#endregion
				#region Self
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.AssetDetails;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Assets;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.BirthDate;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.BirthPlace;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.ChurchActivities;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Citizenship;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Clubs;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Community;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.CoverLetter;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.EnrollmentOn;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Gender;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.GraduationOn;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.HighlightedFields;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.IsOtherSource;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Job;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.JobHrsPerWeek;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.MaritalStatus;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.MasonicRelatives;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.MusicAndDrama;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Other;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.OtherSource;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Profession;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.ScholarshipAmount;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.ScholarshipGranted;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.ScholarshipRenewable;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Soid;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.Sports;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.StudentBodyOffices;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationSelf.University;
				#endregion
				#region Parents
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherAddrCity;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherAddrState;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherAddrStreet;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherAddrZip;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherAGI;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherBirthPlace;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherDate;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherIsUS;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherName;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherPhoneNumber;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherProfession;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherRelationship;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherSigned;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherSignedName;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherSupportAmount;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.FatherSupports;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.HomeStatus;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.HomeValue;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.JointAGI;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MoIncAFDC;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MoIncChildSupport;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MoIncInvestments;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MoIncOther;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MoIncPension;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MoIncWelfare;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MoIncWorkerComp;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MoInOtherDetail;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.Mortgage;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherAddrCity;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherAddrState;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherAddrStreet;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherAddrZip;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherAGI;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherBirthPlace;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherDate;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherIsUS;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherName;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherPhoneNumber;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherProfession;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherRelationship;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherSigned;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherSignedName;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherSupportAmount;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.MotherSupports;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.NeedComment;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.ParentMaritalStatus;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.RentOrOwn;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.Soid;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.ApplicationParents.YearlyContribution;
				#endregion
				#region Dependents
				foreach (var dependent in application.ApplicationDependents)
				{
					colDepsIndex = 1;
					wsDeps.Cells[rowDepsIndex, colDepsIndex++].Value = application.Soid;
					wsDeps.Cells[rowDepsIndex, colDepsIndex++].Value = dependent.Soid;
					wsDeps.Cells[rowDepsIndex, colDepsIndex++].Value = dependent.BirthYear;
					wsDeps.Cells[rowDepsIndex, colDepsIndex++].Value = dependent.Comment;
					wsDeps.Cells[rowDepsIndex, colDepsIndex++].Value = dependent.FatherDegree;
					wsDeps.Cells[rowDepsIndex, colDepsIndex++].Value = dependent.FullName;
					wsDeps.Cells[rowDepsIndex, colDepsIndex++].Value = dependent.MotherDegree;
					wsDeps.Cells[rowDepsIndex, colDepsIndex++].Value = dependent.Relationship;
					rowDepsIndex++;
				}
				#endregion
				rowIndex++;
			}
			for (int i = 1; i < colAppsIndex; i++)
				wsApps.Column(i).AutoFit();
			for (int i = 1; i < colDepsIndex; i++)
				wsDeps.Column(i).AutoFit();
			Save();
		}
	}
}
