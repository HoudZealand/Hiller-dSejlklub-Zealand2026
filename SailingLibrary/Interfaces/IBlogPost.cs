using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IBlogPost
    {
        #region Properties
        public int ID { get; }
        public DateTime CreationDate { get; set; }
        public IMember Creator { get; }
        public string Info { get; set; }
        #endregion Properties

        #region Methods
        public string ToString();
        #endregion Methods
    }
}
