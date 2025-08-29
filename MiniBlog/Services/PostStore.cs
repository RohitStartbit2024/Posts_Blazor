using MiniBlog.Models;
using System.Collections.Concurrent;

namespace MiniBlog.Services
{
    public interface IPostStore
    {
        IEnumerable<Post> All();
        Post Add(string title, string content);
        bool Delete(Guid id);
        Post? Get(Guid id);
    }
    public class PostStore : IPostStore
    {
        private readonly ConcurrentDictionary<Guid, Post> _posts = new();

        public IEnumerable<Post> All() => _posts.Values.OrderByDescending(p => p.CreatedUtc);

        public Post Add(string title, string content)
        {
            var post = new Post(Guid.NewGuid(), title, content, DateTime.UtcNow);
            _posts[post.Id] = post;
            return post;
        }

        public bool Delete(Guid id) => _posts.TryRemove(id, out _);

        public Post? Get(Guid id) => _posts.TryGetValue(id, out var p) ? p : null;
    }
}
