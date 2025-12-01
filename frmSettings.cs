using Microsoft.Data.SqlClient;
using MusicPlaylistDatabase.Models.DataLayer;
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
    public partial class frmSettings : Form
    {
        public frmSettings()
        {
            InitializeComponent();
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            //Grabs the current configuration string. and loads it int a text box
            ConnectionStringSettings conString = ConfigurationManager.ConnectionStrings["MusicPlayListDB"];
            string connString = conString.ConnectionString;
            txtDataBasePath.Text = connString;

            //Adds the about me section
            string correctedFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"AboutMe");
            string fileDestination = Path.Combine(correctedFolderPath, "AboutMe.txt");

            string aboutMe = ReadFileToString(fileDestination);


            lblAboutThisProgram.Text = aboutMe;
        }

        private void btnChangeFilePath_Click(object sender, EventArgs e)
        {
            //Opens the file dialog so a user can select the correct file path.
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "MSSQL DataBase Files (*.mdf)|*.mdf";
            openFileDialog.Title = "Select an MSSQL Database File";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string changedFilePath = openFileDialog.FileName;
                UpdateConnectionString("MusicPlayListDB", changedFilePath);
                MessageBox.Show("The database filepath has been successfully updated.", "App.Config file updated");
                txtDataBasePath.Text = changedFilePath;
            }
        }

        /// <summary>
        /// This allows the user to update the connection string the App.Config file. THIS IS NOT RECOMMENDED, DO NOT COPY MY BAD IDEAS.
        /// </summary>
        /// <param name="name">The name of the database that is getting changed</param>
        /// <param name="newFilePath">The new file path that is getting used.</param>
        public static void UpdateConnectionString(string name, string newFilePath)
        {
            //Grabs the current configuration file
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            //Grabs the connection string
            ConnectionStringSettings settings = currentConfig.ConnectionStrings.ConnectionStrings[name];

            if (settings != null)
            {
                //creates the new filepath string
                var builder = new SqlConnectionStringBuilder(settings.ConnectionString);
                builder.AttachDBFilename = newFilePath;
                settings.ConnectionString = builder.ConnectionString;

                //Saves and applies the changes.
                currentConfig.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("connectionStrings");
            }

        }

        /// <summary>
        /// Reads the file that contains all of this information.
        /// </summary>
        /// <param name="fileContents">Plug in file path here.</param>
        /// <returns>a string that contains all of the information.</returns>
        public static string ReadFileToString(string fileContents)
        {
            StringBuilder theWholeThing = null;
            theWholeThing = new StringBuilder();

            try
            {


                using (StreamReader reader = new StreamReader(fileContents))
                {
                    string[] lines = File.ReadAllLines(fileContents);
                    foreach (string line in lines)
                    {
                        theWholeThing.Append(line + "\n");
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Debug.WriteLine("I am a bad coder that forgot to fix this");
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"I am a bad coder that forgot to fix this: {ex}");
            }

            return theWholeThing.ToString();
        }
        
    }
}
