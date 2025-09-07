using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Toolkit.Uwp.Notifications;

namespace RevitBackupCleaner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Run the cleaner and get a message for the notification
            string notificationMessage = Cleaner();

            // If there is a message show a toast notification
            if (!string.IsNullOrEmpty(notificationMessage))
            {
                ToastContentBuilder notification = new ToastContentBuilder();
                // Notification title
                notification.AddText("Revit Backup Cleaner");
                // Main notification message
                notification.AddText(notificationMessage);
                // Add the KAITECH logo as an inline image 
                notification.AddInlineImage(new Uri(Path.GetFullPath(".\\KAITECH Logo.png")));
                notification.Show();
            }

        }

        //Formats deleted files size units in bytes as KB, MB, or GB depending on the size value.
        static string FormatSize(long size)
        {
            if (size >= 1073741824)
                return $"{size / 1073741824.0:F2} GB";
            else if (size >= 1048576)
                return $"{size / 1048576.0:F2} MB";
            else if (size >= 1024)
                return $"{size / 1024.0:F2} KB";
            else
                return $"{size} Bytes";
        }


        static string Cleaner()
        {
            string dir = @"C:\Kaitech\A5_RevitBackupCleaner\Test_Data";
            if (!Directory.Exists(dir))
            {
                Console.WriteLine("Directory doesn't exist!");
                return null;
            }

            int deletedCount = 0;
            long deletedSize = 0;

            foreach (string file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
            {
                string fileName = Path.GetFileName(file);

                if ((Path.GetExtension(file) == ".rvt" || Path.GetExtension(file) == ".rfa") && fileName.Length > 9)
                {

                    //As Backup files always end with "a dot" + "4 digits" + "a dot" + "extension"
                    //meaning they    alwass end with   "."   +    "0001"  +   "."   + ("rvt"or"rfa")
                    //this equats to 1+4+1+3 = 9 digits after the project name with 5 digits before extension

                    //Get the five characters before the file extension starting nine characters from the end of the filename
                    string beforeExt = fileName.Substring(fileName.Length - 9, 5);

                    //Get the  characters before the file extension starting after the dot
                    string beforeExtAfterDot = beforeExt.Substring(1);

                    //Check if the 5 characters before the extension are dot plus only numbers
                    //The underscore after out int means we dont care about saving the output to avoid creating unused variable

                    if (beforeExt.StartsWith(".") && int.TryParse(beforeExtAfterDot, out int _))
                    {

                        try
                        {
                            FileInfo fi = new FileInfo(file);
                            deletedSize += fi.Length;
                            fi.Delete();
                            deletedCount++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Could not delete file: {ex.Message}");
                        }
                    }
                }
            }

            string notificationMessage = $"Number of deleted Revit backup files: {deletedCount} with total size: {FormatSize(deletedSize)}";
            return notificationMessage;
        }





    }
}
