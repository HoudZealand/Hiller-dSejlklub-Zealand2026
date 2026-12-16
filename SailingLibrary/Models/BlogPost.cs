using System;
using System.Collections.Generic;
using System.Text;
using SailingLibrary.Interfaces;

namespace SailingLibrary.Models
{
    public class BlogPost : IBlogPost
    {
        #region properties
        private static int globalId;
        private static int NewID { get { return ++globalId; } }
        public int ID { get; }
        public DateTime CreationDate { get; set; }
        public IMember Creator { get; }
        public string Info { get; set; }
        #endregion
        #region constructor
        public BlogPost(DateTime creationDate, IMember creator, string info)
        {
            CreationDate = creationDate;
            Creator = creator;
            Info = info;
            ID = NewID;
        }
        #endregion
        #region methods
        public override string ToString()
        {
            return $"ID: {ID}, Creation Date: {CreationDate}, Creator: {Creator}, Info: {Info}";
        }
        #endregion
    }
}
