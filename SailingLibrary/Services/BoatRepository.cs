using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Services
{
    public class BoatRepository : IBoatRepository
    {
        #region Instance fields
        public Dictionary<int, IBoat> _boats;
        #endregion 
        #region properties
        public int Count { get { return _boats.Count; } }
        #endregion

        #region constructor

        public BoatRepository()
        {
            _boats = new();
        }
        #endregion
        #region methods
        public void AddBoat(IBoat boat)
        {
            _boats.Add(boat.ID, boat);
        }

        public List<IBoat> GetAll()
        {   
            return _boats.Values.ToList();
        }

        public List<IBoat> GetBoatsByType(BoatType boatType)
        {
            List<IBoat> returnList = new();
            foreach (IBoat boat in _boats.Values)
            {
                if (boat.TheBoatType == boatType) returnList.Add(boat);
            }
            return returnList;
        }

        public IBoat GetBoatByName(string name)
        {
            foreach (IBoat b in _boats.Values)
            {
                if (b.Name == name) return b;
            }
            throw new ArgumentException("Boat does not exist!");
        }

        public void PrintAll()
        {
            
            foreach (IBoat boat in _boats.Values)
            {
                Console.WriteLine(boat.ToString());
            }
        }

        public void RemoveBoat(int ID)
        {
            if (!_boats.ContainsKey(ID)) throw new ArgumentException("Boat does not exist!");
            _boats.Remove(ID);
        }

        public void UpdateBoat(int ID, BoatType boatType, string? name, string? model)
        {
            _boats[ID].ChangeBoatType(boatType);
            if (name != null || name.Length > 0) _boats[ID].ChangeName(name);
            if (model != null || model.Length > 0) _boats[ID].ChangeModel(model);
        }
        #endregion
    }
}
