using System;
using System.Collections.Generic;
using System.Text;
using SailingLibrary.Models;

namespace SailingLibrary.Interfaces
{
    public interface IRepair
    {
        DateTime Date { get; }
        Member RepairResponsible { get; }
        double Price { get; }
    }
}
