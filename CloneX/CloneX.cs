using System;
using System.Collections.Generic;
using System.Text;

namespace CloneX
{
    public class CloneX
    {
        private List<User> users;
        private List<Post> posts;

        public CloneX()
        {
            users = new List<User>();
            posts = new List<Post>();
        }

        public List<User> Users
        {
            get { return users; }
        }

        //register a user
        public void RegisterUser(string username, string password)
        {
            User user = new User(users.Count + 1, username, password);
            users.Add(user);
        }

        //login
        public User? Login(string username, string password)
        {
            foreach (User user in users)
            {
                if (user.Username == username && user.Password == password)
                {
                    return user;
                }
            }

            return null;
        }

        //add a post
        public void AddPost(Post post)
        {
            post.PostId = posts.Count + 1;
            posts.Add(post);

            if (!post.Author.Posts.Contains(post))
            {
                post.Author.Posts.Add(post);
            }
        }

        public List<Post> GetFeed()
        {
            return posts;
        }

    }
}
