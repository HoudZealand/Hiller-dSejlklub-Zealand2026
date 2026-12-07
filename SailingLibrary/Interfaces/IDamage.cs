using System;
using System.Collections.Generic;
using System.Text;
using SailingLibrary.Models;

namespace SailingLibrary.Interfaces
{
    public interface IDamage
    {
        #region properties
        DateTime Date { get; }
        Member DamageResponsible { get; }
        string Description { get; }
        #endregion



    }
}
