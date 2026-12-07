using ScottPlot;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace Group1__INF164
{
    public partial class PlaylistForm : Form
    {
        private string[,] mSongGrid;
        private string mPlaylistsFile;
        private string mPlaylistName;
        private string mUsername;
        private string mCoverArtPath;
        private DateTime mCreationDate;
        private int mSongCount;
        private string mIconPath;

        private List<Songs> mCurrentSongs = new List<Songs>();
        //format "{playlistName}|{loggedInUsername}|{dateCreated}|{selectedCoverArtPath}"
        private const string mPlaylistInformation = "playlists.txt";
        public PlaylistForm(string username, string playlistName, string iconPath)
        {
            InitializeComponent();
            //the user playlist's name is username_playlists.txt
            mUsername = username;
            mIconPath = iconPath;
            mPlaylistsFile = username + "_playlists.txt";
            mPlaylistName = playlistName;
            mSongCount = 0;
            LoadPlaylistInformation(); 
            createPlaylist();
            LoadPlaylistSongs(playlistName);
            DisplayPlaylistInformation();

        }

        private void PlaylistForm_Load(object sender, EventArgs e)
        {

        }

        // creates a playlistfile which stores the songs of each playlist if it hasn't been created already.
        private void createPlaylist()
        {
            if (!File.Exists(mPlaylistsFile))
            {
                using (StreamWriter writer = new StreamWriter(mPlaylistsFile, true)) { }
            }
        }

        // loads information from the playlist information file
        private void LoadPlaylistInformation()
        {
            if (!File.Exists(mPlaylistInformation)) return;

            using (StreamReader reader = new StreamReader(mPlaylistInformation))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if ( parts.Length < 3) continue;
                    // alternatively, parts.Length !=3 && parts.Length !=4
                    if (!parts[1].Equals(mUsername, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!parts[0].Equals(mPlaylistName, StringComparison.OrdinalIgnoreCase)) continue;

                    mCreationDate = DateTime.Parse(parts[2]);
                    mCoverArtPath = parts.Length >= 4 ? parts[3] : "";
                    // ? is a tenary operator for if-else. If parts.Length is 4 we take the we take part3 and add to cover art
                    // else part 3 is empty.
                    return;
                }
            }
        }
        private void DisplayPlaylistInformation()
        {
            lblPlaylistName.Text = mPlaylistName;
            lblSongCount.Text = "Song count: " + mSongCount;
            lblCreationDate.Text = "Created on: " + mCreationDate.ToString("d");

            try
            {
                if (string.IsNullOrEmpty(mCoverArtPath)) return;
                pbxCoverArt.ImageLocation = mCoverArtPath;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading coverart\n" + ex.Message);
            }
        }

        //2d - for quick view of all songs without scrolling through the dgv (in case the user wants to view the songs without losing position in dgv)
        private void btnAllSongs_Click(object sender, EventArgs e)
        {
            if (mSongGrid == null || mSongGrid.GetLength(0) == 0)
            {
                MessageBox.Show("No songs loaded.");
                return;
            }

            string output = "";
            for (int row = 0; row < mSongGrid.GetLength(0); row++)
            {
                output += mSongGrid[row, 0] + " - " + mSongGrid[row, 1] + "\n";
            }

            MessageBox.Show(output, "Song Grid ");

        }
        private void LoadPlaylistSongs(string playlistName)
        {
            try
            {

                //Creating the filename to store text file
                string playlistFile = playlistName + ".txt";


                if (File.Exists(playlistFile))
                {

                    StreamReader reader = new StreamReader(playlistFile);
                    string inputline = reader.ReadLine();

                    //Reading each line until its finished
                    while (inputline != null)
                    {
                        string[] parts = inputline.Split('|');

                        //Name,Artsit,Album,Genre,Filepath 5 attributes 
                        if (parts.Length == 5)
                        {
                           
                            Songs song = new Songs(parts[0], parts[1], parts[2], parts[3], parts[4]);
                            mCurrentSongs.Add(song);
                        }
                        inputline = reader.ReadLine();
                    }
                    reader.Close();
                    mSongCount = mCurrentSongs.Count;
                    mSongGrid = new string[mCurrentSongs.Count, 2];
                    for (int i = 0; i < mCurrentSongs.Count; i++)
                    {
                        mSongGrid[i, 0] = mCurrentSongs[i].mName;
                        mSongGrid[i, 1] = mCurrentSongs[i].mArtist;
                    }

                    //Clears the dgv and adds all the properties of the songs to the coloumns
                    dgvPlaylist.DataSource = null;
                    dgvPlaylist.DataSource = mCurrentSongs;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading playlist songs:" + ex.Message);
            }
        }
        private void SavePlaylistSongs()
        {
            string playlistFile = $"{mPlaylistName}.txt";
            using (StreamWriter writer = new StreamWriter(playlistFile, false))
            {
                foreach (var song in mCurrentSongs)
                {
                    string durationStr = song.mDuration.ToString();
                    writer.WriteLine($"{song.mName}|{song.mArtist}|{song.mAlbum}|{song.mGenre}|{song.mFilePath}");
                }
            }
        }


        private void btnPlaySong_Click(object sender, EventArgs e)
        {
            if (dgvPlaylist.CurrentRow != null && !dgvPlaylist.CurrentRow.IsNewRow)
            {
                // Get selected song from list
                Songs? selectedSong = dgvPlaylist.CurrentRow.DataBoundItem as Songs;

                if (selectedSong != null && !string.IsNullOrWhiteSpace(selectedSong.mFilePath))
                {
                    wmpPlaySong.URL = selectedSong.mFilePath;
                    wmpPlaySong.Ctlcontrols.play();

                    // Increment play count & save
                    selectedSong.mPlayCount++;
                    SavePlaylistSongs();
                    dgvPlaylist.Refresh();

                    // Update statistical charts immediately
         

                }
                else
                {
                    MessageBox.Show("The selected row does not contain a valid file path.");
                }
            }
            else
            {
                MessageBox.Show("Please select a song from the list first.");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
        //Refentse
        private void SortSongs(string sortBy)
        {
            try
            {
                // Get the current data source
                List<Songs> songs = dgvPlaylist.DataSource as List<Songs>;

                if (songs == null || songs.Count == 0)
                {
                    MessageBox.Show("No songs available to sort.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                List<Songs> sortedSongs = new List<Songs>();

                switch (sortBy.ToLower())
                {
                    case "title":
                        sortedSongs = songs.OrderBy(s => s.mName).ToList();
                        break;
                    case "artist":
                        sortedSongs = songs.OrderBy(s => s.mArtist).ToList();
                        break;
                    case "album":
                        sortedSongs = songs.OrderBy(s => s.mAlbum).ToList();
                        break;
                    case "genre":
                        sortedSongs = songs.OrderBy(s => s.mGenre).ToList();
                        break;
                    default:
                        sortedSongs = songs;
                        break;
                }

                dgvPlaylist.DataSource = sortedSongs;
                dgvPlaylist.Refresh();

                MessageBox.Show($"Songs sorted by {sortBy}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sorting songs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Ejembi
        private void btnDeleteSong_Click(object sender, EventArgs e)
        {
            if (dgvPlaylist.CurrentRow != null && !dgvPlaylist.CurrentRow.IsNewRow)
            {
                Songs selectedSong = dgvPlaylist.CurrentRow.DataBoundItem as Songs;

                if (selectedSong == null)
                {
                    MessageBox.Show("Please select a valid song to delete.");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Remove \"{selectedSong.mName}\" from this playlist?",
                    "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                try
                {
                    mCurrentSongs.Remove(selectedSong);
                    mSongCount = mCurrentSongs.Count;

                    SavePlaylistSongs();

                    dgvPlaylist.DataSource = null;
                    dgvPlaylist.DataSource = mCurrentSongs;

                    lblSongCount.Text = "Song count: " + mSongCount;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting song: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a song from the list first.");
            }
        }
        //Refentse
        private void btnSortPlaylist_Click(object sender, EventArgs e)
        {
            Form sortDialog = new Form();
            sortDialog.Text = "Sort Playlist By";
            sortDialog.Size = new Size(280, 240);
            sortDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            sortDialog.StartPosition = FormStartPosition.CenterParent;
            sortDialog.MaximizeBox = false;
            sortDialog.MinimizeBox = false;

            // Create radio buttons
            RadioButton radTitle = new RadioButton()
            {
                Text = "Title",
                Location = new Point(20, 20),
                AutoSize = true,
                Checked = true
            };

            RadioButton radArtist = new RadioButton()
            {
                Text = "Artist",
                Location = new Point(20, 50),
                AutoSize = true
            };

            RadioButton radAlbum = new RadioButton()
            {
                Text = "Album",
                Location = new Point(20, 80),
                AutoSize = true
            };

            RadioButton radGenre = new RadioButton()
            {
                Text = "Genre",
                Location = new Point(20, 110),
                AutoSize = true
            };

            // Create buttons
            Button btnOk = new Button()
            {
                Text = "Sort",
                Location = new Point(50, 150),
                Size = new Size(70, 30),
                DialogResult = DialogResult.OK,
                BackColor = System.Drawing.Color.Blue
            };

            Button btnCancel = new Button()
            {
                Text = "Cancel",
                Location = new Point(140, 150),
                Size = new Size(70, 30),
                DialogResult = DialogResult.Cancel
            };

            // Add controls to dialog
            sortDialog.Controls.AddRange(new Control[] { radTitle, radArtist, radAlbum, radGenre, btnOk, btnCancel });

            if (sortDialog.ShowDialog() == DialogResult.OK)
            {
                if (radTitle.Checked)
                    SortSongs("Title");
                else if (radArtist.Checked)
                    SortSongs("Artist");
                else if (radAlbum.Checked)
                    SortSongs("Album");
                else if (radGenre.Checked)
                    SortSongs("Genre");
            }
        }
        //Bennett
        private void btnHome_Click(object sender, EventArgs e)
        {
            HomeForm homeForm = new HomeForm(mUsername, mIconPath);
            homeForm.Show();
            this.Close();
        }
       
    }
}
