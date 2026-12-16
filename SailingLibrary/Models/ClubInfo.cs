using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Models
{
    public class ClubInfo
    {
        #region properties
        private static ClubInfo theInstance = null;
        public string Name { get; set; }
        #endregion
        #region constructor
        private ClubInfo(string name)
        {
            Name = name;

        }
        #endregion
        #region methods
        public static ClubInfo getInstance()
        {
            if (theInstance == null)
            {
                theInstance = new ClubInfo("Hillerød Sejlklub");
            }
            return theInstance;
        }
        public override string ToString()
        {
            return $"Velkommen til {Name}";
        }
        #endregion
    }
}
