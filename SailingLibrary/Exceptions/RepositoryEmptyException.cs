using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Exceptions
{
    public class RepositoryEmptyException : Exception
    {
        public RepositoryEmptyException() : base()
        {
            
        }
        public RepositoryEmptyException(string message) : base(message)
        {
            
        }
    }
}
