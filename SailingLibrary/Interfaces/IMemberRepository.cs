using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IMemberRepository
    {
        #region Properties
        int Count { get; }
        #endregion Properties

        #region Methods
        void AddMember(IMember member);
        void RemoveMember(string phone);
        void UpdateMember(string oldPhone, MemberType memberType, string? name, string? phone, string? email, string? address);
        List<IMember> GetAll();
        List<IMember> GetAllByType(MemberType memberType);
        public IMember GetMemberByName(string name);
        void PrintAll();
        void AdminPrintAll();
        void PrintSorted();
        #endregion Methods
    }
}
