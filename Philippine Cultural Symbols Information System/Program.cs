using System;

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Philippine_Cultural_Symbols_Information_System
{
    internal class Program
    {
        Hashtable culture = new Hashtable();

        static void Main(string[] args)
        {
            Hashtable Symbols = new Hashtable();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("----- PHILIPPINE CULTURAL SYMBOLS INFORMATION SYSTEM -----");
                Console.WriteLine("[1] Display All Symbols");
                Console.WriteLine("[2] Add New Symbol");
                Console.WriteLine("[3] Edit Symbol");
                Console.WriteLine("[4] Delete Symbol");
                Console.WriteLine("[5] Search Symbol");
                Console.WriteLine("[6] Exit");
                Console.Write("Enter choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n--- ALL CULTURAL SYMBOLS ---");
                        if (Symbols.Count == 0)
                            Console.WriteLine("No symbols stored.");
                        else
                        {
                            foreach (DictionaryEntry item in Symbols)
                            {
                                Console.WriteLine($"\nSymbol Name: {item.Key}");
                                Console.WriteLine($"Description: {item.Value}");
                            }
                        }
                        Pause();
                        break;

                    case "2":
                        Console.Write("\nEnter Symbol Name: ");
                        string newKey = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(newKey))
                        {
                            Console.WriteLine("Symbol name cannot be empty!");
                            Pause();
                            break;
                        }

                        if (Symbols.ContainsKey(newKey))
                        {
                            Console.WriteLine("Symbol already exists!");
                            Pause();
                            break;
                        }

                        Console.Write("Enter Description: ");
                        string newDesc = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(newDesc))
                        {
                            Console.WriteLine("Description cannot be empty!");
                            Pause();
                            break;
                        }

                        Symbols.Add(newKey, newDesc);
                        Console.WriteLine("Symbol successfully added!");
                        Pause();
                        break;

                    case "3":
                        Console.Write("\nEnter Symbol Name to Edit: ");
                        string editKey = Console.ReadLine();

                        if (!Symbols.ContainsKey(editKey))
                        {
                            Console.WriteLine("Symbol not found!");
                            Pause();
                            break;
                        }

                        Console.Write("Enter New Description: ");
                        string editedDesc = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(editedDesc))
                        {
                            Console.WriteLine("Description cannot be empty!");
                            Pause();
                            break;
                        }

                        Symbols[editKey] = editedDesc;
                        Console.WriteLine("Symbol updated successfully!");
                        Pause();
                        break;

                    case "4":
                        Console.Write("\nEnter Symbol Name to Delete: ");
                        string delKey = Console.ReadLine();

                        if (!Symbols.ContainsKey(delKey))
                        {
                            Console.WriteLine("Symbol not found!");
                            Pause();
                            break;
                        }

                        Symbols.Remove(delKey);
                        Console.WriteLine("Symbol deleted successfully!");
                        Pause();
                        break;

                    case "5":
                        Console.Write("\nEnter Symbol Name to Search: ");
                        string searchKey = Console.ReadLine();

                        if (Symbols.ContainsKey(searchKey))
                        {
                            Console.WriteLine($"\nSymbol Name: {searchKey}");
                            Console.WriteLine($"Description: {Symbols[searchKey]}");
                        }
                        else
                        {
                            Console.WriteLine("Symbol not found!");
                        }
                        Pause();
                        break;

                    case "6":
                        Console.Write("\nAre you sure you want to exit? (Y/N): ");
                        if (Console.ReadLine().ToUpper() == "Y")
                            running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please enter 1–6.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
     
