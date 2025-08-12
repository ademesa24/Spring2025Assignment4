using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Spring2025Assignment4
{
    internal class Program
    {
        private const string FILE_NAME = "rides.csv";
        private static List<Ride> rides = new List<Ride>();

        static void Main()
        {
            LoadRidesFromFile();

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== Thrilladelphia Ride Manager ===");
                Console.ResetColor();
                Console.WriteLine("[1] Display All Rides");
                Console.WriteLine("[2] Search for a Ride by Name");
                Console.WriteLine("[3] Add a New Ride");
                Console.WriteLine("[4] Edit a Ride");
                Console.WriteLine("[5] Remove a Ride");
                Console.WriteLine("[6] Quit and Save");

                Console.Write("\nEnter your choice: ");
                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": DisplayAllRides(); break;
                    case "2": SearchRide(); break;
                    case "3": AddRide(); break;
                    case "4": EditRide(); break;
                    case "5": RemoveRide(); break;
                    case "6": running = false; SaveRidesToFile(); break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice. Press a key...");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void LoadRidesFromFile()
        {
            if (!File.Exists(FILE_NAME)) return;
            var lines = File.ReadAllLines(FILE_NAME);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 4 &&
                    int.TryParse(parts[1], out int fright) &&
                    double.TryParse(parts[2], out double cost) &&
                    int.TryParse(parts[3], out int visitors))
                {
                    try
                    {
                        rides.Add(new Ride(parts[0], fright, cost, visitors));
                    }
                    catch { }
                }
            }
        }

        static void SaveRidesToFile()
        {
            File.WriteAllLines(FILE_NAME, rides.Select(r => r.ToCSVString()));
        }

        static void DisplayAllRides()
        {
            Console.Clear();
            if (rides.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No rides available.");
                Console.ResetColor();
            }
            else
            {
                foreach (var ride in rides.OrderBy(r => r.Name))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(ride.RideDetails());
                    Console.ResetColor();
                    Console.WriteLine();
                }
            }
            Pause();
        }

        static void SearchRide()
        {
            Console.Write("Enter ride name to search: ");
            string search = Console.ReadLine()?.Trim();
            var ride = rides.FirstOrDefault(r => r.Name.Equals(search, StringComparison.OrdinalIgnoreCase));
            if (ride == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ride not found.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(ride.RideDetails());
                Console.ResetColor();
            }
            Pause();
        }

        static void AddRide()
        {
            string name = PromptString("Enter the ride name: ");
            if (rides.Any(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("A ride with that name already exists!");
                Console.ResetColor();
                Pause();
                return;
            }

            int frightFactor = PromptInt("Enter the Fright Factor (0–100): ", 0, 100);
            double cost = PromptDouble("Enter the ride's cost to enter: ", 1.00, double.MaxValue);
            int visitors = PromptInt("Enter the # of visitors this ride had today: ", 0, int.MaxValue);

            rides.Add(new Ride(name, frightFactor, cost, visitors));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Ride added successfully!");
            Console.ResetColor();
            Pause();
        }

        static void EditRide()
        {
            Console.Write("Enter ride name to edit: ");
            string name = Console.ReadLine()?.Trim();
            var ride = rides.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (ride == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ride not found.");
                Console.ResetColor();
                Pause();
                return;
            }

            ride.FrightFactor = PromptInt("Enter new Fright Factor (0–100): ", 0, 100);
            ride.CostToEnter = PromptDouble("Enter new cost: ", 1.00, double.MaxValue);
            ride.VisitorsToday = PromptInt("Enter new # of visitors: ", 0, int.MaxValue);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Ride updated successfully!");
            Console.ResetColor();
            Pause();
        }

        static void RemoveRide()
        {
            Console.Write("Enter ride name to remove: ");
            string name = Console.ReadLine()?.Trim();
            var ride = rides.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (ride == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ride not found.");
                Console.ResetColor();
            }
            else
            {
                rides.Remove(ride);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Ride removed successfully.");
                Console.ResetColor();
            }
            Pause();
        }

        static string PromptString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid: cannot be empty.");
                Console.ResetColor();
            }
        }

        static int PromptInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!int.TryParse(Console.ReadLine(), out int value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid: please enter a number without decimals.");
                    Console.ResetColor();
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Value must be between {min} and {max}.");
                    Console.ResetColor();
                    continue;
                }
                return value;
            }
        }

        static double PromptDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!double.TryParse(Console.ReadLine(), out double value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid: please enter a number.");
                    Console.ResetColor();
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Value must be at least {min:F2}.");
                    Console.ResetColor();
                    continue;
                }
                return value;
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}

