using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IMember
    {
        #region Properties
        string Name { get; }
        string Phone { get; }
        string Email { get; }
        string Address { get; }
        Booking? TheBooking { get; }
        int BookingCount { get; }
        MemberType TheMemberType { get; }
        #endregion Properties

        #region Methods
        void ChangeName(string name);
        void ChangePhone(string phone);
        void ChangeEmail(string email);
        void ChangeAddress(string address);
        void ChangeMemberType(MemberType memberType);
        void BookBoat(IBoat boat, int startDay, int startMonth, int startYear, int endDay, int endMonth, int endYear);
        void EndBooking();
        string AdminToString();
        #endregion Methods
    }
}
