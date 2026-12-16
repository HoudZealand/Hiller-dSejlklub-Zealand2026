using System;
using System.Collections.Generic;
using System.Text;
using SailingLibrary.Interfaces;

namespace SailingLibrary.Models
{
    public class Event : IEvent
    {
        #region Instance fields
        private static int globalID;
        #endregion 
        #region properties
        private static int NewID { get { return ++globalID; } }
        public int ID { get; }
        public string Info { get; set; }
        public IMember Creator { get; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<Registration> Registrations { get; set; }
        #endregion
        #region constructor
        public Event(string info, IMember creator, DateTime startDate, DateTime endDate)
        {
            ID = NewID;
            Info = info;
            Creator = creator;
            StartDate = startDate;
            EndDate = endDate;
            Registrations = new List<Registration>();
        }
        #endregion
        #region methods
        public void PrintAllRegistered()
        {
            foreach(Registration r in Registrations)
            {
                Console.WriteLine(r.ToString());
            }
        }

        public override string ToString()
        {
            return $"ID: {ID}, Creator: {Creator}, Info: {Info}, Start Date: {StartDate}, End Date: {EndDate}";
        }
        #endregion
    }
}
