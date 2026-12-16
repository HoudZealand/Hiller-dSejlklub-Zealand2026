using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Controllers.Boats
{
    public class AddMotorboatController
    {
        #region properties
        IBoatRepository _boatRepository;
        public IBoat Boat { get; set; }
        #endregion
        #region constructor
        public AddMotorboatController(string name, string model, BoatType boatType, int horsepower, double fuelCapacity, FuelType fuelType, IBoatRepository boatRepository)
        {
            Boat = new Motorboat(name, model, boatType, horsepower, fuelCapacity, fuelType);
            _boatRepository = boatRepository;
        }
        #endregion
        #region methods
        public void AddBoat()
        {
            _boatRepository.AddBoat(Boat);
        }
        #endregion
    }
}
