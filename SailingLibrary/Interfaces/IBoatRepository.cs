using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IBoatRepository
    {
        #region properties
        int Count { get; }
        #endregion
        #region properties
        void AddBoat(IBoat boat);
        void RemoveBoat(int ID);
        void UpdateBoat(int ID, BoatType boatType, string? name, string? model);
        List<IBoat> GetAll();
        List<IBoat> GetBoatsByType(BoatType boatType);
        IBoat GetBoatByName(string name);
        void PrintAll();
        string ToString();
        #endregion
    }
}
