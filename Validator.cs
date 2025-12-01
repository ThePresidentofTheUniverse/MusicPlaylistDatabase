using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlaylistDatabase
{
    internal class Validator
    {
        //Due to there being very minimal places where the user can actually break the program, the validator list really isn't much.

        public static string LineEnd {get; set;} = "\n"; //I like how they did this in the Options Maintenance validator, so I stole it.

        /// <summary>
        /// Determines whether or not a required textbox is null.
        /// </summary>
        /// <param name="value">The data inside the textbox</param>
        /// <param name="name">The name of the textbox</param>
        /// <returns>A message if there is nothing in the textbox.</returns>
        public static string IsNotEmpty(string value, string name)
        {
            string msg = "";
            if (value.IsNullOrEmpty() || value == "" || string.IsNullOrWhiteSpace(value))
            {
                msg = $"{name} is a required field.{LineEnd}";
            }
            return msg;
        }

        /// <summary>
        /// Determines whether or not the filepath given is valid and if it acutally exists.
        /// </summary>
        /// <param name="filePath">Takes in the filepath that user inputted.</param>
        /// <param name="name">Takes in which textfield the filepath is being checked in.</param>
        /// <returns>A string if the user has inputted incorrect data.</returns>
        public static string IsValidPath(string filePath, string name) //This might not work...
        {
            string msg = "";
            try
            {
                foreach (char c in Path.GetInvalidPathChars())
                {
                    if (filePath.Contains(c))
                    {
                        msg = $"{name} has the invalid character {c}. please change it to where it is a valid character.{LineEnd}";
                    }
                }
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    msg = $"{name} is a required field.{LineEnd}";
                }
                else if (!File.Exists(filePath))
                {
                    msg = $"{name} does not contain a valid file. Please make sure you selected the correct file.{LineEnd}";
                }
                else if (Directory.Exists(filePath)) //This works fine without an exclamation point?
                {
                    msg = $"{name} does not contain a valid directory. Please make sure you have a valid directory selected.{LineEnd}";
                }
                    return msg;
            }
            catch
            {
                return msg;
            }
        }

        /// <summary>
        /// Determines whether or not the inputted file can be considered a valid image.
        /// </summary>
        /// <param name="file">The file that the user picked out.</param>
        /// <param name="name">The name of the text box where the error occurred.</param>
        /// <returns>A string if the Image extension is not valid.</returns>
        public static string IsValidImageExtension(string file, string name)
        {
            string msg = "";
            string[] allowedExtensions = {".jpg", ".png" };

            string fileExentsion = Path.GetExtension(file).ToLower();

            // This here checks whether or not the file extension is valid.
            bool isValid = Array.Exists(allowedExtensions, ext => ext == fileExentsion);

            if (!isValid)
            {
                msg = $"{name} does not contain an image file that this program can use. Please convert the image to either a .jpg or a .png.{LineEnd}";
            }
            return msg;
        }
    }
}
