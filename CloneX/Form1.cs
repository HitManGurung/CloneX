namespace CloneX
{
    public partial class Form1 : Form
    {
        private CloneX app = new CloneX();
        private User? currentUser;

        public Form1()
        {
            InitializeComponent();
            lstTimeline.FormattingEnabled = true;
            lstTimeline.Format += lstTimeline_Format;
        }

        private void lstTimeline_Format(object sendder, ListControlConvertEventArgs e)
        {
            Post? post = e.ListItem as Post;

            if (post != null)
            {
                e.Value = "@" + post.Author.Username + " | " + post.Content + " | Likes: " + post.Likes;

                if (post is ReplyPost reply)
                {
                    e.Value = "[Reply to @" + reply.OriginalPost.Author.Username + ": " + reply.OriginalPost.Content + "] " + e.Value;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (currentUser != null)
            {
                lstTimeline.Items.Clear();
                foreach (Post post in currentUser.GetTimeline())
                {
                    lstTimeline.Items.Add(post);
                }
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            lstUsers.Items.Clear();
            lstUsers.DisplayMember = "Username";

            foreach (User user in app.Users)
            {
                lstUsers.Items.Add(user);
            }
        }

        private void btnReply_Click(object sender, EventArgs e)
        {
            Post? originalPost = lstTimeline.SelectedItem as Post;
            if (currentUser != null && originalPost != null && txtContent.Text != "")
            {
                Post reply = new ReplyPost(0, currentUser, txtContent.Text, originalPost);
                app.AddPost(reply);
                lstTimeline.Items.Add(reply);
                txtContent.Clear();

            }

        }

        private void txtContent_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            app.RegisterUser(txtUsername.Text, txtPassword.Text);
            MessageBox.Show("Register successful!");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            currentUser = app.Login(txtUsername.Text, txtPassword.Text);
            if (currentUser != null)
            {
                MessageBox.Show("welcome " + currentUser.Username);
            }
            else
            {
                MessageBox.Show("Invalid username or password");
            }
        }

        private void btnPost_Click(object sender, EventArgs e)
        {
            if (currentUser != null && txtContent.Text != "")
            {
                Post post = currentUser.CreatePost(txtContent.Text);
                app.AddPost(post);
                lstTimeline.Items.Add(post);
                txtContent.Clear();
            }
        }

        private void btnLike_Click(object sender, EventArgs e)
        {
            Post? post = lstTimeline.SelectedItem as Post;
            if (currentUser != null && post != null)
            {
                currentUser.Like(post);
                int index = lstTimeline.SelectedIndex;

                lstTimeline.Items.RemoveAt(index);
                lstTimeline.Items.Insert(index, post);
                lstTimeline.SelectedIndex = index;
            }
        }

        private void btnFollow_Click(object sender, EventArgs e)
        {
            User? user = lstUsers.SelectedItem as User;
            if (currentUser != null && user != null)
            {
                currentUser.Follow(user);
                MessageBox.Show("Following @" + user.Username);
            }
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            if (currentUser != null)
            {
                User? user = lstUsers.SelectedItem as User;
                if (user == null)
                {
                    user = currentUser;
                }

                lstTimeline.Items.Clear();

                foreach (Post post in user.Posts)
                {
                    lstTimeline.Items.Add(post);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lstUsers.Items.Clear();
            lstUsers.DisplayMember = "Username";

            foreach(User user in app.Users)
            {
                if(user.Username.ToLower().Contains(txtSearch.Text.ToLower()))
                {
                    lstUsers.Items.Add(user);
                }
            }

        }
    }
}
