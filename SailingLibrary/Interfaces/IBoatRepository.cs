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
        void UpdateBoat(int ID, BoatType boatType, string? name, string? model);
        List<IBoat> GetAll();
        List<IBoat> GetBoatsByType(BoatType boatType);
        void PrintAll();
        string ToString();
    }
}
