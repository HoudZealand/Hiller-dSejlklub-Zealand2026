using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IBlogPost
    {
        public int ID { get; }
        public DateTime CreationDate { get; set; }
        public IMember Creator { get; }
        public string Info { get; set; }

        public string ToString();
    }
}
