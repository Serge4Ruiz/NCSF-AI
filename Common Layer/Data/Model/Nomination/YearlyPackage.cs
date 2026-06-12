using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public class YearlyPackage
	{
		public int Year { set; get; }
		public DateTime Timestamp { set; get; }
		public List<School> SchoolList { set; get; } = new List<School>();
		public NominationProcess Process { set; get; } = new NominationProcess();
		public List<Application> ApplicationList { set; get; } = new List<Application>();
		public List<Candidate> CandidateList { set; get; } = new List<Candidate>();
	}
}
