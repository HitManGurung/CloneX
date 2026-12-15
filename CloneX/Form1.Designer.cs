namespace CloneX
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnHome = new Button();
            btnProfile = new Button();
            btnPeople = new Button();
            btnSearch = new Button();
            txtContent = new TextBox();
            btnPost = new Button();
            lstTimeline = new ListBox();
            btnLike = new Button();
            btnReply = new Button();
            txtSearch = new TextBox();
            lstUsers = new ListBox();
            btnFollow = new Button();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnRegister = new Button();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // btnHome
            // 
            btnHome.Location = new Point(12, 12);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(75, 23);
            btnHome.TabIndex = 0;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += button1_Click_1;
            // 
            // btnProfile
            // 
            btnProfile.Location = new Point(12, 41);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(75, 23);
            btnProfile.TabIndex = 1;
            btnProfile.Text = "Profile";
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnPeople
            // 
            btnPeople.Location = new Point(12, 70);
            btnPeople.Name = "btnPeople";
            btnPeople.Size = new Size(75, 23);
            btnPeople.TabIndex = 2;
            btnPeople.Text = "People";
            btnPeople.UseVisualStyleBackColor = true;
            btnPeople.Click += button1_Click_2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(12, 166);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtContent
            // 
            txtContent.Location = new Point(118, 109);
            txtContent.Multiline = true;
            txtContent.Name = "txtContent";
            txtContent.PlaceholderText = "What's on your mind?";
            txtContent.Size = new Size(287, 51);
            txtContent.TabIndex = 4;
            txtContent.TextChanged += txtContent_TextChanged;
            // 
            // btnPost
            // 
            btnPost.BackColor = Color.DeepSkyBlue;
            btnPost.ForeColor = Color.White;
            btnPost.Location = new Point(330, 164);
            btnPost.Name = "btnPost";
            btnPost.Size = new Size(75, 23);
            btnPost.TabIndex = 5;
            btnPost.Text = "Post";
            btnPost.UseVisualStyleBackColor = false;
            btnPost.Click += btnPost_Click;
            // 
            // lstTimeline
            // 
            lstTimeline.FormattingEnabled = true;
            lstTimeline.HorizontalScrollbar = true;
            lstTimeline.Location = new Point(118, 193);
            lstTimeline.Name = "lstTimeline";
            lstTimeline.Size = new Size(287, 109);
            lstTimeline.TabIndex = 6;
            // 
            // btnLike
            // 
            btnLike.Location = new Point(118, 305);
            btnLike.Name = "btnLike";
            btnLike.Size = new Size(45, 26);
            btnLike.TabIndex = 7;
            btnLike.Text = "Like";
            btnLike.UseVisualStyleBackColor = true;
            btnLike.Click += btnLike_Click;
            // 
            // btnReply
            // 
            btnReply.Location = new Point(169, 307);
            btnReply.Name = "btnReply";
            btnReply.Size = new Size(75, 23);
            btnReply.TabIndex = 8;
            btnReply.Text = "Reply";
            btnReply.UseVisualStyleBackColor = true;
            btnReply.Click += btnReply_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 137);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Users";
            txtSearch.Size = new Size(77, 23);
            txtSearch.TabIndex = 9;
            // 
            // lstUsers
            // 
            lstUsers.FormattingEnabled = true;
            lstUsers.Location = new Point(16, 208);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(71, 94);
            lstUsers.TabIndex = 10;
            // 
            // btnFollow
            // 
            btnFollow.Location = new Point(12, 308);
            btnFollow.Name = "btnFollow";
            btnFollow.Size = new Size(75, 23);
            btnFollow.TabIndex = 11;
            btnFollow.Text = "Follow";
            btnFollow.UseVisualStyleBackColor = true;
            btnFollow.Click += btnFollow_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(118, 12);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(100, 23);
            txtUsername.TabIndex = 12;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(118, 41);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 13;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(118, 70);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(58, 23);
            btnRegister.TabIndex = 14;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(183, 72);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(61, 21);
            btnLogin.TabIndex = 15;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(412, 485);
            Controls.Add(btnLogin);
            Controls.Add(btnRegister);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(btnFollow);
            Controls.Add(lstUsers);
            Controls.Add(txtSearch);
            Controls.Add(btnReply);
            Controls.Add(btnLike);
            Controls.Add(lstTimeline);
            Controls.Add(btnPost);
            Controls.Add(txtContent);
            Controls.Add(btnSearch);
            Controls.Add(btnPeople);
            Controls.Add(btnProfile);
            Controls.Add(btnHome);
            Name = "Form1";
            Text = "Home";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHome;
        private Button btnProfile;
        private Button btnPeople;
        private Button btnSearch;
        private TextBox txtContent;
        private Button btnPost;
        private ListBox lstTimeline;
        private Button btnLike;
        private Button btnReply;
        private TextBox txtSearch;
        private ListBox lstUsers;
        private Button btnFollow;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnRegister;
        private Button btnLogin;
    }
}
