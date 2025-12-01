using MusicPlaylistDatabase.Models.DataLayer;
using MusicPlaylistDatabase.Models.DataLayer.DataAccessLayer;

namespace MusicPlaylistDatabase
{
    public partial class frmModifyPlayList : Form
    {
        MusicPlayListContext context = new MusicPlayListContext();
        MusicPlayListDataAccess dataAccess = new MusicPlayListDataAccess();
        PlayList playList = new PlayList();

        public frmModifyPlayList(int playListID)
        {
            InitializeComponent();

            var selectedPlayList = context.PlayLists.SingleOrDefault(p => p.PlayListID == playListID);
            playList = selectedPlayList;

            txtUpdateName.Text = playList.PlaylistName;
            txtUpdatePicture.Text = string.Empty;

            //This fancy code here extracts the image from the database.
            if (selectedPlayList?.PlayListImage != null)
            {
                using (var memStream = new MemoryStream(selectedPlayList.PlayListImage))
                {
                    Image img = Image.FromStream(memStream);
                    Bitmap resizeImage = new Bitmap(img, new Size(100, 100));
                    picUpdatePicture.Image = resizeImage; //Where the image is actually inserted
                }
            }
        }

        private void btnChangeImage_Click(object sender, EventArgs e)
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
                txtUpdatePicture.Text = filePath;
                Image img = Image.FromFile(filePath);
                Bitmap resizeImage = new Bitmap(img, new Size(100, 100));
                picUpdatePicture.Image = resizeImage;
            }
        }

        //Updates the selected playlist.
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                //Almost forgot to add this part here.
                //This updates the table in the database
                dataAccess.RenameTable(playList, txtUpdateName.Text);
                //This updates the folder name.
                Directory.Move($"AudioFolders\\{playList.PlaylistName}", $"AudioFolders\\{txtUpdateName.Text}");


                playList.PlaylistName = txtUpdateName.Text;
                playList.PlayListImage = ImageToByteArray(Image.FromFile(txtUpdatePicture.Text));
                //That was easy.
                var rowsUpdated = context.Update(playList);
                int rowsAffected = context.SaveChanges();

                
                

                MessageBox.Show($"Playlist, {txtUpdateName.Text}, has been successfully Updated.");
                this.Close();
            }
        }

        //Used to close thew form without saving any changes.
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// The validator for this form.
        /// </summary>
        /// <returns>A successful bool if the user inputted the correct data.</returns>
        private bool IsValidData()
        {
            bool success = true;
            string errorMessage = "";

            errorMessage += Validator.IsNotEmpty(txtUpdateName.Text, "PlayList Name");
            errorMessage += Validator.IsNotEmpty(txtUpdatePicture.Text, "File Path");
            errorMessage += Validator.IsValidPath(txtUpdatePicture.Text, "File Path");
            errorMessage += Validator.IsValidImageExtension(txtUpdatePicture.Text, "File Path");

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
