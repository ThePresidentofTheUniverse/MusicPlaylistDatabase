using System.ComponentModel.DataAnnotations;

namespace MusicPlaylistDatabase.Models.DataLayer
{
    internal class Music
    {
        [Key] //This signals to the program that this is the PK; prevents it from having to guess.
        public int MusicID { get; set; } //The PK for the music to be recognized by.
        public string Title { get; set; } //The name of the song
        public string Composer { get; set; } //The primary composer of the song
        public string Album { get; set; } //The Album the song comes from.
        public TimeSpan SongTime { get; set; } //The length of the song i.e. = TimeSpan totalTime = new TimeSpan(hours, minutes, seconds)
        public string Genre { get; set; } //The genre of the song (Only needed for sorting purposes)
        public bool ExplicitLyrics { get; set; } //determines whether or not the song contains explicit lyrics (Only needed for sorting purposes)
        public string SongAudio { get; set; } //There is a way to store audio files inside a database, but I am unable to do so because of technical reasons.

        public Music() { } //The default constructor

        //Does not contain MusicID because that will be incremented automatically.
        public Music(string title, string composer, string album, TimeSpan songTime, string genre, bool explicitLyrics, string songAudio)
        {
            this.Title = title;
            this.Composer = composer;
            this.Album = album;
            this.SongTime = songTime;
            this.Genre = genre;
            this.ExplicitLyrics = explicitLyrics;
            this.SongAudio = songAudio;
        }

        //Just in-case
        public override string ToString()
        {
            return $"{Title}|{Composer}|{Album}|{SongTime}|{Genre}|{ExplicitLyrics}|{SongAudio}";
        }

    }
}