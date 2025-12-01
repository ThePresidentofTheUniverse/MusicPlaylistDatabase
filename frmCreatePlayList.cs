using Microsoft.Data.SqlClient;
using MusicPlaylistDatabase.Models.DataLayer;
using MusicPlaylistDatabase.Models.DataLayer.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MusicPlaylistDatabase
{
    public partial class frmCreatePlayList : Form
    {
        //Instance of the dataAccess
        MusicPlayListDataAccess dataAccess = new MusicPlayListDataAccess();

        public frmCreatePlayList()
        {
            InitializeComponent();
        }
        //Instance of the context
        MusicPlayListContext context = new MusicPlayListContext();
        //PlayList object that inserts new playlist into table.
        PlayList playList = new PlayList();


        private void btnFileDialougeOpener_Click(object sender, EventArgs e)
        {
            //opens the file dialog box
            OpenFileDialog openFileDialog = new OpenFileDialog();

            //Set filter options and title
            openFileDialog.Filter = "PNG Files (.png)|*.png|JPG Files (*.jpg)|*.jpg";
            openFileDialog.Title = "Please select a Image";

            //Actually show the dialog box and check to see if the user selected a file.
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                //Grabs the selected file path and shows it in the form.
                string filePath = openFileDialog.FileName;
                txtShowFilePath.Text = filePath;
                Image img = Image.FromFile(filePath);
                Bitmap resizeImage = new Bitmap(img, new Size(100, 100));
                picShowSelectedImage.Image = resizeImage;
            }

        }

        private void btnCreatePlayList_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                playList.PlaylistName = txtPlayListName.Text.ToString().Trim();
                //I am going to store and extract images from this database just because I can.
                playList.PlayListImage = ImageToByteArray(Image.FromFile(txtShowFilePath.Text));
                //These properties will change dynamically, hence they start at 0 when creating a new playlist.
                playList.PlayListDuration = TimeSpan.FromSeconds(0);
                playList.PlayListTotalTracks = 0;
                

                //I still can't believe it only takes two lines of code to do this.
                var addNewPlayList = context.PlayLists.Add(playList);
                int rowsAffected = context.SaveChanges();

                dataAccess.CreateNewPlayListTable(txtPlayListName.Text.ToString().Trim());

                //Creating a filePath for the new folder to store audio
                string correctedFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AudioFolders", playList.PlaylistName);
                Directory.CreateDirectory(correctedFolderPath);

                MessageBox.Show($"Playlist, {txtPlayListName.Text}, has been successfully created.");
                this.Close();
            }
        }

        /// <summary>
        /// Determines whether or not the data is valid.
        /// </summary>
        /// <returns>Returns a bool indicating whether or not the data is valid.</returns>
        private bool IsValidData()
        {
            bool success = true;
            string errorMessage = "";

            errorMessage += Validator.IsNotEmpty(txtPlayListName.Text, "PlayList Name");
            errorMessage += Validator.IsNotEmpty(txtShowFilePath.Text, "File Path");
            errorMessage += Validator.IsValidPath(txtShowFilePath.Text, "File Path");
            errorMessage += Validator.IsValidImageExtension(txtShowFilePath.Text, "File Path");

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }

        /// <summary>
        /// Converts the image to a byte array
        /// </summary>
        /// <param name="image">The image the user has selected goes here.</param>
        /// <returns>The byte array of the image.</returns>
        public byte[] ImageToByteArray(Image image)
        {
            using (var memoryStream = new MemoryStream())
            {
                image.Save(memoryStream, image.RawFormat); //Save the image so it can be converted
                return memoryStream.ToArray(); //Converts the image to byte array.
            }
        }
    }
}
