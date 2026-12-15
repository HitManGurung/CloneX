using System;
using System.Collections.Generic;
using System.Text;

namespace CloneX
{
    public class ReplyPost : Post
    {
        private Post originalPost;
        public ReplyPost(int postId, User author, string content, Post originalPost)
           : base(postId, author, content)
        {
            this.originalPost = originalPost;
        }
        
        public Post OriginalPost
        {
            get { return originalPost; }
        }

        public override void DisplayPost()
        {
            Console.WriteLine("@" + Author.Username);
            Console.WriteLine("Replying to @" + originalPost.Author.Username);
            Console.WriteLine(DatePosted);
            Console.WriteLine(Content);
            Console.WriteLine("Likes: " + Likes);
        }
    }
}
