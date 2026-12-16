using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace SailingLibrary.Models
{
    public class Motorboat:Boat
    {
        #region Properties
        public int Horsepower { get; private set; }
        public double FuelAmount { get; private set; }
        public double FuelCapacity { get; private set; }
        public FuelType TheFuelType { get; private set; }

        #endregion Properties
        #region Constructor
        public Motorboat(string name, string model, BoatType theBoatType, int horsepower, double fuelCapacity, FuelType fuelType):base(name, model, theBoatType)
        {
            Horsepower = horsepower;
            FuelCapacity = fuelCapacity;
            FuelAmount = fuelCapacity;
            TheFuelType = fuelType;
        }
        #endregion Constructor
        #region methods
        public void SailMotorboat()
        {
            FuelAmount -= 1.0;
        }

        public void Refuel()
        {
            FuelAmount = FuelCapacity;
        }

        public override string ToString()
        {
            return base.ToString() + $"; Horsepower: {Horsepower}; Current fuel amount: {FuelAmount}; Fuel capacity: {FuelCapacity}; Fuel type: {TheFuelType}";
        }
        #endregion
    }
}