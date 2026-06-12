using NCSF.Portal.CommonLayer.Data.API.Nomination;
using NCSF.Portal.CommonLayer.Data.Model.Membership;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.Model.Admin
{
	public class FullDataBackUp
	{
		public DateTime Timestamp { set; get; }
		public List<User> UserList { set; get; } = new List<User>();
		public List<Check> CheckList { set; get; } = new List<Check>();
		public List<Member> MemberList { set; get; } = new List<Member>();
		public List<Note> NoteList { set; get; } = new List<Note>();
		public List<University> UniversityList { set; get; } = new List<University>();
		public List<Data.Model.Nomination.Application> ApplicationList { set; get; } = new List<Data.Model.Nomination.Application>();
		public List<Data.Model.Nomination.Candidate> CandidateList { set; get; } = new List<Data.Model.Nomination.Candidate>();
		public List<Data.Model.Nomination.NominationProcess> NominationProcessList { set; get; } = new List<Data.Model.Nomination.NominationProcess>();
		public List<Data.Model.Nomination.School> SchoolList { set; get; } = new List<Data.Model.Nomination.School>();
	}
}
