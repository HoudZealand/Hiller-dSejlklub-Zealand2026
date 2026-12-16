using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Models
{
    public class Damage : IDamage
    {
        #region properties
        public DateTime CreationDate { get; private set; }

        public IMember DamageResponsible { get; private set; }

        public string Description { get; private set; }
        #endregion

        public Damage(DateTime creationDate, IMember damageResponsible, string description)
        {
            CreationDate = creationDate;
            DamageResponsible = damageResponsible;
            Description = description;
        }

        public override string ToString()
        {
            return $"{DamageResponsible.Name} har meldt følgende skade: {Description} d. {CreationDate.ToString("dd-MM-yyyy")}";
        }
}
}
