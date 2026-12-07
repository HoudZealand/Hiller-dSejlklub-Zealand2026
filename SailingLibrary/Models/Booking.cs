using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Models
{
    public class Booking:IBooking
    {
        #region Properties
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public string? Destination { get; private set; }
        public IBoat TheBoat { get; private set; }
        #endregion Properties

        #region Constructor
        public Booking(IBoat boat, int startDay, int startMonth, int startYear, int endDay, int endMonth, int endYear)
        {
            if (boat.IsBooked)
            {
                throw new ArgumentException("Boat has already been booked");
            }
            StartDate = new DateTime(startYear, startMonth, startDay);
            EndDate = new DateTime(endYear, endMonth, endDay);
            TheBoat = boat;
            TheBoat.ToggleBooked();
        }
        #endregion Constructor

        #region Methods
        /*public void StartBooking()
        {
            StartDate = DateTime.Now;
        }*/

        public void SetDestination(string destination)
        {
            Destination = destination;
        }

        public void EndBooking()
        {
            TheBoat.ToggleBooked();
        }
        #endregion Methods
    }
}
