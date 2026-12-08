using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IEvent
    {
        public string Info { get; set; }
        public int ID { get; }
        IMember Creator { get; }
        DateTime StartDate { get; set; }
        DateTime EndDate { get; set; }
        public List<Registration> Registrations { get; set; }

        public void PrintAllRegistered();
        public string ToString();
    }
}
