namespace Group1__INF164
{
    partial class HomeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeForm));
            pbxicon = new PictureBox();
            lblwelcome = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            lblGenreInput = new Label();
            lblAlbumInput = new Label();
            lblArtsitInput = new Label();
            txtArtist = new TextBox();
            txtAlbum = new TextBox();
            txtGenre = new TextBox();
            btnFavouritePlaylists = new Button();
            lblTotalTime = new Label();
            lblTotalTracks = new Label();
            lblTotalPlaylists = new Label();
            label1 = new Label();
            btnUploadSong = new Button();
            lblcoverartpicture = new Label();
            txtplaylistname = new TextBox();
            pbxcoverart = new PictureBox();
            btnViewPlaylist = new Button();
            btnBrowse = new Button();
            btnAddPlaylist = new Button();
            lstPlaylistsongs = new ListBox();
            lstPlaylist = new ListBox();
            ((System.ComponentModel.ISupportInitialize)pbxicon).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxcoverart).BeginInit();
            SuspendLayout();
            // 
            // pbxicon
            // 
            pbxicon.Location = new Point(13, 27);
            pbxicon.Margin = new Padding(2, 3, 2, 3);
            pbxicon.Name = "pbxicon";
            pbxicon.Size = new Size(80, 69);
            pbxicon.TabIndex = 0;
            pbxicon.TabStop = false;
            // 
            // lblwelcome
            // 
            lblwelcome.AutoSize = true;
            lblwelcome.Font = new Font("Segoe UI Semibold", 12F);
            lblwelcome.ForeColor = Color.White;
            lblwelcome.Location = new Point(118, 41);
            lblwelcome.Margin = new Padding(2, 0, 2, 0);
            lblwelcome.Name = "lblwelcome";
            lblwelcome.Size = new Size(52, 28);
            lblwelcome.TabIndex = 1;
            lblwelcome.Text = "-----";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(lblwelcome);
            groupBox1.Controls.Add(pbxicon);
            groupBox1.Location = new Point(13, 9);
            groupBox1.Margin = new Padding(2, 3, 2, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2, 3, 2, 3);
            groupBox1.Size = new Size(934, 115);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(lblGenreInput);
            groupBox2.Controls.Add(lblAlbumInput);
            groupBox2.Controls.Add(lblArtsitInput);
            groupBox2.Controls.Add(txtArtist);
            groupBox2.Controls.Add(txtAlbum);
            groupBox2.Controls.Add(txtGenre);
            groupBox2.Controls.Add(btnFavouritePlaylists);
            groupBox2.Controls.Add(lblTotalTime);
            groupBox2.Controls.Add(lblTotalTracks);
            groupBox2.Controls.Add(lblTotalPlaylists);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(btnUploadSong);
            groupBox2.Controls.Add(lblcoverartpicture);
            groupBox2.Controls.Add(txtplaylistname);
            groupBox2.Controls.Add(pbxcoverart);
            groupBox2.Controls.Add(btnViewPlaylist);
            groupBox2.Controls.Add(btnBrowse);
            groupBox2.Controls.Add(btnAddPlaylist);
            groupBox2.Controls.Add(lstPlaylistsongs);
            groupBox2.Controls.Add(lstPlaylist);
            groupBox2.Location = new Point(14, 131);
            groupBox2.Margin = new Padding(2, 3, 2, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2, 3, 2, 3);
            groupBox2.Size = new Size(933, 668);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Enter += groupBox2_Enter;
            // 
            // lblGenreInput
            // 
            lblGenreInput.AutoSize = true;
            lblGenreInput.BackColor = Color.White;
            lblGenreInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGenreInput.Location = new Point(615, 312);
            lblGenreInput.Name = "lblGenreInput";
            lblGenreInput.Size = new Size(115, 28);
            lblGenreInput.TabIndex = 14;
            lblGenreInput.Text = "Genre Input";
            // 
            // lblAlbumInput
            // 
            lblAlbumInput.AutoSize = true;
            lblAlbumInput.BackColor = Color.White;
            lblAlbumInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAlbumInput.Location = new Point(615, 242);
            lblAlbumInput.Name = "lblAlbumInput";
            lblAlbumInput.Size = new Size(121, 28);
            lblAlbumInput.TabIndex = 14;
            lblAlbumInput.Text = "Album input";
            // 
            // lblArtsitInput
            // 
            lblArtsitInput.AutoSize = true;
            lblArtsitInput.BackColor = Color.White;
            lblArtsitInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblArtsitInput.Location = new Point(615, 176);
            lblArtsitInput.Name = "lblArtsitInput";
            lblArtsitInput.Size = new Size(110, 28);
            lblArtsitInput.TabIndex = 14;
            lblArtsitInput.Text = "Artist Input";
            // 
            // txtArtist
            // 
            txtArtist.Location = new Point(775, 176);
            txtArtist.Name = "txtArtist";
            txtArtist.Size = new Size(125, 27);
            txtArtist.TabIndex = 13;
            // 
            // txtAlbum
            // 
            txtAlbum.Location = new Point(775, 242);
            txtAlbum.Name = "txtAlbum";
            txtAlbum.Size = new Size(125, 27);
            txtAlbum.TabIndex = 13;
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(775, 316);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(125, 27);
            txtGenre.TabIndex = 13;
            // 
            // btnFavouritePlaylists
            // 
            btnFavouritePlaylists.Font = new Font("Segoe UI Semibold", 10F);
            btnFavouritePlaylists.Location = new Point(405, 511);
            btnFavouritePlaylists.Margin = new Padding(2, 3, 2, 3);
            btnFavouritePlaylists.Name = "btnFavouritePlaylists";
            btnFavouritePlaylists.Size = new Size(144, 79);
            btnFavouritePlaylists.TabIndex = 12;
            btnFavouritePlaylists.Text = "Favourite Playlists";
            btnFavouritePlaylists.UseVisualStyleBackColor = true;
            btnFavouritePlaylists.Click += btnFavouritePlaylists_Click;
            // 
            // lblTotalTime
            // 
            lblTotalTime.AutoSize = true;
            lblTotalTime.ForeColor = SystemColors.ButtonHighlight;
            lblTotalTime.Location = new Point(522, 145);
            lblTotalTime.Name = "lblTotalTime";
            lblTotalTime.Size = new Size(135, 20);
            lblTotalTime.TabIndex = 11;
            lblTotalTime.Text = "Total time listened:";
            // 
            // lblTotalTracks
            // 
            lblTotalTracks.AutoSize = true;
            lblTotalTracks.BackColor = Color.Orange;
            lblTotalTracks.Location = new Point(522, 112);
            lblTotalTracks.Margin = new Padding(2, 0, 2, 0);
            lblTotalTracks.Name = "lblTotalTracks";
            lblTotalTracks.Size = new Size(105, 20);
            lblTotalTracks.TabIndex = 10;
            lblTotalTracks.Text = "Total Tracks : 0";
            // 
            // lblTotalPlaylists
            // 
            lblTotalPlaylists.AutoSize = true;
            lblTotalPlaylists.BackColor = Color.White;
            lblTotalPlaylists.Location = new Point(522, 66);
            lblTotalPlaylists.Margin = new Padding(2, 0, 2, 0);
            lblTotalPlaylists.Name = "lblTotalPlaylists";
            lblTotalPlaylists.Size = new Size(117, 20);
            lblTotalPlaylists.TabIndex = 9;
            lblTotalPlaylists.Text = "Total Playlists : 0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(522, 23);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(127, 20);
            label1.TabIndex = 4;
            label1.Text = "Statistical Insights";
            // 
            // btnUploadSong
            // 
            btnUploadSong.BackColor = Color.Transparent;
            btnUploadSong.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUploadSong.ForeColor = SystemColors.ControlText;
            btnUploadSong.Location = new Point(488, 429);
            btnUploadSong.Margin = new Padding(2, 3, 2, 3);
            btnUploadSong.Name = "btnUploadSong";
            btnUploadSong.Size = new Size(169, 32);
            btnUploadSong.TabIndex = 8;
            btnUploadSong.Text = "Upload Song ";
            btnUploadSong.UseVisualStyleBackColor = false;
            btnUploadSong.Click += btnUploadSong_Click;
            // 
            // lblcoverartpicture
            // 
            lblcoverartpicture.AutoSize = true;
            lblcoverartpicture.Font = new Font("Segoe UI Semibold", 14F);
            lblcoverartpicture.ForeColor = Color.White;
            lblcoverartpicture.Location = new Point(151, 23);
            lblcoverartpicture.Margin = new Padding(2, 0, 2, 0);
            lblcoverartpicture.Name = "lblcoverartpicture";
            lblcoverartpicture.Size = new Size(253, 32);
            lblcoverartpicture.TabIndex = 7;
            lblcoverartpicture.Text = "Add Cover Art Picture";
            lblcoverartpicture.Click += label1_Click;
            // 
            // txtplaylistname
            // 
            txtplaylistname.Location = new Point(206, 145);
            txtplaylistname.Margin = new Padding(2, 3, 2, 3);
            txtplaylistname.Name = "txtplaylistname";
            txtplaylistname.PlaceholderText = "Enter PlaylistName";
            txtplaylistname.Size = new Size(133, 27);
            txtplaylistname.TabIndex = 6;
            // 
            // pbxcoverart
            // 
            pbxcoverart.Image = Properties.Resources.usercoverart;
            pbxcoverart.Location = new Point(217, 47);
            pbxcoverart.Margin = new Padding(2, 3, 2, 3);
            pbxcoverart.Name = "pbxcoverart";
            pbxcoverart.Size = new Size(112, 85);
            pbxcoverart.TabIndex = 5;
            pbxcoverart.TabStop = false;
            pbxcoverart.Click += pbxcoverart_Click;
            // 
            // btnViewPlaylist
            // 
            btnViewPlaylist.Font = new Font("Segoe UI Semibold", 10F);
            btnViewPlaylist.Location = new Point(151, 511);
            btnViewPlaylist.Margin = new Padding(2, 3, 2, 3);
            btnViewPlaylist.Name = "btnViewPlaylist";
            btnViewPlaylist.Size = new Size(134, 79);
            btnViewPlaylist.TabIndex = 4;
            btnViewPlaylist.Text = "View Playlist";
            btnViewPlaylist.UseVisualStyleBackColor = true;
            btnViewPlaylist.Click += btnViewPlaylist_Click;
            // 
            // btnBrowse
            // 
            btnBrowse.Font = new Font("Segoe UI Semibold", 10F);
            btnBrowse.Location = new Point(249, 429);
            btnBrowse.Margin = new Padding(2, 3, 2, 3);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(169, 32);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "Browse Playlist";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnAddPlaylist
            // 
            btnAddPlaylist.Font = new Font("Segoe UI Semibold", 10F);
            btnAddPlaylist.Location = new Point(12, 429);
            btnAddPlaylist.Margin = new Padding(2, 3, 2, 3);
            btnAddPlaylist.Name = "btnAddPlaylist";
            btnAddPlaylist.Size = new Size(169, 32);
            btnAddPlaylist.TabIndex = 2;
            btnAddPlaylist.Text = "Add Playlist";
            btnAddPlaylist.UseVisualStyleBackColor = true;
            btnAddPlaylist.Click += btnAddPlaylist_Click;
            // 
            // lstPlaylistsongs
            // 
            lstPlaylistsongs.Font = new Font("Segoe UI Semibold", 9F);
            lstPlaylistsongs.FormattingEnabled = true;
            lstPlaylistsongs.Location = new Point(303, 176);
            lstPlaylistsongs.Margin = new Padding(2, 3, 2, 3);
            lstPlaylistsongs.Name = "lstPlaylistsongs";
            lstPlaylistsongs.Size = new Size(246, 164);
            lstPlaylistsongs.TabIndex = 1;
            lstPlaylistsongs.SelectedIndexChanged += lstPlaylist_SelectedIndexChanged;
            // 
            // lstPlaylist
            // 
            lstPlaylist.Font = new Font("Segoe UI Semibold", 9F);
            lstPlaylist.FormattingEnabled = true;
            lstPlaylist.Location = new Point(11, 176);
            lstPlaylist.Margin = new Padding(2, 3, 2, 3);
            lstPlaylist.Name = "lstPlaylist";
            lstPlaylist.Size = new Size(246, 164);
            lstPlaylist.TabIndex = 0;
            lstPlaylist.SelectedIndexChanged += lstPlaylist_SelectedIndexChanged;
            lstPlaylist.DoubleClick += lstPlaylist_DoubleClick;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(967, 829);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(2, 3, 2, 3);
            Name = "HomeForm";
            Load += HomeForm_Load;
            ((System.ComponentModel.ISupportInitialize)pbxicon).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxcoverart).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbxicon;
        private Label lblwelcome;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private ListBox lstPlaylistsongs;
        private ListBox lstPlaylist;
        private Button btnViewPlaylist;
        private Button btnBrowse;
        private Button btnAddPlaylist;
        private PictureBox pbxcoverart;
        private TextBox txtplaylistname;
        private Label lblcoverartpicture;
        private Button btnUploadSong;
        private Label lblTotalTracks;
        private Label lblTotalPlaylists;
        private Label label1;
        private Label lblTotalTime;
        private Button btnFavouritePlaylists;
        private Label lblArtsitInput;
        private TextBox txtGenre;
        private Label lblGenreInput;
        private Label lblAlbumInput;
        private TextBox txtArtist;
        private TextBox txtAlbum;
    }
}