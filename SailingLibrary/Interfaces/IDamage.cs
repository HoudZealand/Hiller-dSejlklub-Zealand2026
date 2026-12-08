using System;
using System.Collections.Generic;
using System.Text;
using SailingLibrary.Models;

namespace SailingLibrary.Interfaces
{
    public interface IDamage
    {
        #region properties
        DateTime CreationDate { get; }
        IMember DamageResponsible { get; }
        string Description { get; }
        #endregion

        #region methods
        public string ToString();

        #endregion

    }
}
