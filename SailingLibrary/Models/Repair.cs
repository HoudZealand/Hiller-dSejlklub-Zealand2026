using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Models
{
    public class Repair : IRepair
    {
        public DateTime CreationDate { get; private set; }

        public Member RepairResponsible { get; private set; }

        public double Price { get; private set; }
        public Damage TheDamage { get; private set; }
        public Repair(DateTime creationDate, Member repairResponsible, Double price, Damage theDamage)
        {
            CreationDate = creationDate;
            RepairResponsible = repairResponsible;
            Price = price;
            TheDamage = theDamage;
        }

        #region methods
        public override string ToString()
        {
            return $"{RepairResponsible.Name} har fikset følgende skade: {TheDamage.Description} d. {CreationDate.ToString("dd-MM-yyyy")} til prisen {Price.ToString("F2")}";
        }
        #endregion

    }
}
