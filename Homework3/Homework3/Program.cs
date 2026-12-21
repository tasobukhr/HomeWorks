using System.ComponentModel.DataAnnotations;

namespace Homework3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task1

            Console.Write("Enter array size: ");
            var size = int.Parse(Console.ReadLine());
            Console.Write($"Enter {size} numbers separated by space: ");
            var numbers = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .Take(size)
                .ToArray();

            var evens = numbers.Where(x => x % 2 == 0).ToArray();
            var odds = numbers.Where(x => x % 2 != 0).ToArray();

            Console.WriteLine($"Array #1: {string.Join(" ", evens)}");
            Console.WriteLine($"Array #2: {string.Join(" ", odds)}");
            #endregion

            #region Task2

            var contacts = new Dictionary<string, string>();
            var running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Add contact");
                Console.WriteLine("2 - Delete contact");
                Console.WriteLine("3 - Update contact");
                Console.WriteLine("4 - Show all contacts");
                Console.WriteLine("5 - Search contact");
                Console.WriteLine("0 - Exit");
                Console.Write("Choose an option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter name: ");
                        var newName = Console.ReadLine();
                        Console.Write("Enter phone: ");
                        var newPhone = Console.ReadLine();
                        if (contacts.ContainsKey(newName))
                        {
                            Console.WriteLine("Contact alreade exists");
                        }
                        else
                        {
                            contacts.Add(newName, newPhone);
                            Console.WriteLine("Contact added");
                        }
                        break;

                    case "2":
                        Console.Write("Enter name to delete: ");
                        var deleteName = Console.ReadLine();
                        if (contacts.Remove(deleteName))
                        {
                            Console.WriteLine("Contact deleted");
                        }
                        else
                        {
                            Console.WriteLine("Contact not found");
                        }
                        break;

                    case "3":
                        Console.Write("Enter name to update: ");
                        var updateName = Console.ReadLine();
                        if (contacts.ContainsKey(updateName))
                        {
                            Console.Write("Enter new phone: ");
                            contacts[updateName] = Console.ReadLine();
                            Console.WriteLine("Contact updated");
                        }
                        else
                        {
                            Console.WriteLine("Contact not found");
                        }
                        break;

                    case "4":
                        if (contacts.Count == 0)
                        {
                            Console.WriteLine("No contacts");
                        }
                        foreach (var contact in contacts.OrderBy(c => c.Key))
                        {
                            Console.WriteLine($"{contact.Key}: {contact.Value}");
                        }
                        break;

                    case "5":
                        Console.Write("Enter part of the name: ");
                        var search = Console.ReadLine().ToLower();
                        var found = contacts
                            .Where(c => c.Key.ToLower().Contains(search))
                            .ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("Nothin found");
                        }
                        foreach (var contact in found)
                        {
                            Console.WriteLine($"{contact.Key}: {contact.Value}");
                        }
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }

            #endregion

            #region Task3

            Console.Write("Enter how many numbers: ");
            var count = int.Parse(Console.ReadLine());
            Console.Write($"Enter {count} numbers seperated by space: ");
            var values = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .Take(count)
                .ToArray();

            var groups = values.GroupBy(x => x);
            foreach (var group in groups)
            {
                Console.WriteLine($"{group.Key} appears {group.Count()} times sum {group.Sum()}");
            }
            #endregion

            #region Task4

            int[] results = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.Write("Enter how many top results to show: ");
            var top = int.Parse(Console.ReadLine());

            var topResults = results
                .OrderByDescending(x => x)
                .Take(top)
                .OrderBy(x => x);

            Console.WriteLine(string.Join(" ", topResults));

            #endregion
        }
    }
}
