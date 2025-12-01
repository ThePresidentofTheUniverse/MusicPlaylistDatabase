using MusicPlaylistDatabase.Models.DataLayer;
using MusicPlaylistDatabase.Models.DataLayer.DataAccessLayer;
using System.ComponentModel;
using System.Diagnostics;

namespace MusicPlaylistDatabase
{
    public partial class frmReorganizePlayList : Form
    {
        //Instance of the Data Access Layer
        MusicPlayListDataAccess dataAccess = new MusicPlayListDataAccess();
        //The two lists that contain the metadata
        List<Music> currentSongs = new List<Music>();
        BindingList<Music> newSongs = new BindingList<Music>();
        PlayList playList = new PlayList();

        internal frmReorganizePlayList(BindingList<Music> playListData, PlayList selectedPlayList)
        {
            InitializeComponent();
            //Adds the music to the correct lists
            foreach (Music music in playListData)
            {
                currentSongs.Add(music);
                lstCurrentOrder.Items.Add(music.Title);
                Debug.WriteLine(music);
            }

            //Stores the playList information
            playList = selectedPlayList;
        }

        //Adds songs to the new order.
        private void btnSendTonew_Click(object sender, EventArgs e)
        {
            string selectedValue = lstCurrentOrder.Text.ToString();
            Debug.WriteLine(selectedValue);

            if (lstCurrentOrder.SelectedItems.Count != 0)
            {
                //Allows the lists with the ugly information (metadata) to be updated properly
                int itemIndex = lstCurrentOrder.SelectedIndex;

                lstNewOrder.Items.Add(selectedValue);
                lstCurrentOrder.Items.Remove(selectedValue);

                newSongs.Add(currentSongs[itemIndex]);
                currentSongs.Remove(currentSongs[itemIndex]);
            }
            else
            {
                Debug.WriteLine("Nothing selected.");
            }
        }

        //Puts songs back to the current order.
        private void btnBackToCurrent_Click(object sender, EventArgs e)
        {
            string selectedValue = lstNewOrder.Text.ToString();
            Debug.WriteLine(selectedValue);
            if (lstNewOrder.SelectedItems.Count != 0)
            {
                int itemIndex = lstNewOrder.SelectedIndex;

                lstCurrentOrder.Items.Add(selectedValue);
                lstNewOrder.Items.Remove(selectedValue);


                currentSongs.Add(newSongs[itemIndex]);
                newSongs.Remove(newSongs[itemIndex]);
            }
            else
            {
                Debug.WriteLine("Nothing is selected.");
            }
        }

        //Sends selected item up a row.
        private void btnSendUpwards_Click(object sender, EventArgs e)
        {

            if (lstNewOrder.SelectedItems.Count != 0 && lstNewOrder.SelectedIndex != 0)
            {
                int valuePosition = lstNewOrder.SelectedIndex;

                //the index the user is trying to swap
                int selectedIndex = valuePosition;
                //The index that will be swapped
                int indexSwitched = valuePosition - 1;

                Debug.WriteLine(selectedIndex);
                Debug.WriteLine(indexSwitched);


                //Actually swaps the items in the background
                (newSongs[selectedIndex], newSongs[indexSwitched]) = (newSongs[indexSwitched], newSongs[selectedIndex]);

                //The standard way of swapping.
                if (lstNewOrder.SelectedIndex != lstNewOrder.Items.Count - 1)
                {
                    //Grabs the items and removes from list
                    object selectedItem = lstNewOrder.Items[selectedIndex];
                    object switchedItem = lstNewOrder.Items[indexSwitched];
                    lstNewOrder.Items.RemoveAt(selectedIndex);
                    lstNewOrder.Items.RemoveAt(indexSwitched);


                    lstNewOrder.Items.Insert(selectedIndex, switchedItem);
                    lstNewOrder.Items.Insert(indexSwitched, selectedItem);
                }
                else //If the item at the end of the list is selected.
                {
                    //Grabs the items and removes from list
                    object selectedItem = lstNewOrder.Items[selectedIndex];
                    object switchedItem = lstNewOrder.Items[indexSwitched];

                    lstNewOrder.Items.RemoveAt(selectedIndex);
                    lstNewOrder.Items.RemoveAt(indexSwitched);

                    //Adds items back in correct order.
                     lstNewOrder.Items.Add(selectedItem);
                     lstNewOrder.Items.Add(switchedItem);
                }
            }
        }

        //Sends selected item down a row.
        private void btnSendDownWards_Click(object sender, EventArgs e)
        {

            if (lstNewOrder.SelectedItems.Count != 0 && lstNewOrder.SelectedIndex != lstNewOrder.Items.Count -1)
            {
                int valuePosition = lstNewOrder.SelectedIndex;

                //the index the user is trying to swap
                int selectedIndex = valuePosition;
                //The index that will be swapped
                int indexSwitched = valuePosition +1;

                //Actually swaps the items in the background.
                (newSongs[selectedIndex], newSongs[indexSwitched]) = (newSongs[indexSwitched], newSongs[selectedIndex]);

                //The standard way of swapping.
                if (lstNewOrder.SelectedIndex != lstNewOrder.Items.Count - 1)
                {
                    //Grabs the items and removes from list
                    object selectedItem = lstNewOrder.Items[selectedIndex];
                    object switchedItem = lstNewOrder.Items[indexSwitched];
                    Debug.WriteLine(selectedItem);
                    Debug.WriteLine(switchedItem);

                    lstNewOrder.Items.RemoveAt(indexSwitched);
                    lstNewOrder.Items.RemoveAt(selectedIndex);

                    lstNewOrder.Items.Insert(selectedIndex, switchedItem);
                    lstNewOrder.Items.Insert(indexSwitched, selectedItem);

                }
                else //If the item at the end of the list is selected.
                {
                    //Grabs the items and removes from list
                    object selectedItem = lstNewOrder.Items[selectedIndex];
                    object switchedItem = lstNewOrder.Items[indexSwitched];

                    lstNewOrder.Items.RemoveAt(indexSwitched);
                    lstNewOrder.Items.RemoveAt(selectedIndex);


                    //Adds items back in correct order.
                    lstNewOrder.Items.Add(selectedItem);
                    lstNewOrder.Items.Add(switchedItem);
                }

            }
        }

        //NEEDS TO UPDATE THE DATABASE NOW.
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            //If not all songs have been added to the new order.
            if (currentSongs.Count != 0)
            {
                DialogResult result = MessageBox.Show($"Not all songs have been added to the new order. Would you like to just add the songs at the end?", "Unused Songs", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    foreach (Music song in currentSongs)
                    {
                        newSongs.Add(song);
                    }
                }
            }
            try
            {
                dataAccess.ReOrganizePlayList(newSongs, playList);

                this.Close();
            }
            catch(Exception er)
            {
                MessageBox.Show(er.Message);
            }

            
        }

    }
}
