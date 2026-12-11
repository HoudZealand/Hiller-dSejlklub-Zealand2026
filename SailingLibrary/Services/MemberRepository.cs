using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SailingLibrary.Services
{
    public class MemberRepository:IMemberRepository
    {
        #region Instance fields
        private Dictionary<string, IMember> _members;
        #endregion Instance fields

        #region Properties
        public int Count { get { return _members.Count; } }
        #endregion Properties

        #region Constructor
        public MemberRepository()
        {
            _members = new();
        }
        #endregion Constructor

        #region Methods
        public void AddMember(IMember member)
        {
            _members.Add(member.Phone, member);
        }

        public void RemoveMember(string phone)
        {
            if (_members[phone] == null)
            {
                throw new KeyNotFoundException("Member with this phone number does not exist");
            }
            _members.Remove(phone);
        }

        public void UpdateMember(string oldPhone, MemberType memberType, string? name, string? phone, string? email, string? address)
        {
            if (name != null || name.Length > 0)
            {
                _members[oldPhone].ChangeName(name);
            }
            if (email != null || email.Length > 0)
            {
                _members[oldPhone].ChangePhone(email);
            }
            if (address != null || address.Length > 0)
            {
                _members[oldPhone].ChangeEmail(address);
            }
            if (_members[oldPhone].TheMemberType != memberType)
            {
                _members[oldPhone].ChangeMemberType(memberType);
            }
            if ((phone != null || phone.Length > 0) && oldPhone != phone)
            {
                Member member = (Member)_members[oldPhone];
                member.ChangePhone(phone);
                RemoveMember(oldPhone);
                AddMember(member);
            }
        }

        public IMember GetMemberByName(string name)
        {
            foreach(IMember m in _members.Values)
            {
                if (m.Name == name) return m;
            }
            throw new ArgumentException("Member does not exist!");
        }

        public List<IMember> GetAll()
        {
            return _members.Values.ToList();
        }

        public List<IMember> GetAllByType(MemberType memberType)
        {
            List<IMember> tempList = new();
            foreach (var member in GetAll())
            {
                if (member.TheMemberType == memberType)
                {
                    tempList.Add(member);
                }
            }
            return tempList;
        }

        public void PrintAll()
        {
            foreach(var member in GetAll())
            {
                Console.WriteLine(member.ToString());
            }
        }

        public void PrintSorted()
        {
            List<IMember> sortedMembers = _members.Values.ToList();

            int listBound = sortedMembers.Count - 1;
            while(listBound > 0)
            {
                for(int i = 0; i < listBound; i++)
                {
                    if (sortedMembers[i].Name.CompareTo(sortedMembers[i+1].Name) > 0)
                    {
                        IMember temp = sortedMembers[i];
                        sortedMembers[i] = sortedMembers[i + 1];
                        sortedMembers[i + 1] = temp;
                    }
                }
                listBound--;
            }

            foreach(IMember m in sortedMembers)
            {
                Console.WriteLine(m.ToString());
            }
        }

        public void AdminPrintAll()
        {
            foreach(var member in GetAll())
            {
                Console.WriteLine(member.AdminToString());
            }
        }
        #endregion Methods
    }
}
