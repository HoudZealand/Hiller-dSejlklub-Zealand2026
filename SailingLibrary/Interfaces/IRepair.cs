using System;
using System.Collections.Generic;
using System.Text;
using SailingLibrary.Models;

namespace SailingLibrary.Interfaces
{
    public interface IRepair
    {
        #region Properties
        DateTime CreationDate { get; }
        IMember RepairResponsible { get; }
        double Price { get; }
        IDamage TheDamage { get; }
        #endregion Properties

        #region Methods
        public string ToString();
        #endregion Methods
    }
}
