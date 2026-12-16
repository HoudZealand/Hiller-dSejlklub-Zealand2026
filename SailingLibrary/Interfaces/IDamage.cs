using System;
using System.Collections.Generic;
using System.Text;
using SailingLibrary.Models;

namespace SailingLibrary.Interfaces
{
    public interface IDamage
    {
        #region Properties
        DateTime CreationDate { get; }
        IMember DamageResponsible { get; }
        string Description { get; }
        #endregion

        #region Methods
        public string ToString();

        #endregion

    }
}
