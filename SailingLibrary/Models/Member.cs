using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Models
{
    public class Member:IMember
    {
        #region Properties
        public string Name { get; private set; }
        public string Phone { get; private set; }
        public string Email { get; private set; }
        public string Address { get; private set; }
        public MemberType TheMemberType { get; private set; }
        #endregion Properties

        #region Constructor
        public Member(string name, string phone, string email, string address, MemberType memberType)
        {
            Name = name;
            Phone = phone;
            Email = email;
            Address = address;
            TheMemberType = memberType;
        }
        #endregion Constructor

        #region Methods
        public void ChangeName(string name)
        {
            Name = name;
        }

        public void ChangePhone(string phone)
        {
            Phone = phone;
        }

        public void ChangeEmail(string email)
        {
            Email = email;
        }

        public void ChangeAddress(string address)
        {
            Address = address;
        }

        public void ChangeMemberType(MemberType memberType)
        {
            TheMemberType = memberType;
        }

        public override string ToString()
        {
            return $"Name: {Name}; Member Type: {TheMemberType}";
        }
        public string AdminToString()
        {
            return $"Name {Name}; Member Type: {TheMemberType}; Phone: {Phone}; Email: {Email}; Address: {Address}";
        }
        #endregion Methods
    }
}
