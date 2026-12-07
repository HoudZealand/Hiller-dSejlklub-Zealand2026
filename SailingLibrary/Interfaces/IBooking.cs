using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IBooking
    {
        #region Properties
        DateTime StartDate { get; }
        DateTime EndDate { get; }
        string? Destination { get; }
        IBoat TheBoat { get; }
        #endregion Properties

        #region Methods
        //void StartBooking();
        void SetDestination(string destination);
        void EndBooking();
        #endregion Methods
    }
}
