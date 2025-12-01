using Microsoft.Data.SqlClient;
using MusicPlaylistDatabase.Models.DataLayer;
using System.Configuration;
using System.Diagnostics;
using System.Data;
using System.Linq;
using System;
using MusicPlaylistDatabase.Models.DataLayer.DataAccessLayer;
using MusicPlaylistDatabase.Models.DataLayer;

namespace MusicPlaylistDatabase
{
    public partial class frmMusicPlayList : Form
    {
        public frmMusicPlayList()
        {
            InitializeComponent();
        }

        //Instance of the context
        MusicPlayListContext context = new MusicPlayListContext();
        //PlayList object that stores the information
        PlayList playList = new PlayList();
        //The total amount of playlists
        int totalPlayLists = 0;
        // The current playList selected.
        int playListSelected = 1;
        MusicPlayListDataAccess dataAccess = new MusicPlayListDataAccess();


        private void frmMusicPlayList_Load(object sender, EventArgs e)
        {
            //Initializes form.
            var (nameOfPlayList, firsPicture, totePlayLists) = dataAccess.InitializeMainForm(context, playListSelected, playList, totalPlayLists);

            txtPlayListName.Text = nameOfPlayList;
            picPlayListImage.Image = firsPicture;
            totalPlayLists = totePlayLists;
        }

        //Opens a new form where the user can quickly create a new playlist.
        private void btnCreateNewPlayList_Click(object sender, EventArgs e)
        {
            Form newPlayListForm = new frmCreatePlayList();
            newPlayListForm.ShowDialog();
            //Recounts the table so new entrys will show.
            totalPlayLists = context.PlayLists.Count();

        }

        //Opens a new form where the user can actually use the playlist; having the options to modify it.
        private void btnOpenPlayList_Click(object sender, EventArgs e)
        {
            DialogResult result = DialogResult.None;

            if (txtPlayListName.Text != "No PlayList Found!")
            {
                if (context.PlayLists.Any())
                {
                    //Drags PlayList ID into the next form.
                    Form inspectPlayListForm = new frmInspectPlayList(playListSelected);
                    result = inspectPlayListForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("There is no playList to open; please create a new playlist.");
                    Form newPlayListForm = new frmCreatePlayList();
                    newPlayListForm.ShowDialog();
                }

            }

            //Re-initializes form to show correct update if playlist was deleted.
            if (result == DialogResult.Yes)
            {

                //This was done so the context can be refreshed to contain the new data.
                context.Dispose();                     // Dispose old context
                context = new MusicPlayListContext();  // Create a fresh one

                Debug.WriteLine("Re-initializing form.");

                //Switches to next playlist, because if it stayed on the same non-existent playlist, the program will crash.
                if (playListSelected == totalPlayLists)
                {
                    playListSelected--;
                }
                else
                {
                    playListSelected++;
                }
                    var (nameOfPlayList, firstPicture, totePlayLists) = dataAccess.InitializeMainForm(context, playListSelected, playList, totalPlayLists);

                    //Recounts the table so new entrys will show.
                    totalPlayLists = context.PlayLists.Count();
                    //This doesn't even reset which playlist the user is currently on!

                    txtPlayListName.Text = nameOfPlayList;
                    picPlayListImage.Image = firstPicture;
                    totalPlayLists = totePlayLists;
            }

        }

        //Cycles down the PlayList table
        private void btnNextPlayListRight_Click(object sender, EventArgs e)
        {
            //Done in this wierd order the prevent errors.
            if (totalPlayLists == 0)
            {
                //Does nothing because there is nothing for it to do.
            }
            else if (playListSelected != totalPlayLists)
            {
                playListSelected++;
                var (playListName, picture) = dataAccess.SelectNextPlayList(playListSelected, context, playList);
                txtPlayListName.Text = playListName;
                picPlayListImage.Image = picture;
            }
            else //When the end of the playList is reached, this will loop back through it.
            {
                playListSelected = 1;
                var (playListName, picture) = dataAccess.SelectNextPlayList(playListSelected, context, playList);
                txtPlayListName.Text = playListName;
                picPlayListImage.Image = picture;
            }

        }

        //Cycles up the PlayList table
        private void btnNextPlayListLeft_Click(object sender, EventArgs e)
        {
            if (playListSelected - 1 != 0)
            {
                playListSelected--;
                var (playListName, picture) = dataAccess.SelectNextPlayList(playListSelected, context, playList);
                txtPlayListName.Text = playListName;
                picPlayListImage.Image = picture;
            }
            else if (totalPlayLists == 0)
            {
                //Does nothing because there is nothing for it to do.
            }
            else //When the beginning of the playList is reached, it will loop to the end.
            {
                playListSelected = totalPlayLists;
                var (playListName, picture) = dataAccess.SelectNextPlayList(playListSelected, context, playList);
                txtPlayListName.Text = playListName;
                picPlayListImage.Image = picture;
            }
        }


        //Opens up the settings, so the user can change specific things.
        private void btnSettings_Click(object sender, EventArgs e)
        {
            Form settingsForm = new frmSettings();
            settingsForm.ShowDialog();

            //Allows the settings to be updated correctly
            string checkConn = ConfigurationManager.ConnectionStrings["MusicPlayListDB"].ConnectionString;
            var connCheck = new SqlConnectionStringBuilder(checkConn);
            String connString = connCheck.AttachDBFilename;
            if (File.Exists(connString))
            {
                if (context.PlayLists.Any())
                {
                    var (playListName, picture) = dataAccess.SelectNextPlayList(playListSelected, context, playList);
                    txtPlayListName.Text = playListName;
                    picPlayListImage.Image = picture;
                    picPlayListImage.Image = picture;
                }
                //Grabs total playLists in the database.
                totalPlayLists = context.PlayLists.Count();
            }
        }

        private void btnModifyPlayList_Click(object sender, EventArgs e)
        {
            Form ModifyPlayListForm = new frmModifyPlayList(playListSelected);
            ModifyPlayListForm.ShowDialog();

            //This was done so the context can be refreshed to contain the new data.
            context.Dispose();                     // Dispose old context
            context = new MusicPlayListContext();  // Create a fresh one

            Debug.WriteLine("Re-initializing form.");
            var (nameOfPlayList, firstPicture, totePlayLists) = dataAccess.InitializeMainForm(context, playListSelected, playList, totalPlayLists);

            //Recounts the table so new entrys will show.
            totalPlayLists = context.PlayLists.Count();
            //This doesn't even reset which playlist the user is currently on!

            txtPlayListName.Text = nameOfPlayList;
            picPlayListImage.Image = firstPicture;
            totalPlayLists = totePlayLists;
        }
    }
}
