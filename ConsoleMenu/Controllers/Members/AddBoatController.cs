using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Controllers.Members
{
    public class AddBoatController
    {
        IBoatRepository _boatRepository;
        public IBoat Boat { get; set; }

        public AddBoatController(string name, string model, BoatType boatType, IBoatRepository boatRepository)
        {

            Boat = new Boat(name, model, boatType);
            _boatRepository = boatRepository;
        }

        public void AddBoat()
        {
            _boatRepository.AddBoat(Boat);
        }
    }
}
