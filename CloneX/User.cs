using System;
using System.Collections.Generic;
using System.Text;

namespace CloneX
{
    public class User
    {
        private int userId;
        private string username;
        private string password;
        private List<Post> posts;
        private List<User> following;

        public User(int userId, string username, string password)
        {
            this.userId = userId;
            this.username = username;
            this.password = password;

            posts = new List<Post>();
            following = new List<User>();

        }

        public string Username
        {
            get { return username; }
        }

        internal string Password
        {
            get { return password; }
        }
        public List<Post> Posts
        {
            get { return posts; }
        }

        //create a post
        public Post CreatePost(string content)
        {
            Post post = new TextPost(0, this, content);
            posts.Add(post);
            return post;
        }

        public void Follow(User user)
        {
            following.Add(user);
        }

        //follow a user
        public void Like(Post post)
        {
            post.Likes++;
        }

        //get timeline
        public List<Post> GetTimeline()
        {
            List<Post> timline = new List<Post>();

            foreach (Post post in posts)
            {
                timline.Add(post);
            }

            foreach (User user in following)
            {
                foreach (Post post in user.posts)
                {
                    timline.Add(post);
                }
            }

            return timline;
        }
    }
}
