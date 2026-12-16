using SailingLibrary.Exceptions;
using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Services
{
    public class BlogPostRepository : IBlogPostRepository
    {
        #region Instance fields
        private Dictionary<int, IBlogPost> _blogPosts;
        #endregion 
        #region properties
        public int Count { get { return _blogPosts.Count; } }
        #endregion
        #region methods
        public void AddPost(IBlogPost post)
        {
            if (_blogPosts.ContainsKey(post.ID)) throw new ArgumentException("Post already exists!");
            _blogPosts.Add(post.ID, post);
        }

        public List<IBlogPost> GetAll()
        {
            return _blogPosts.Values.ToList();
        }
        public IBlogPost GetByID(int id)
        {
            if(!_blogPosts.ContainsKey(id)) throw new ArgumentException("Post doesn't exist!");
            return _blogPosts[id];
        }

        public void PrintAll()
        {
            if (Count == 0) throw new RepositoryEmptyException("Repository is empty!");
            foreach(IBlogPost p in _blogPosts.Values)
            {
                Console.WriteLine(p.ToString());
            }
        }

        public void RemovePost(int id)
        {
            if (!_blogPosts.ContainsKey(id)) throw new ArgumentException("Post does not exist!");
            _blogPosts.Remove(id);
        }

        public void UpdatePost(int id, string info)
        {
            if (!_blogPosts.ContainsKey(id)) throw new ArgumentException("Post does not exist!");
            _blogPosts[id].Info = info;
        }

        public override string ToString()
        {
            string ret = $"Count: {Count}\nPosts:";

            if (Count == 0) ret += "\n| nothing here :(";
            else
            {
                foreach (IBlogPost p in _blogPosts.Values)
                {
                    ret += $"\n| {p.ToString()}";
                }
            }

            return ret;
        }
        #endregion
    }
}
