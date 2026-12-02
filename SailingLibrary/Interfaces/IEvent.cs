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

        public string ToString();
    }
}
