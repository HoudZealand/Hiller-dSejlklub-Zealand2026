using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IBlogPostRepository
    {
        public int Count { get; }

        public void AddPost(IBlogPost post);
        public void RemovePost(IBlogPost post);
        public void UpdatePost(int id, DateTime creationDate, string info);
        public void PrintAll();
        public List<IBlogPost> GetAll();
        public string ToString();

    }
}
