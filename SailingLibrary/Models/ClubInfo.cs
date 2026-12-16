using System;
using System.Collections.Generic;
using System.Text;
using SailingLibrary.Services;

namespace SailingLibrary.Models
{
    public class ClubInfo
    {
        #region instance fields
        private static ClubInfo theInstance = null;
        #endregion
        #region properties
        public string Name { get; private set; }
        public string HeadAdmin { get; private set; }
        #endregion
        #region constructor
        private ClubInfo(string name, string headAdmin)
        {
            Name = name;
            HeadAdmin = headAdmin;

        }
        #endregion
        #region methods
        public static ClubInfo getInstance()
        {
            if (theInstance == null)
            {
                theInstance = new ClubInfo("Hillerød Sejlklub", "Niels Henrik Meedom.");
            }
            return theInstance;
        }
        public override string ToString()
        {
            return $"Velkommen til {Name}. Vores leder er {HeadAdmin}";
        }
        #endregion
    }
}
