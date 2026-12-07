using WMPLib;

namespace Group1__INF164
{
    public partial class HomeForm : Form
    {
        private string loggedInUsername;
        private string userIconPath;
        private string selectedCoverArtPath = "";
        private const string PlaylistsFile = "playlists.txt";
        private bool showFavouritesOnly = false;
        
        private Dictionary<string, string> browsedPlaylists = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public HomeForm(string username, string iconPath)
        {
            InitializeComponent();
            this.loggedInUsername = username;
            this.userIconPath = iconPath;
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            DisplayUserProfile();
            LoadUserPlaylists();
            DisplayStatistics();
        }

        private void DisplayUserProfile()
        {
            try
            {
                lblwelcome.Text = "Welcome to Project PlayBack, " + loggedInUsername + "!";

                if (!string.IsNullOrEmpty(userIconPath) && File.Exists(userIconPath))
                {
                    pbxicon.ImageLocation = userIconPath;
                    pbxicon.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pbxcoverart_Click(object sender, EventArgs e)
        {
            SelectCoverArt();
        }

        private void SelectCoverArt()
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                    openFileDialog.Title = "Select Cover Art";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        selectedCoverArtPath = openFileDialog.FileName;
                        pbxcoverart.ImageLocation = selectedCoverArtPath;
                        pbxcoverart.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting cover art: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddPlaylist_Click(object sender, EventArgs e)
        {
            CreatePlaylist();
        }

        private void CreatePlaylist()
        {
            try
            {
                string playlistName = txtplaylistname.Text.Trim(); // removes trailling spaces at the end and at the beginning

                // for it to be mandatory to have a playlistname
                if (string.IsNullOrEmpty(playlistName) || playlistName.Equals("Enter PlaylistName", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Please enter a valid playlist name before creating.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // making it mandatory to have a cover art picture
                if (string.IsNullOrEmpty(selectedCoverArtPath))
                {
                    MessageBox.Show("Please select cover art by clicking the image box before creating.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string dateCreated = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                using (StreamWriter writer = new StreamWriter(PlaylistsFile, true))
                {
                    writer.WriteLine($"{playlistName}|{loggedInUsername}|{dateCreated}|{selectedCoverArtPath}|false");
                }

                MessageBox.Show("Playlist created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // resetting fields and reloading the listbox
                txtplaylistname.Text = "";
                selectedCoverArtPath = "";
                pbxcoverart.Image = null;
                LoadUserPlaylists();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating playlist: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadUserPlaylists()
        {
            try
            {
                lstPlaylist.Items.Clear();
                lstPlaylist.Enabled = true;

                if (!File.Exists(PlaylistsFile))
                {
                    return;
                }

                using (StreamReader reader = new StreamReader(PlaylistsFile))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 4)
                        {
                            // so this is basically used 2 display playlist name created by a loggedin user
                            if (parts[1].Equals(loggedInUsername, StringComparison.OrdinalIgnoreCase))
                            {
                                bool isFav = parts.Length >= 5 && parts[4].Equals("true", StringComparison.OrdinalIgnoreCase);
                                string displayName = isFav ? "★ " + parts[0] : parts[0];
                                lstPlaylist.Items.Add(parts[0]);
                            }
                        }
                    }
                }
                // this is important for the statistical insights,added by Zila
                DisplayStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading playlists: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            BrowsePlaylistFile();
        }

        private void BrowsePlaylistFile()
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                    openFileDialog.Title = "Browse Playlist File";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string selectedFile = openFileDialog.FileName;
                        string playlistName = Path.GetFileNameWithoutExtension(selectedFile);

                        // Avoid adding duplicates to the listbox
                        if (!lstPlaylist.Items.Contains(playlistName))
                        {
                            lstPlaylist.Items.Add(playlistName);
                        }

                        // put filepath into dictionary
                        browsedPlaylists[playlistName] = selectedFile;

                        MessageBox.Show("Playlist file added to view: " + Path.GetFileName(selectedFile), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening playlist file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void DisplayPlaylistInfo()
        {
            try
            {
                if (lstPlaylist.SelectedItem == null || lstPlaylist.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a playlist from the left listbox first.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selectedPlaylist = lstPlaylist.SelectedItem.ToString() ?? "";
                lstPlaylistsongs.Items.Clear();
                pbxcoverart.Image = null;


                if (File.Exists(PlaylistsFile))
                {
                    using (StreamReader reader = new StreamReader(PlaylistsFile))
                    {
                        string? line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            string[] parts = line.Split('|');
                            if (parts.Length >= 4 && parts[0].Equals(selectedPlaylist, StringComparison.OrdinalIgnoreCase))
                            {
                                lstPlaylistsongs.Items.Add("PLAYLIST DETAILS" + "\n");
                                lstPlaylistsongs.Items.Add("Title: " + parts[0]);
                                lstPlaylistsongs.Items.Add("Created By: " + parts[1]);
                                lstPlaylistsongs.Items.Add("Date Created: " + parts[2]);
                                lstPlaylistsongs.Items.Add("Cover Art Path: " + parts[3]);

                                if (File.Exists(parts[3]))
                                {
                                    pbxcoverart.ImageLocation = parts[3];
                                    pbxcoverart.SizeMode = PictureBoxSizeMode.StretchImage;
                                }
                                return;
                            }
                        }
                    }
                }


                if (browsedPlaylists.ContainsKey(selectedPlaylist))
                {
                    string filePath = browsedPlaylists[selectedPlaylist];

                    if (File.Exists(filePath))
                    {
                        lstPlaylistsongs.Items.Add("EXTERNAL PLAYLIST CONTENT");

                        string[] lines = File.ReadAllLines(filePath);
                        foreach (string songLine in lines)
                        {
                            if (!string.IsNullOrWhiteSpace(songLine))
                            {
                                lstPlaylistsongs.Items.Add(songLine);
                            }
                        }
                        return;
                    }
                }

                lstPlaylistsongs.Items.Add("Title: " + selectedPlaylist);
                lstPlaylistsongs.Items.Add("Source: External File (File not found)");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying playlist details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lstPlaylist_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayPlaylistInfo();
        }

        private void btnViewPlaylist_Click(object sender, EventArgs e)
        {
            if (lstPlaylist.SelectedItem == null || lstPlaylist.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a playlist from the left listbox first.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string selectedPlaylist = lstPlaylist.SelectedItem.ToString() ?? "";
            PlaylistForm playlist = new PlaylistForm(loggedInUsername, selectedPlaylist, userIconPath);
            playlist.Show();
            this.Close();
            DisplayStatistics();
        }


        private void btnUploadSong_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Audio Files|*.mp3; *.mp4; *.wma";
                ofd.Title = "Choose a song";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;

                    //User can manually inout artist album and genre names
                    string name = Path.GetFileNameWithoutExtension(filePath);
                    string artist = txtArtist.Text;
                    string album = txtAlbum.Text;
                    string genre = txtGenre.Text;

                    //assigning the 3 song categories to unknown 
                    if (string.IsNullOrEmpty(artist)) artist = "Unkown Artist";
                    if (string.IsNullOrEmpty(album)) album = "Unkown Album";
                    if (string.IsNullOrEmpty(genre)) genre = "Unkown Genre";

                    //Creating a song object
                    Songs newSong = new Songs(name, artist, album, genre, filePath);

                    //Adding songs to multiple playlists in the listbox
                    foreach (var playlist in lstPlaylist.SelectedItems)
                    {
                        AddSongToPlaylists(newSong, playlist.ToString());
                    }

                    MessageBox.Show("Song uploaded successfully to selected playlists!");
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("File not found. Select a valid song in the correct format");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error uploading song: " + ex.Message);
            }
        }

        private void AddSongToPlaylists(Songs song, string playlistName)
        {
            try
            {
                //Creating the filename 
                string playlistFile = playlistName + ".txt";
                StreamWriter writer = new StreamWriter(playlistFile, true);

                writer.WriteLine(song.mName + "|" + song.mArtist + "|" + song.mAlbum + "|" + song.mGenre + "|" + song.mFilePath);
                writer.Close();

                MessageBox.Show("Song Successfully added to the playlist");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while filling in playlist" + ex.Message);
            }
        }

        //stastical insights 
        //counting num of playlists
        private int GetTotalPlaylists()
        {
            try
            {
                int count = 0;

                if (!File.Exists("playlists.txt"))
                {
                    return 0;
                }

                StreamReader reader = new StreamReader("playlists.txt");
                string? line = reader.ReadLine();

                while (line != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 4)
                    {
                        if (parts[1].Equals(loggedInUsername, StringComparison.OrdinalIgnoreCase))
                        {
                            count++;
                        }
                    }
                    line = reader.ReadLine();
                }

                reader.Close();
                return count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error counting playlists: " + ex.Message);
                return 0;
            }
        }

        // counts num of songs in all playlists of the logged in user
        private int GetTotalTracks()
        {
            try
            {
                int total = 0;

                if (!File.Exists("playlists.txt"))
                {
                    return 0;
                }

                // eish to get playlist names of the logged in user
                List<string> userPlaylists = new List<string>();
                StreamReader reader = new StreamReader("playlists.txt");
                string? line = reader.ReadLine();

                while (line != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 4)
                    {
                        if (parts[1].Equals(loggedInUsername, StringComparison.OrdinalIgnoreCase))
                        {
                            // parts[0] is the playlist name
                            userPlaylists.Add(parts[0]);
                        }
                    }
                    line = reader.ReadLine();
                }
                reader.Close();

                foreach (string playlistName in userPlaylists)
                {
                    string playlistFile = playlistName + ".txt";

                    if (File.Exists(playlistFile))
                    {
                        StreamReader songReader = new StreamReader(playlistFile);
                        string? songLine = songReader.ReadLine();

                        while (songLine != null)
                        {
                            if (!string.IsNullOrWhiteSpace(songLine))
                            {
                                total++;
                            }
                            songLine = songReader.ReadLine();
                        }
                        songReader.Close();
                    }
                }

                return total;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error counting tracks: " + ex.Message);
                return 0;
            }
        }

        public void DisplayStatistics()
        {
            try
            {
                int playlistCount = GetTotalPlaylists();
                int trackCount = GetTotalTracks();
                string timeListened = GetTotalTimeListened();

                lblTotalPlaylists.Text = "Total Playlists: " + playlistCount;
                lblTotalTracks.Text = "Total Tracks: " + trackCount;
                lblTotalTime.Text = "Total Time Listened: " + timeListened;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying statistics: " + ex.Message);
            }
        }

        private string GetTotalTimeListened()
        {
            try
            {
                double totalSecondsListened = 0;

                if (!File.Exists("playlists.txt"))
                {
                    return "00:00:00";
                }

                List<string> userPlaylists = new List<string>();
                using (StreamReader reader = new StreamReader("playlists.txt"))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 4 && parts[1].Equals(loggedInUsername, StringComparison.OrdinalIgnoreCase))
                        {
                            userPlaylists.Add(parts[0]);
                        }
                    }
                }
                //Denise
                // i am using the formalar: (PlayCount * Duration)
                foreach (string playlistName in userPlaylists)
                {
                    string playlistFile = playlistName + ".txt";

                    if (File.Exists(playlistFile))
                    {
                        using (StreamReader songReader = new StreamReader(playlistFile))
                        {
                            string? songLine;
                            while ((songLine = songReader.ReadLine()) != null)
                            {
                                if (!string.IsNullOrWhiteSpace(songLine))
                                {
                                    string[] songParts = songLine.Split('|');

                                    // we need to make sure that playlist count and duration exist first
                                    if (songParts.Length >= 7)
                                    {
                                        int playCount = 0;
                                        double duration = 0;

                                        int.TryParse(songParts[5], out playCount);
                                        double.TryParse(songParts[6], out duration);

                                        totalSecondsListened += (playCount * duration);
                                    }
                                }
                            }
                        }
                    }
                }

                //converting the time into hours, minutes, seconds
                TimeSpan timeSpan = TimeSpan.FromSeconds(totalSecondsListened);
                return string.Format("{0:D2}:{1:D2}:{2:D2}", (int)timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating time listened: " + ex.Message);
                return "00:00:00";
            }
        }



        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnFavouritePlaylists_Click(object sender, EventArgs e)
        {
            showFavouritesOnly = !showFavouritesOnly;
            if (showFavouritesOnly)
            {
                btnFavouritePlaylists.Text = "Show All Playlists";
                btnFavouritePlaylists.BackColor = Color.Gold;
                btnFavouritePlaylists.ForeColor = Color.Black;
                LoadFavouritePlaylists();
            }
            else
            {
                btnFavouritePlaylists.Text = "Show Favourites";
                btnFavouritePlaylists.BackColor = SystemColors.Control;
                btnFavouritePlaylists.ForeColor = SystemColors.ControlText;
                LoadUserPlaylists();
            }
        }
        private void LoadFavouritePlaylists()
        {
            try
            {
                lstPlaylist.Items.Clear();

                if (!File.Exists(PlaylistsFile))
                {
                    MessageBox.Show("No playlists found. Create a playlist first!", "Information");
                    return;
                }

                bool foundFavourites = false;

                using (StreamReader reader = new StreamReader(PlaylistsFile))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 5)
                        {
                            if (parts[1].Equals(loggedInUsername, StringComparison.OrdinalIgnoreCase))
                            {
                                string isFavourite = parts[4];

                                if (isFavourite.Equals("true", StringComparison.OrdinalIgnoreCase))
                                {
                                    lstPlaylist.Items.Add("★ " + parts[0]);
                                    foundFavourites = true;
                                }
                            }
                        }
                    }
                }

                if (!foundFavourites)
                {
                    lstPlaylist.Items.Add("No favourite playlists yet!");
                    lstPlaylist.Enabled = false;
                }
                else
                {
                    lstPlaylist.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading favourite playlists: " + ex.Message);
            }
        }
        private void ToggleFavouriteStatus(string playlistName)
        {
          
            try
            {
                playlistName = playlistName.Replace("★ ", "").Trim();

                if (!File.Exists(PlaylistsFile))
                {
                    MessageBox.Show("No playlists file found.");
                    return;
                }

                List<string> lines = File.ReadAllLines(PlaylistsFile).ToList();
                bool found = false;
                string newStatus = "";

                for (int i = 0; i < lines.Count; i++)
                {
                    string[] parts = lines[i].Split('|');
                    if (parts.Length >= 5 && parts[0].Equals(playlistName, StringComparison.OrdinalIgnoreCase)
                        &&  parts[1].Equals(loggedInUsername, StringComparison.OrdinalIgnoreCase))
                    {
                        if (parts.Length < 5)
                        {
                            Array.Resize(ref parts, 5);
                            parts[4] = "false";
                        }
                        string currentStatus = parts[4];
                        newStatus = currentStatus.Equals("true", StringComparison.OrdinalIgnoreCase) ? "false" : "true";
                        parts[4] = newStatus;
                        lines[i] = string.Join("|", parts);
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    File.WriteAllLines(PlaylistsFile, lines);

                    if (showFavouritesOnly)
                    {
                        LoadFavouritePlaylists();
                    }
                    else
                    {
                        LoadUserPlaylists();
                    }

                    string message = newStatus.Equals("true") ? "★ Added to favourites!" : "Removed from favourites.";
                    MessageBox.Show(message, "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error toggling favourite status: " + ex.Message);
            }
        }

        private void lstPlaylist_DoubleClick(object sender, EventArgs e)
        {
  
            if (lstPlaylist.SelectedItem == null)
            {
                MessageBox.Show("Please select a playlist first.", "Selection Error");
                return;
            }

            ToggleFavouriteStatus(lstPlaylist.SelectedItem.ToString());
        }
        
    }
}


