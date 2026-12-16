using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;


namespace SailingLibrary.Models
{
    public class Boat : IBoat
    {
        #region Instance fields
        private static int globalID;
        #endregion 
        #region properties
        private static int NewID { get { return ++globalID; } }
        
        public int ID { get; private set; }

        public string Name { get; private set; }

        public string Model { get; private set; }

        public BoatType TheBoatType { get; private set; }
        public bool IsBooked { get; private set; }
        public int BookingCount { get; private set; }

        public List<IDamage> Damages { get; private set; }
        public List<IRepair> Repairs { get; private set; }
        #endregion
        #region constructor
        public Boat(string name, string model, BoatType theBoatType)
        {
            Name = name;
            Model = model;
            TheBoatType = theBoatType;
            ID = NewID;
            Damages = new();
            Repairs = new();

        }
        #endregion
        #region methods
        public void ChangeName(string name)
        {
            Name = name;
        }

        public void ChangeModel(string model)
        {
            Model = model;
        }

        public void ChangeBoatType(BoatType boatType)
        {
            TheBoatType = boatType;
        }

        public void ToggleBooked()
        {
            if (IsBooked)
            {
                IsBooked = false;
            }
            else { IsBooked = true; BookingCount++; }
        }

        public void PrintDamages()
        {
            foreach(Damage damage in Damages)
            {
                Console.WriteLine(damage.ToString());
            }
        }
        public void PrintRepairs()
        {
            foreach (Repair repair in Repairs)
            {
                Console.WriteLine(repair.ToString());
            }
        }
        public void AddDamage(Damage damage)
        {
            Damages.Add(damage);
        }

        public void AddRepair(Repair repair)
        {
            Repairs.Add(repair);
            Damages.Remove(repair.TheDamage);
        }

        public override string ToString()
        {
            return $"Name: {Name}; Model: {Model}; Boat Type: {TheBoatType}; Is booked: {IsBooked}";
        }
        #endregion
    }
}
