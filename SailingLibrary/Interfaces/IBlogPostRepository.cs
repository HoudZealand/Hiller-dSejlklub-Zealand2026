using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IBlogPostRepository
    {
        #region Properties
        public int Count { get; }
        #endregion Properties

        #region Methods
        public void AddPost(IBlogPost post);
        public void RemovePost(int id);
        public void UpdatePost(int id, string info);
        public void PrintAll();
        public List<IBlogPost> GetAll();
        public IBlogPost GetByID(int id);
        public string ToString();
        #endregion Methods

    }
}
