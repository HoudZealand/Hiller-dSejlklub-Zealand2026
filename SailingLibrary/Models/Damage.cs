using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Models
{
    public class Damage : IDamage
    {
        public DateTime Date { get; private set; }

        public Member DamageResponsible { get; private set; }

        public string Description { get; private set; }
}
}
