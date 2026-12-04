using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace CloneX
{
    public class TextPost : Post
    {
        public TextPost(int postId, User author, string content)
            : base(postId, author, content)
        {

        }

        public override void DisplayPost()
        {
            Console.WriteLine("@" + Author.Username);
            Console.WriteLine(DatePosted);
            Console.WriteLine(Content);
            Console.WriteLine("Likes: " + Likes);
        }
    }
}
