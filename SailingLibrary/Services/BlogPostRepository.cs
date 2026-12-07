using SailingLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Services
{
    public class BlogPostRepository : IBlogPostRepository
    {
        private Dictionary<int, IBlogPost> _blogPosts;
        public int Count { get { return _blogPosts.Count; } }

        public void AddPost(IBlogPost post)
        {
            if (_blogPosts.ContainsKey(post.ID)) throw new ArgumentException("Post already exists!");
            _blogPosts.Add(post.ID, post);
        }

        public List<IBlogPost> GetAll()
        {
            return _blogPosts.Values.ToList();
        }

        public void PrintAll()
        {
            if (Count == 0) throw new NullReferenceException("Repository is empty!");
            foreach(IBlogPost p in _blogPosts.Values)
            {
                Console.WriteLine(p.ToString());
            }
        }

        public void RemovePost(IBlogPost post)
        {
            if (!_blogPosts.ContainsKey(post.ID)) throw new ArgumentException("Post does not exist!");
            _blogPosts.Remove(post.ID);
        }

        public void UpdatePost(int id, DateTime creationDate, string info)
        {
            if (!_blogPosts.ContainsKey(id)) throw new ArgumentException("Post does not exist!");
            _blogPosts[id].CreationDate = creationDate;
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
    }
}
