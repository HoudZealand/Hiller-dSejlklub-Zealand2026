using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Controllers.Boats
{
    public class AddBoatController
    {
        #region properties
        IBoatRepository _boatRepository;
        public IBoat Boat { get; set; }
        #endregion

        #region constructor

        public AddBoatController(string name, string model, BoatType boatType, IBoatRepository boatRepository)
        {
            Boat = new Boat(name, model, boatType);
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
