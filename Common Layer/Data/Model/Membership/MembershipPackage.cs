using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.Model.Membership
{
	public class MembershipPackage
	{
		public DateTime Timestamp { set; get; }
		public List<Admin.User> UserList { set; get; } = new List<Admin.User>();
		public List<Member> MemberList { set; get; } = new List<Member>();
		public List<Check> CheckList { set; get; } = new List<Check>();
		public List<MemberChange> MemberChangeList { set; get; } = new List<MemberChange>();
		public List<Note> NoteList { set; get; } = new List<Note>();
		public List<University> UniversityList { set; get; } = new List<University>();
		public List<Banquets.BanquetArea> BanquetAreaList { set; get; } = new List<Banquets.BanquetArea>();
		public List<Banquets.BanquetProcess> BanquetProcessList { set; get; } = new List<Banquets.BanquetProcess>();
	}
}
