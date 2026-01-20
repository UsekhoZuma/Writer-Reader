using System.IO;
using System;
using System.Text.RegularExpressions;

namespace ASCII_Art
{
    class Program
    {
        private static string StaticDirectory = "C:\\Users\\CASH\\Documents\\Text"; // Change this to your desired static directory
        private static string[] files;
        static void Main(string[] args)
        {
            int choice = 0;
            do
            {
                try
                {
                    Console.Clear();
                    // Get the directory to work in when the program starts
                    Console.Write($"Default directory is {StaticDirectory}\nEnter the directory path you would like to use or press enter to stick with default: ");
                    string sDir = Console.ReadLine();
                    if (sDir != "") StaticDirectory = Regex.Unescape(sDir);

                    Console.Clear();
                    Console.WriteLine("\nChoose an option:");
                    Console.WriteLine("1. Read a text file");
                    Console.WriteLine("2. Create a text file");
                    Console.WriteLine("3. Exit");
                    Console.Write("Enter your choice: ");
                    if (int.TryParse(Console.ReadLine(), out choice))
                    {
                        switch (choice)
                        {
                            case 1:
                                ReadFile();
                                break;
                            case 2:
                                CreateFile();
                                break;
                            case 3:
                                choice = -1;
                                break;
                            default:
                                Console.WriteLine("Invalid choice.Press any key to try again...");
                                Console.ReadKey();
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a number. \nPress any key to try again...");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    Console.Write("Press any key to try again...");
                    Console.ReadKey();
                }
            } while (choice != -1);

        }

        private static void ReadFile()
        {
            try
            {
                //2. ReadFile
                GetTextFiles(StaticDirectory);
                string sSelection = Console.ReadLine();
                int iSelection;

                //Only if the directory exists
                if (Directory.Exists(StaticDirectory))
                {
                    while (!int.TryParse(sSelection, out iSelection) || iSelection < 0 || iSelection > 4)
                    {
                        Console.Write("Enter a valid selection: ");
                        sSelection = Console.ReadLine();
                    }

                    files = Directory.GetFiles(StaticDirectory);

                    Console.Clear();

                    //Reads the contents of the txt file
                    FileStream FileStream = new FileStream($"{files[iSelection - 1]}", FileMode.Open, FileAccess.Read);
                    StreamReader reader = new StreamReader(FileStream);

                    Console.WriteLine(reader.ReadToEnd());
                }
                else //If the directory does not exist
                {
                    Console.WriteLine("Invalid Selection, returning to Main Menu");
                }

                Console.WriteLine("Press any key to start again...");
                    
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while reading the file: {ex.Message}");
                Console.Write("Press any key to try again...");
            }
            Console.ReadKey();
        }

        private static void CreateFile()
        {
            try
            {
                //Prompts the user
                Console.Write("Enter the file name (including file extension): ");
                string fileExtension = Console.ReadLine();
                FileStream outFile = new FileStream($"{fileExtension}", FileMode.Create, FileAccess.Write);

                //Writes content to a txt file
                StreamWriter writer = new StreamWriter(outFile);
                Console.Write("Enter text to save in this file: ");
                string text = Console.ReadLine();
                writer.WriteLine(text);
                // Error occurs if the next two statements are reversed
                writer.Close();
                outFile.Close();

                //Done
                Console.WriteLine("File Created Successfully. Press any key to continue");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while creating the file: {ex.Message}");
                Console.Write("Press any key to try again...");
            }
            Console.ReadKey();
        }//Leave comment for improvement here:

        private static bool GetTextFiles(string directoryPath)
        {
            try
            {
                Console.Clear();
                if (Directory.Exists(directoryPath))
                {
                    int iCounter = 1;
                    files = Directory.GetFiles(directoryPath, "*.txt");
                    Console.WriteLine("Text files in the directory:");
                    foreach (string file in files)
                    {
                        Console.WriteLine($"{iCounter}. {Path.GetFileName(file)}");
                        iCounter++;
                    }
                    return true;
                }
                else
                {
                    Console.WriteLine("Directory does not exist.");
                    Console.Write("Press any key to try again...");
                    Console.ReadKey();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while listing files: {ex.Message}");
                Console.Write("Press any key to try again...");
                Console.ReadKey();
                return false;
            }
        }
    }
}