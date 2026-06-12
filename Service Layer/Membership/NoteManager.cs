using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Membership
{
	public partial class NoteManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="content"></param>
		public void AddNote(string memberSoid, string content)
		{
			var mgrMembers = new MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			var note = new CommonLayer.Data.Model.Membership.Note();
			note.AdvisorName = member.AdvisorName;
			note.AdvisorSoid = member.AdvisorSoid;
			note.Content = content;
			note.CreatedOn = DateTime.UtcNow;
			note.StudentName = member.NameFull;
			note.StudentSoid = memberSoid;
			note.Soid = SaveNote(note);
			member.NoteSoids.Add(note.Soid);
			mgrMembers.SaveMember(member);
		}
	}
}
