using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IBooking
    {
        DateTime StartDate { get; }
        DateTime EndDate { get; }
        Boat TheBoat { get; }
        //void StartBooking();
        void EndBooking();
    }
}
