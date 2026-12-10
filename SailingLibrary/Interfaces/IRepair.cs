using System;
using System.Collections.Generic;
using System.Text;
using SailingLibrary.Models;

namespace SailingLibrary.Interfaces
{
    public interface IRepair
    {

        DateTime CreationDate { get; }
        IMember RepairResponsible { get; }
        double Price { get; }
        IDamage TheDamage { get; }


        public string ToString();
    }
}
