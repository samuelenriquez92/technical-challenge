using System;

namespace DoublyLinkedListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var list = new DoublyLinkedList<int>();
            while (true)
            {
                Console.WriteLine("\nDoubly Linked List Menu:");
                Console.WriteLine("1. Insert at Head");
                Console.WriteLine("2. Insert at Tail");
                Console.WriteLine("3. Remove by Value");
                Console.WriteLine("4. Remove by Index");
                Console.WriteLine("5. Remove Duplicates");
                Console.WriteLine("6. Search for Element");
                Console.WriteLine("7. Size of List");
                Console.WriteLine("8. Print List");
                Console.WriteLine("9. Exit");
                Console.Write("Select an option: ");
                var input = Console.ReadLine();
                Console.WriteLine();
                switch (input)
                {
                    case "1":
                        Console.Write("Enter value to insert at head: ");
                        if (int.TryParse(Console.ReadLine(), out int headVal))
                        {
                            list.InsertHead(headVal);
                            Console.WriteLine("Inserted at head.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input.");
                        }
                        break;
                    case "2":
                        Console.Write("Enter value to insert at tail: ");
                        if (int.TryParse(Console.ReadLine(), out int tailVal))
                        {
                            list.InsertTail(tailVal);
                            Console.WriteLine("Inserted at tail.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input.");
                        }
                        break;
                    case "3":
                        Console.Write("Enter value to remove: ");
                        if (int.TryParse(Console.ReadLine(), out int remVal))
                        {
                            if (list.RemoveByValue(remVal))
                                Console.WriteLine("Element removed.");
                            else
                                Console.WriteLine("Element not found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input.");
                        }
                        break;
                    case "4":
                        Console.Write("Enter index to remove: ");
                        if (int.TryParse(Console.ReadLine(), out int remIdx))
                        {
                            if (list.RemoveAt(remIdx))
                                Console.WriteLine("Element at index removed.");
                            else
                                Console.WriteLine("Invalid index.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input.");
                        }
                        break;
                    case "5":
                        list.RemoveDuplicates();
                        Console.WriteLine("Duplicates removed.");
                        break;
                    case "6":
                        Console.Write("Enter value to search: ");
                        if (int.TryParse(Console.ReadLine(), out int searchVal))
                        {
                            int idx = list.IndexOf(searchVal);
                            if (idx != -1)
                                Console.WriteLine($"Element found at index {idx}.");
                            else
                                Console.WriteLine("Element not found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input.");
                        }
                        break;
                    case "7":
                        Console.WriteLine($"Size of list: {list.Size()}");
                        break;
                    case "8":
                        Console.WriteLine("List contents:");
                        list.PrintList();
                        break;
                    case "9":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }
    }
}
