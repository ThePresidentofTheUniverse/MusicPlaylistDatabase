using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MusicPlaylistDatabase.Models.DataLayer.DataAccessLayer
{
    //This class will contain all of the methods for the MusicPlayList Program; keeping the code clean.
    public class MusicPlayListDataAccess
    {

        //--USED IN frmMusicPlayList--\\

        /// <summary>
        /// Updates which playlist the user is looking at accordingly.
        /// </summary>
        /// <param name="playListID">The ID of the playlist</param>
        /// <param name="context">The MusicPlayListContext gets inserted into here</param>
        /// <param name="playList">A PlayList object gets inserted into here</param>
        /// <returns>This returns the name of the playlist selected and the image that is associated with the playlist.</returns>
        internal (string playListName, Bitmap picture) SelectNextPlayList(int playListID, MusicPlayListContext context, PlayList playList) //Any easy way to select different data from the playlist table.
        {
            //LINQ statement that allows the cycling through the IDs to happen.
            var currentPlayList = context.PlayLists.SingleOrDefault(p => p.PlayListID == playListID);
            //Assigns to the playlist object
            playList = currentPlayList;
            Bitmap fixedImage = null;

            //Assigns the properties
            string playListName = playList.PlaylistName.ToString();
            //This fancy code here extracts the image from the database.
            if (currentPlayList?.PlayListImage != null)
            {
                using (var memStream = new MemoryStream(currentPlayList.PlayListImage))
                {


                    Image img = Image.FromStream(memStream);

                    Bitmap resizeImage = new Bitmap(img, new Size(200, 200));
                    fixedImage = resizeImage;
                }
            }

            return (playListName, fixedImage);
        }

        /// <summary>
        /// Allows the main form to be initialized, this was done so it would be easy to refresh the main form.
        /// </summary>
        /// <param name="context">The Context used to access the Database</param>
        /// <param name="playListSelected">This should be the first playlist selected; 1</param>
        /// <param name="playList">Grabs the information of the playlist.</param>
        /// <param name="totalPlayLists">how many playlists the program needs to iterate through.</param>
        /// <returns></returns>
        internal (string, Image, int) InitializeMainForm(MusicPlayListContext context, int playListSelected, PlayList playList, int totalPlayLists)
        {
            string checkConn = ConfigurationManager.ConnectionStrings["MusicPlayListDB"].ConnectionString;
            var connCheck = new SqlConnectionStringBuilder(checkConn);
            String connString = connCheck.AttachDBFilename;

            string nameOfPlayList = string.Empty;
            Image firstShownPicture = null;
            //As it turns out, if there is no data in the table; the program will throw a tantrum
            if (File.Exists(connString))
            {
                if (context.PlayLists.Any())
                {
                    var (playListName, picture) = SelectNextPlayList(playListSelected, context, playList);
                    nameOfPlayList = playListName;
                    firstShownPicture = picture;
                }
                //Grabs total playLists in the database.
                totalPlayLists = context.PlayLists.Count();
            }
            else
            {
                MessageBox.Show("The file path to the database is invalid. Change the file path settings.", "Please change the file path or I will throw a tantrum.");
            }

            return (nameOfPlayList,firstShownPicture, totalPlayLists);
        }

        //--Used in frmCreatePlayList--\\

        /// <summary>
        /// Creates a new table in the database to store the songs inside the playlist.
        /// </summary>
        /// <param name="playListName">This should be whatever name the user inputs in the text field.</param>
        internal void CreateNewPlayListTable(string playListName) //This is being done so migration tables do not cause issues and datbase overloading.
        {
            //Sapces cannot be present in a MSSQL Table.
            string modifiedName = playListName.Replace(' ', '_');

            //SQL Command used to create a new table:
            string createPlayListTableQuery = @$"CREATE TABLE {modifiedName}(MusicID INT PRIMARY KEY IDENTITY(1,1), Title NVARCHAR(100) NOT NULL, Composer NVARCHAR(50) DEFAULT NULL, Album NVARCHAR(50) DEFAULT NULL, songTime TIME(7) NOT NULL, genre NVARCHAR(25) DEFAULT NULL, explicitLyrics BIT DEFAULT NULL, songAudio NVARCHAR(100))";

            AccessDBWithConStrings(createPlayListTableQuery);

        }

        //--Used in frmInspectPlayList--\\

        /// <summary>
        /// Grabs the information from the playlist that has been selected by the user.
        /// </summary>
        /// <param name="playList">The playList object</param>
        /// <param name="playListData">This is the data that the DataGridView uses</param>
        /// <param name="context">Insert the MusicPlayListContext here</param>
        /// <param name="playID">The ID of the playlist goes here</param>
        /// <returns>Returns a bindingList intended to be used by the DataGridView, a string of the total tracks and a string of the total time in a playlist.</returns>
        internal (BindingList<Music>, string, string) UseSelectedPlayList(PlayList playList, BindingList<Music> playListData, MusicPlayListContext context, int playID) //int skip, int take
        {

                //Properly formats the name.
                string PlayListName = playList.PlaylistName.ToString().Replace(' ', '_');

                string connectionString = ConfigurationManager.ConnectionStrings["MusicPlayListDB"].ConnectionString;

            //SQL command to select all from selected table
            string showPlayList = $@"SELECT * FROM {PlayListName}"; // ORDER BY MusicID OFFSET {skip} ROWS FETCH NEXT 16 ROWS ONLY";

                try
                {
                    //Establish connection to the database
                    using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                    {
                        sqlConnection.Open();

                        //Execute the SQL Statement
                        using (SqlCommand command = new SqlCommand(showPlayList, sqlConnection))
                        {
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    //Create a new song.
                                    Music song = new Music()
                                    {
                                        MusicID = reader["MusicID"] != DBNull.Value ? Convert.ToInt32(reader["MusicID"]) : 0,
                                        Title = reader["Title"]?.ToString(),
                                        Composer = reader["Composer"]?.ToString(),
                                        Album = reader["Album"]?.ToString(),
                                        SongTime = TimeSpan.Parse(reader["songTime"]?.ToString()),
                                        Genre = reader["genre"]?.ToString(),
                                        ExplicitLyrics = Boolean.Parse(reader["explicitLyrics"].ToString()),
                                        SongAudio = reader["songAudio"]?.ToString()
                                    };

                                    playListData.Add(song);
                                }

                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"The following error occured: {ex}");
                }

                //Shows the total tracks added.
                playList.PlayListTotalTracks = context.PlayLists.Where(i => i.PlayListID == playID).Select(c => c.PlayListTotalTracks).FirstOrDefault();
                string totalTracks = playList.PlayListTotalTracks.ToString();

                //Shows the total duration of the album
                TimeSpan toteTime = context.PlayLists.Where(i => i.PlayListID == playID).Select(t => t.PlayListDuration).FirstOrDefault();
                string toteTimeString = toteTime.ToString();

                context.SaveChanges();


            return (playListData, totalTracks, toteTimeString);

        }

        /// <summary>
        /// This method inserts the songs into the database table.
        /// </summary>
        /// <param name="TempMusicHolder">takes in the data from the binding list of the DataGridView</param>
        /// <param name="playList">Grabs the name of the playlist so it knows what table it needs to insert the data into.</param>
        internal void InsertSongsIntoTable(BindingList<Music> TempMusicHolder, PlayList playList)
        {
                string modifiedName = playList.PlaylistName.Replace(" ", "_");

                //SQL command to insert information into the table:
                var addMusicQuery = new StringBuilder($@"INSERT INTO [{modifiedName}] (Title, Composer, Album, songTime, genre, explicitLyrics, songAudio) VALUES ");

            foreach (Music song in TempMusicHolder)
            {
                Debug.WriteLine(song);
            }

                //Thank you ChatGPT for not making write all of this.
                foreach (Music song in TempMusicHolder)
                {
                    if (song.Title != null || song.Album != null || song.Composer != null)
                    {
                    addMusicQuery.Append($"('{song.Title.Replace("'", "''")}', ");
                    addMusicQuery.Append($"'{song.Composer.Replace("'", "''")}', ");
                    addMusicQuery.Append($"'{song.Album.Replace("'", "''")}', ");
                    addMusicQuery.Append($"'{song.SongTime}', "); // assuming songTime is numeric (e.g., seconds or milliseconds)
                    addMusicQuery.Append($"'{song.Genre.Replace("'", "''")}', ");
                    addMusicQuery.Append($"{(song.ExplicitLyrics ? 1 : 0)}, "); // assuming explicitLyrics is a boolean, storing 1 for true and 0 for false
                    addMusicQuery.Append($"'{song.SongAudio.Replace("'", "''")}'),");
                    }
                }

                // Remove the last comma
                addMusicQuery.Length--;
                addMusicQuery.Append(";"); // Finish the query with a semicolon

                Debug.WriteLine(addMusicQuery.ToString());

            AccessDBWithConStrings(addMusicQuery.ToString());

            //In case a song is missing information, this will appear.
            StringBuilder couldNotAddSong = new();
            foreach (Music song in TempMusicHolder)
            {
                if (song.Title == null || song.Album == null || song.Composer == null)
                {
                    couldNotAddSong.Append(song.SongAudio + " | ");
                }
            }
            
            if (couldNotAddSong.Length >= 4)
            {
                MessageBox.Show($"The following music could not be added to the playlist: {couldNotAddSong.ToString()}. This is probably because the Song's title is missing, the song's Album is missing or because the Contributing artists is missing.", "Incomplete data");
            }
        }

        /// <summary>
        /// Allows either single songs or a batch of songs to be deleted from a playlist table.
        /// </summary>
        /// <param name="songIDsToRemove">The SongID of each song that the user has selected.</param>
        /// <param name="songFileToRemove">The .mp3 file of the song that is getting removed.</param>
        /// <param name="playListData">The actual data list that is getting updated / affected by the deletion of the songs.</param>
        /// <param name="playList">Which playlist is getting affected by this deletion event.</param>
        internal void deleteSongsFromTable(List<Music>songIDsToRemove,List<string>songFileToRemove, BindingList<Music> playListData, PlayList playList)
        {
             
            string modifiedName = playList.PlaylistName.Replace(" ", "_");
            //Does all that fancy stuff to where "Dynamism" or whatever it is called can be applied here.
            var deleteMusicQuery = new StringBuilder($"DELETE FROM [{modifiedName}] WHERE MusicID IN (");
            foreach(Music song in songIDsToRemove)
            {
                deleteMusicQuery.Append($"{song.MusicID},");
            }
            deleteMusicQuery.Length--;
            deleteMusicQuery.Append(");");

            Debug.WriteLine(deleteMusicQuery.ToString());
            
            //Using a method for general use queries
            AccessDBWithConStrings(deleteMusicQuery.ToString());

            //Actually deletes the audio from the folder
            string correctedFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AudioFolders", playList.PlaylistName);

            foreach (string file in songFileToRemove)
            {
                string fileDestination = Path.Combine(correctedFolderPath, file);
                    Debug.WriteLine(fileDestination);
                    File.Delete(fileDestination);
            }

            //Due to the nature of the program, the program has to reseed and reset the playList essentially. (The second half to make this work).

            //Correctly holds the un-deleted songs in a temporary hold location.
            var tempMusicHolder = playListData.Except(songIDsToRemove).ToList();
            //Resets the table fully, so ID is correctly represented.
            var cleanSlateQuery = $"TRUNCATE TABLE [{modifiedName}]";

            //Using a method for general use queries
            AccessDBWithConStrings(cleanSlateQuery);

            //This re-adds songs into DB; prevents 0 songs left from crashing program.
            BindingList<Music> correctDataHolder = new BindingList<Music>();
            foreach(Music song in tempMusicHolder)
            {
                correctDataHolder.Add(song);
            }
            if (correctDataHolder.Count > 0)
            {
                InsertSongsIntoTable(correctDataHolder, playList);
            }
            
        }


        /// <summary>
        /// Deletes the whole playlist and all of the songs as well.
        /// </summary>
        /// <param name="context">The context for the database</param>
        /// <param name="playList">The selected playlist that will be deleted.</param>
        /// <param name="playListName">Shows the name of the selected playlist that will be deleted.</param>
        internal void deletePlayList(MusicPlayListContext context, PlayList playList, string playListName)
        {
            //FIRST HALF; delete the table from the DB and update the playlist table to correctly reflect this change.

            //Modify the Database name
            string modifiedName = playList.PlaylistName.Replace(" ", "_");

            //This is the query used to drop the table from the DataBase
            var deletePlayListQuery = $"DROP TABLE [{modifiedName}]; DELETE FROM [PlayLists] WHERE PlayListID = {playList.PlayListID};";

            Debug.WriteLine(deletePlayListQuery.ToString());
            //Execute 1st Query
            AccessDBWithConStrings(deletePlayListQuery);

            //Correctly holds the un-deleted playlists in a temporary hold location.
            var tempPlayListHolder = context.PlayLists.ToList();

            // This has to be done because LINQ queries can not do this themselves.
            var cleanSlateQuery = $"TRUNCATE TABLE [PlayLists]";

            Debug.WriteLine(cleanSlateQuery);
            //Execute 2nd query
           AccessDBWithConStrings(cleanSlateQuery);

            //Re-adds each playlist into the DB
            foreach (PlayList play in tempPlayListHolder)
            {
                PlayList reAddPlayList = new PlayList();

                reAddPlayList.PlaylistName = play.PlaylistName;
                reAddPlayList.PlayListImage = play.PlayListImage;
                reAddPlayList.PlayListDuration = play.PlayListDuration;
                reAddPlayList.PlayListTotalTracks = play.PlayListTotalTracks;
                
                if (reAddPlayList != null)
                {
                    context.PlayLists.Add(reAddPlayList);
                }
                 
            }
            //Correctly updates the playlist table.
            try
            {
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("MESSAGE: " + ex.Message);
                Console.WriteLine("INNER: " + ex.InnerException?.Message);
            }

            //SECOND HALF; Delete the folder with all of the music stored inside it.

            //Actually deletes the audio from the folder (probably need to grab the name first and THEN start the deletion process for the table.
            string correctedFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AudioFolders", playList.PlaylistName);

            //Just in case the directory does not exist for whatever reason.
            if (Directory.Exists(correctedFolderPath))
            {
                Directory.Delete(correctedFolderPath, true);
            }
        }

        internal void ReOrganizePlayList(BindingList<Music> reOrganizedList, PlayList playList)
        {
            //Modify the Database name
            string modifiedName = playList.PlaylistName.Replace(" ", "_");

            //Clear the table that is being modified.
            var cleanSlateQuery = $"TRUNCATE TABLE [{modifiedName}]";

            Debug.WriteLine(cleanSlateQuery);
            //Runs the query
            AccessDBWithConStrings(cleanSlateQuery);
            //Re-adds the songs with a previously created method (re-usable code is wonderful).
            InsertSongsIntoTable(reOrganizedList, playList);
        }


        //--Used in frmModifyPlayList--\\
        internal void RenameTable(PlayList playlist, string newName)
        {
            //Modify to match database name
            string modifiedName = playlist.PlaylistName.Replace(" ", "_");
            string newModifiedName = newName.Replace(" ", "_");

            //Renames the table.
            var renameTableQuery = $"use MusicPlayListDB exec sp_rename [{modifiedName}], [{newModifiedName}];";

            AccessDBWithConStrings(renameTableQuery);
        }

        //--GEN USE CODE--\\

        /// <summary>
        /// This is a general-use query primarily meant for basic query executions.
        /// </summary>
        /// <param name="queryToExecute">The query that is going to get executed.</param>
        public void AccessDBWithConStrings(string queryToExecute)
        {
            //Connection string to the Database
            string connectionString = ConfigurationManager.ConnectionStrings["MusicPlayListDB"].ConnectionString;
            try
            {
                //Establish connection to the database
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();

                    //Execute the SQL statement
                    using (SqlCommand command = new SqlCommand(queryToExecute.ToString(), sqlConnection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"The following error occured: {ex}");
            }
        }

    }
}

