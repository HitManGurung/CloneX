using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata;
using System.Text;

namespace CloneX
{
    public abstract class Post
    {
        private int postId;
        private User author;
        private string content;
        private DateTime datePosted;
        private int likes;

        public Post(int postId, User author, string content)
        {
            this.postId = postId;
            this.author = author;
            this.content = content;
            datePosted = DateTime.Now;
            likes = 0;
        }

        public int PostId
        {
            get { return postId; }
            set { postId = value; }
        }

        public User Author
        {
            get { return author; }
        }

        public string Content
        {
            get { return content; }
        }

        public DateTime DatePosted
        {
            get { return datePosted; }
        }

        public int Likes
        {
            get { return likes; }
            set { likes = value; }
        }

        public abstract void DisplayPost();
    }
}
