using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Models
{
    public class Registration
    {
        #region properties
        public bool Registered { get; set; }
        public int NoOfPeople { get; set; }
        public string? Comment { get; set; }
        public IMember Member { get; }
        #endregion
        #region constructor
        public Registration(bool registered, int noOfPeople, string? comment, IMember member)
        {
            Registered = registered;
            NoOfPeople = noOfPeople;
            Comment = comment;
            Member = member;
        }
        #endregion
        #region methods
        public override string ToString()
        {
            return $"Member: {Member.Name}, Registered: {Registered}" + (Registered ? $", Amount of people: {NoOfPeople}" : "") + ((Comment != null) ? $", Comment: {Comment}" : "");
        }
        #endregion
    }
}
