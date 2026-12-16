using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Models
{
    public class Repair : IRepair
    {
        #region properties
        public DateTime CreationDate { get; private set; }

        public IMember RepairResponsible { get; private set; }

        public double Price { get; private set; }
        public IDamage TheDamage { get; private set; }
        #endregion
        #region constructor
        public Repair(DateTime creationDate, IMember repairResponsible, Double price, IDamage theDamage)
        {
            CreationDate = creationDate;
            RepairResponsible = repairResponsible;
            Price = price;
            TheDamage = theDamage;
        }
        #endregion
        #region methods
        public override string ToString()
        {
            return $"{RepairResponsible.Name} har fikset følgende skade: {TheDamage.Description} d. {CreationDate.ToString("dd-MM-yyyy")} til prisen {Price.ToString("F2")}";
        }
        #endregion

    }
}
