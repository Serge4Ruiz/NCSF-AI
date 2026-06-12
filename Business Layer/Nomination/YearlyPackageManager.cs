using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace NCSF.Portal.BusinessLayer.Nomination
{
	public class YearlyPackageManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.YearlyPackage Backup(int year)
		{
			var package = new CommonLayer.Data.Model.Nomination.YearlyPackage();
			package.Year = year;
			package.Timestamp = DateTime.UtcNow;
			var mgrSchools = new SchoolManager();
			foreach (var school in mgrSchools.GetSchoolList())
				package.SchoolList.Add(school);
			var mgrNominationProcesses = new NominationProcessManager();
			package.Process = mgrNominationProcesses.GetProcess(year);
			var mgrApplications = new ApplicationManager();
			foreach (var application in mgrApplications.GetApplicationList().Where(a => a.Year == year))
				package.ApplicationList.Add(application);
			var mgrCandidates = new CandidateManager();
			foreach (var candidate in mgrCandidates.GetCandidateList().Where(c => c.Year == year))
				package.CandidateList.Add(candidate);
			return package;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		public string DownloadBackup(int year)
		{
			var package = Backup(year);
			string fileName = $"NCSF_Nomination_Package_{DateTime.UtcNow:yyyy-MM-dd_HH-mm}";
			var exporter = new ServiceLayer.Exporters.JsonDocument(fileName, "Packages");
			exporter.CreateDocument(package);
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="package"></param>
		public void Restore(CommonLayer.Data.Model.Nomination.YearlyPackage package)
		{
			ClearYear(package.Year);
			var mgrSchools = new SchoolManager();
			foreach (var school in package.SchoolList)
				mgrSchools.SaveSchool(school);
			var mgrNominationProcesses = new NominationProcessManager();
			mgrNominationProcesses.SaveNominationProcess(package.Process);
			var mgrApplications = new ApplicationManager();
			foreach (var application in package.ApplicationList)
				mgrApplications.SaveApplication(application);
			var mgrCandidates = new CandidateManager();
			foreach (var candidate in package.CandidateList)
				mgrCandidates.SaveCandidate(candidate);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		public void ImportPackage(string fileFullName)
		{
			FileInfo file = new FileInfo(fileFullName);
			string json = "{}";
			using (TextReader rdr = file.OpenText())
				json = rdr.ReadToEnd();
			var package = JsonConvert.DeserializeObject<CommonLayer.Data.Model.Nomination.YearlyPackage>(json);
			Restore(package);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void ClearYear(int year)
		{
			// Schools
			var mgrSchools = new SchoolManager();
			var schoolSoidList = mgrSchools.GetSchoolList().Select(s => s.Soid).ToList();
			foreach (string soid in schoolSoidList)
				mgrSchools.DeleteSchool(soid);
			// Process
			var mgrNominationProcesses = new NominationProcessManager();
			var processSoidList = mgrNominationProcesses.GetNominationProcessList().Where(p => p.Year == year).Select(p => p.Soid).ToList();
			foreach (string soid in processSoidList)
				mgrNominationProcesses.DeleteNominationProcess(soid);
			// Applications
			var mgrApplications = new ApplicationManager();
			var applicationSoidList = mgrApplications.GetApplicationList().Where(a => a.Year == year).Select(a => a.Soid).ToList();
			foreach (string soid in applicationSoidList)
				mgrApplications.DeleteApplication(soid);
			// Candidates
			var mgrCandidates = new CandidateManager();
			var candidateSoidList = mgrCandidates.GetCandidateList().Where(c => c.Year == year).Select(c => c.Soid).ToList();
			foreach (string soid in candidateSoidList)
				mgrCandidates.DeleteCandidate(soid);
		}
	}
}
