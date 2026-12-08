using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Models
{
    public class Repair : IRepair
    {
        public DateTime Date { get; private set; }

        public Member RepairResponsible { get; private set; }

        public double Price { get; private set; }
    }
}
