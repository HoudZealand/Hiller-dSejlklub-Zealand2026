using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IBoatRepository
    {
        int Count { get; }
        void AddBoat(IBoat boat);
        void RemoveBoat(string ID);
        void UpdateBoat(int IBoat newBoat);
        List<IMember> GetAll();
        List<IMember> GetAllByType(MemberType memberType);
        void PrintAll();
        void AdminPrintAll();
    }
}
