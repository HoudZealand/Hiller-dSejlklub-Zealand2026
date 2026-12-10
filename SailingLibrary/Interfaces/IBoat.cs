using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IBoat
    {
        int ID { get; }
        string Name { get; }
        string Model { get; }
        BoatType TheBoatType { get;  }
        bool IsBooked { get; }
        int BookingCount { get; }
        List<IDamage> Damages { get; }
        List<IRepair> Repairs { get; }

        void ChangeName(string name);
        void ChangeModel(string model);
        void ChangeBoatType(BoatType boatType);
        void ToggleBooked();
        string ToString();
        void PrintDamages();
        void PrintRepairs();
        void AddDamage(Damage damage);
        void AddRepair(Repair repair);
    }
}
