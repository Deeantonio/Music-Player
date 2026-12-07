namespace Group1__INF164
{
    partial class PlaylistForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PlaylistForm));
            dgvPlaylist = new DataGridView();
            dgvName = new DataGridViewTextBoxColumn();
            dgvArtist = new DataGridViewTextBoxColumn();
            dgvAlbum = new DataGridViewTextBoxColumn();
            dgvGenre = new DataGridViewTextBoxColumn();
            dgvFilePath = new DataGridViewTextBoxColumn();
            btnPlaySong = new Button();
            btnDeleteSong = new Button();
            btnSortPlaylist = new Button();
            btnExit = new Button();
            wmpPlaySong = new AxWMPLib.AxWindowsMediaPlayer();
            lblSongCount = new Label();
            pbxCoverArt = new PictureBox();
            lblCreationDate = new Label();
            lblPlaylistName = new Label();
            bindingSource1 = new BindingSource(components);
            btnHome = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPlaylist).BeginInit();
            ((System.ComponentModel.ISupportInitialize)wmpPlaySong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxCoverArt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // dgvPlaylist
            // 
            dgvPlaylist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlaylist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlaylist.Columns.AddRange(new DataGridViewColumn[] { dgvName, dgvArtist, dgvAlbum, dgvGenre, dgvFilePath });
            dgvPlaylist.Location = new Point(27, 209);
            dgvPlaylist.Name = "dgvPlaylist";
            dgvPlaylist.RowHeadersWidth = 51;
            dgvPlaylist.Size = new Size(608, 188);
            dgvPlaylist.TabIndex = 0;
            // 
            // dgvName
            // 
            dgvName.DataPropertyName = "mName";
            dgvName.HeaderText = "Name";
            dgvName.MinimumWidth = 6;
            dgvName.Name = "dgvName";
            // 
            // dgvArtist
            // 
            dgvArtist.DataPropertyName = "mArtist";
            dgvArtist.HeaderText = "Artist";
            dgvArtist.MinimumWidth = 6;
            dgvArtist.Name = "dgvArtist";
            // 
            // dgvAlbum
            // 
            dgvAlbum.DataPropertyName = "mAlbum";
            dgvAlbum.HeaderText = "Album";
            dgvAlbum.MinimumWidth = 6;
            dgvAlbum.Name = "dgvAlbum";
            // 
            // dgvGenre
            // 
            dgvGenre.DataPropertyName = "mGenre";
            dgvGenre.HeaderText = "Genre";
            dgvGenre.MinimumWidth = 6;
            dgvGenre.Name = "dgvGenre";
            // 
            // dgvFilePath
            // 
            dgvFilePath.DataPropertyName = "mFilePath";
            dgvFilePath.HeaderText = "FilePath";
            dgvFilePath.MinimumWidth = 6;
            dgvFilePath.Name = "dgvFilePath";
            dgvFilePath.Visible = false;
            // 
            // btnPlaySong
            // 
            btnPlaySong.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPlaySong.Location = new Point(77, 469);
            btnPlaySong.Name = "btnPlaySong";
            btnPlaySong.Size = new Size(120, 37);
            btnPlaySong.TabIndex = 1;
            btnPlaySong.Text = "Play Song";
            btnPlaySong.UseVisualStyleBackColor = true;
            btnPlaySong.Click += btnPlaySong_Click;
            // 
            // btnDeleteSong
            // 
            btnDeleteSong.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteSong.Location = new Point(238, 469);
            btnDeleteSong.Name = "btnDeleteSong";
            btnDeleteSong.Size = new Size(120, 37);
            btnDeleteSong.TabIndex = 2;
            btnDeleteSong.Text = "Delete Song";
            btnDeleteSong.UseVisualStyleBackColor = true;
            btnDeleteSong.Click += btnDeleteSong_Click;
            // 
            // btnSortPlaylist
            // 
            btnSortPlaylist.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSortPlaylist.Location = new Point(395, 469);
            btnSortPlaylist.Name = "btnSortPlaylist";
            btnSortPlaylist.Size = new Size(120, 37);
            btnSortPlaylist.TabIndex = 3;
            btnSortPlaylist.Text = "Sort Playlist";
            btnSortPlaylist.UseVisualStyleBackColor = true;
            btnSortPlaylist.Click += btnSortPlaylist_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(541, 469);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 35);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // wmpPlaySong
            // 
            wmpPlaySong.Enabled = true;
            wmpPlaySong.Location = new Point(42, 405);
            wmpPlaySong.Name = "wmpPlaySong";
            wmpPlaySong.OcxState = (AxHost.State)resources.GetObject("wmpPlaySong.OcxState");
            wmpPlaySong.Size = new Size(439, 46);
            wmpPlaySong.TabIndex = 7;
            // 
            // lblSongCount
            // 
            lblSongCount.AutoSize = true;
            lblSongCount.BackColor = Color.Transparent;
            lblSongCount.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSongCount.ForeColor = SystemColors.Control;
            lblSongCount.Location = new Point(179, 123);
            lblSongCount.Name = "lblSongCount";
            lblSongCount.Size = new Size(172, 28);
            lblSongCount.TabIndex = 11;
            lblSongCount.Text = "Number of songs";
            // 
            // pbxCoverArt
            // 
            pbxCoverArt.Location = new Point(27, 37);
            pbxCoverArt.Name = "pbxCoverArt";
            pbxCoverArt.Size = new Size(145, 155);
            pbxCoverArt.SizeMode = PictureBoxSizeMode.StretchImage;
            pbxCoverArt.TabIndex = 10;
            pbxCoverArt.TabStop = false;
            // 
            // lblCreationDate
            // 
            lblCreationDate.AutoSize = true;
            lblCreationDate.BackColor = Color.Transparent;
            lblCreationDate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreationDate.ForeColor = SystemColors.Control;
            lblCreationDate.Location = new Point(179, 95);
            lblCreationDate.Name = "lblCreationDate";
            lblCreationDate.Size = new Size(130, 28);
            lblCreationDate.TabIndex = 9;
            lblCreationDate.Text = "CreationDate";
            // 
            // lblPlaylistName
            // 
            lblPlaylistName.AutoSize = true;
            lblPlaylistName.BackColor = Color.Transparent;
            lblPlaylistName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlaylistName.ForeColor = SystemColors.Control;
            lblPlaylistName.Location = new Point(179, 37);
            lblPlaylistName.Name = "lblPlaylistName";
            lblPlaylistName.Size = new Size(209, 41);
            lblPlaylistName.TabIndex = 8;
            lblPlaylistName.Text = "PlayListName";
            // 
            // btnHome
            // 
            btnHome.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.Location = new Point(481, 594);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(94, 35);
            btnHome.TabIndex = 15;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(164, 594);
            button1.Name = "button1";
            button1.Size = new Size(94, 35);
            button1.TabIndex = 16;
            button1.Text = "Show all songs";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnAllSongs_Click;
            // 
            // PlaylistForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(652, 672);
            Controls.Add(button1);
            Controls.Add(btnHome);
            Controls.Add(lblSongCount);
            Controls.Add(pbxCoverArt);
            Controls.Add(lblCreationDate);
            Controls.Add(lblPlaylistName);
            Controls.Add(wmpPlaySong);
            Controls.Add(btnExit);
            Controls.Add(btnSortPlaylist);
            Controls.Add(btnDeleteSong);
            Controls.Add(btnPlaySong);
            Controls.Add(dgvPlaylist);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "PlaylistForm";
            Load += PlaylistForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPlaylist).EndInit();
            ((System.ComponentModel.ISupportInitialize)wmpPlaySong).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxCoverArt).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPlaylist;
        private Button btnPlaySong;
        private Button btnDeleteSong;
        private Button btnSortPlaylist;
        private Button btnExit;
        private AxWMPLib.AxWindowsMediaPlayer wmpPlaySong;
        private Label lblSongCount;
        private PictureBox pbxCoverArt;
        private Label lblCreationDate;
        private Label lblPlaylistName;
        private BindingSource bindingSource1;
        private DataGridViewTextBoxColumn dgvName;
        private DataGridViewTextBoxColumn dgvArtist;
        private DataGridViewTextBoxColumn dgvAlbum;
        private DataGridViewTextBoxColumn dgvGenre;
        private DataGridViewTextBoxColumn dgvFilePath;
        private Button btnHome;
        private Button button1;
    }
}