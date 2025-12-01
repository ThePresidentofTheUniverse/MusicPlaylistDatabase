using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlaylistDatabase.Models.DataLayer
{
    internal class PlayList
    {
        [Key] //Signals to the program that this is a primary key
        public int PlayListID { get; set; } //The PK for the table
        public string PlaylistName { get; set; } //The name of the playlist
        public TimeSpan PlayListDuration { get; set; } //How long the whole playlist is.
        public int PlayListTotalTracks { get; set; } //The total amount of tracks in a playlist.
        //The image used to represent a playlist. Has to be stored in bytes since MSSQL hates anything that is not primative data.
        public byte[] PlayListImage { get; set; } 
                                                  


        public PlayList() { } //Default constructor

        //Does not contain PlayListID, as that will be incremented automatically.
        public PlayList(string playListName, TimeSpan playListDuration, int playListTotalTracks, byte[] playListImage)
        {
            this.PlaylistName = playListName;
            this.PlayListDuration = playListDuration;
            this.PlayListTotalTracks = playListTotalTracks;
            this.PlayListImage = playListImage;
        }

        //just in-case
        public override string ToString()
        {
            return $"{PlaylistName}|{PlayListDuration}|{PlayListTotalTracks}{PlayListImage}|";
        }
    }
}

//How to use SQL to insert Image Files

//The table example:
//CREATE TABLE ImageTable (
//ID INT IDENTITY(1,1) PRIMARY KEY,
//FileName NVARCHAR(255),
//ImageData VARBINARY(MAX)
//);

//The insert example:
//INSERT INTO ImageTable (FileName, ImageData)
//SELECT 'hotdog.jpg', BulkColumn
//FROM OPENROWSET(BULK N'C:\path\to\hotdog.jpg', SINGLE_BLOB) AS FileData;