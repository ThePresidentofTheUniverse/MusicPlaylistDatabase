/*----------------------------------------------------
 * Program Title: Music / Playlist Builder
 * Author: Nolan Abbott
 * Start Date: [11/06/2025]
 * End Date: [11/30/2025]
 * Description: This is a program that connects to a MSSQL database to allow users to create music playlists. It actually plays the audio.
 * Usage / Issues: Deleting entries while file is being used will cause crashes. Adding in songs more than once per frmInspectPlaylist is opened will cause crashes.
 *                 The first bug has been fought for at least one-and-a-half to two weeks now; no solution has been found.
 *                 The other bug is fixable, but I am out of time to fix said bug and need to turn this in, the (probable) solution is in the btnReorganize
 *                 playlist method.
 *-----------------------------------------------------
 */
namespace MusicPlaylistDatabase
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmMusicPlayList());
        }
    }
}