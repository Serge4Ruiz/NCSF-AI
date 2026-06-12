using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Importers
{
	/// <summary>
	/// Exports all the Applications
	/// </summary>
	public class ExcelApplications : ExcelReader
	{
		public ExcelApplications(string fileName, params string[] folders)
			: base(fileName, folders)
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void ReadDocument()
		{
			var mgrApplications = new DataAccessLayer.Nomination.ApplicationManager();
			mgrApplications.Clear();
			var sheetApps = _sheet;
			var sheetDeps = _xlPkg.Workbook.Worksheets["Dependents"];
			int rowAppsIndex = 2;
			int rowDepsIndex = 2;
			int colAppsIndex = 2;
			int colDepsIndex = 2;
			do
			{
				colAppsIndex = 2;
				string applicationSoid = GetString(sheetApps.Cells[rowAppsIndex, 1].Value);
				var application = mgrApplications.GetApplicationList().FirstOrDefault(a => a.Soid == applicationSoid);
				if (application == null || application.Soid == null)
				{
					application = new CommonLayer.Data.Model.Nomination.Application();
				}
				#region Application
				application.Soid = applicationSoid;
				application.Year = GetInt(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.NameFirst = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.NameLast = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.AddrStreet = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.AddrLine2 = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.AddrCity = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.AddrState = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.AddrZip = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.EmailAddress = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.UserName = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.Password = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value).Base64Encode();
				application.CreatedOn = GetDateTime(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.SubmittedDate = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.CompletedDate = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApprovedDate = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.RejectedDate = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.LetterSentDate = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.AgreedDate = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.StartedDate = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.AgreedBy = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.HasIRSReturn = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.HasPicture = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.HasSatAct = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.HasStatement = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.HasTranscript = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.Status = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.GPANonWeighted = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.GPAWeighted = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.NameMiddle = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.PhoneNumber = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.PhoneType = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.SATTotal = GetInt(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.SchoolName = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.SchoolSoid = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.NominationProcessSoid = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.NominationSoid = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.Rank = GetInt(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.Reference = new Guid(GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value));
				#endregion
				#region Self
				application.ApplicationSelf.AssetDetails = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Assets = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.BirthDate = GetDateTime(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.BirthPlace = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.ChurchActivities = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Citizenship = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Clubs = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Community = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.CoverLetter = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.EnrollmentOn = GetDateTimeNull(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Gender = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.GraduationOn = GetDateTimeNull(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.HighlightedFields = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.IsOtherSource = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Job = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.JobHrsPerWeek = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.MaritalStatus = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.MasonicRelatives = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.MusicAndDrama = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Other = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.OtherSource = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Profession = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.ScholarshipAmount = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.ScholarshipGranted = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.ScholarshipRenewable = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Soid = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.Sports = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.StudentBodyOffices = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationSelf.University = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				#endregion
				#region Parents
				application.ApplicationParents.FatherAddrCity = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherAddrState = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherAddrStreet = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherAddrZip = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherAGI = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherBirthPlace = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherDate = GetDateTimeNull(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherIsUS = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherName = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherPhoneNumber = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherProfession = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherRelationship = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherSigned = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherSignedName = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherSupportAmount = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.FatherSupports = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.HomeStatus = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.HomeValue = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.JointAGI = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MoIncAFDC = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MoIncChildSupport = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MoIncInvestments = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MoIncOther = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MoIncPension = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MoIncWelfare = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MoIncWorkerComp = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MoInOtherDetail = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.Mortgage = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherAddrCity = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherAddrState = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherAddrStreet = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherAddrZip = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherAGI = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherBirthPlace = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherDate = GetDateTimeNull(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherIsUS = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherName = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherPhoneNumber = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherProfession = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherRelationship = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherSigned = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherSignedName = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherSupportAmount = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.MotherSupports = GetBool(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.NeedComment = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.ParentMaritalStatus = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.RentOrOwn = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.Soid = GetString(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				application.ApplicationParents.YearlyContribution = GetFloat(sheetApps.Cells[rowAppsIndex, colAppsIndex++].Value);
				#endregion
				mgrApplications.SaveApplication(application, null, null);
				rowAppsIndex++;
			}
			while (sheetApps.Cells[rowAppsIndex, 1].Value != null);
			if (sheetDeps.Cells[rowDepsIndex, 1].Value != null)
			{
				do
				{
					string applicationSoid = GetString(sheetDeps.Cells[rowDepsIndex, 1].Value);
					var application = mgrApplications.GetApplication(applicationSoid);
					if (application != null)
					{
						string dependentSoid = GetString(sheetDeps.Cells[rowDepsIndex, 2].Value);
						var dependent = application.ApplicationDependents.FirstOrDefault(d => d.Soid == dependentSoid);
						if (dependent == null)
						{
							dependent = new CommonLayer.Data.Model.Nomination.ApplicationDependent();
						}
						colDepsIndex = 3;
						#region Dependents
						dependent.Soid = dependentSoid;
						dependent.BirthYear = GetInt(sheetDeps.Cells[rowDepsIndex, colDepsIndex++].Value);
						dependent.Comment = GetString(sheetDeps.Cells[rowDepsIndex, colDepsIndex++].Value);
						dependent.FatherDegree = GetFloat(sheetDeps.Cells[rowDepsIndex, colDepsIndex++].Value);
						dependent.FullName = GetString(sheetDeps.Cells[rowDepsIndex, colDepsIndex++].Value);
						dependent.MotherDegree = GetFloat(sheetDeps.Cells[rowDepsIndex, colDepsIndex++].Value);
						dependent.Relationship = GetString(sheetDeps.Cells[rowDepsIndex, colDepsIndex++].Value);
						#endregion
					}
					mgrApplications.SaveApplication(application, null, null);
					rowDepsIndex++;
				}
				while (sheetDeps.Cells[rowDepsIndex, 1].Value != null);
			}
		}
	}
}
