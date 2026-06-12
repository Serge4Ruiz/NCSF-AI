using NCSF.Portal.CommonLayer.Data.Model.Admin;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class NoteManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.Note> GetAllNotes(string memberSoid)
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			if (member?.NoteSoids == null)
				yield break;
			var mgrNotes = new ServiceLayer.Membership.NoteManager();
			foreach (var noteSoid in member.NoteSoids)
			{
				var note = mgrNotes.GetNoteList().FirstOrDefault(n => n.Soid == noteSoid);
				if (note != null)
					yield return note;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="content"></param>
		public void AddNote(string memberSoid, string content)
		{
			var mgrNotes = new ServiceLayer.Membership.NoteManager();
			mgrNotes.AddNote(memberSoid, content);
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipNote();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipNote();
			serializer.DeserializeCollection(clearExisting);
		}

		public User GetUser(string userSoid)
		{
			var user = new User();
			var mgrUser = new ServiceLayer.Admin.UserManager();
			var objUser = mgrUser.GetUser(userSoid);
			if (objUser != null)
				user = objUser;
			return user;
		}
	}
}
