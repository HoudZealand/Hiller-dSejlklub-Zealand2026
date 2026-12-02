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
        private Dictionary<string, IMember> _members;
        public int Count { get { return _members.Count; } }

        public MemberRepository()
        {
            _members = new();
        }

        public void AddMember(IMember member)
        {
            _members.Add(member.Phone, member);
        }

        public void RemoveMember(string phone)
        {
            _members.Remove(phone);
        }

        public void UpdateMember(string oldPhone, MemberType memberType, string? name, string? phone, string? email, string? address)
        {
            _members[oldPhone].ChangeMemberType(memberType);

            if (name != null || name.Length > 0)
            {
                _members[oldPhone].ChangeName(name);
            }

            if (phone != null || phone.Length > 0)
            {
                _members[oldPhone].ChangePhone(phone);
            }

            if (email != null || email.Length > 0)
            {
                _members[oldPhone].ChangeEmail(email);
            }

            if (address != null || address.Length > 0)
            {
                _members[oldPhone].ChangeAddress(address);
            }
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

        public void AdminPrintAll()
        {
            foreach(var member in GetAll())
            {
                Console.WriteLine(member.AdminToString());
            }
        }
    }
}
