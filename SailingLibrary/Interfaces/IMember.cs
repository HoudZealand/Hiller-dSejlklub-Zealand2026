using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IMember
    {
        string Name { get; }
        string Phone { get; }
        bool IsAdmin { get; set; }
        void ChangeName(IMember member);
        void ChangePhone(IMember member);
    }
}
