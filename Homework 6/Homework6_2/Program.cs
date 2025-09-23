using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, List<int>> contacts = new Dictionary<string, List<int>>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("1) - Add Contacts");
            Console.WriteLine("2) - Find Contacts");
            Console.WriteLine("3) - Remove Contacts");

            Console.WriteLine("Enter a number");
            int input = Convert.ToInt32(Console.ReadLine());

            switch (input)
            {
                case 1:
                    Console.WriteLine("Adding a Contact");
                    AddContacts();
                    break;
                case 2:
                    Console.WriteLine("Find Contact");
                    FindContacts();
                    break;
                case 3:
                    Console.WriteLine("Removing a Contact");
                    RemoveContacts();
                    break;
                default:
                    Console.WriteLine("Number not recognized, exiting loop.");
                    return;
            }
        }
    }

    static void AddContacts()
    {
        Console.WriteLine("Contact Name:");
        string contactName = Console.ReadLine();
        if (contacts.ContainsKey(contactName))
        {
            Console.WriteLine("Contact already exists.");
            return;
        }

        Console.WriteLine("How many digits is contact:");
        int numberOfDigits = Convert.ToInt32(Console.ReadLine());

        List<int> phoneNumbers = new List<int>();
        Console.WriteLine("Enter Phone Number:");
        for (int i = 0; i < numberOfDigits; i++)
        {
            int phoneNumber = Convert.ToInt32(Console.ReadLine());
            phoneNumbers.Add(phoneNumber);
        }
        contacts.Add(contactName, phoneNumbers);
    }

    static void FindContacts()
    {
        Console.WriteLine("Contact Name:");
        string contactName = Console.ReadLine();

        if (contacts.ContainsKey(contactName))
        {
            List<int> phoneNumbers = contacts[contactName];
            phoneNumbers.ForEach(x => Console.WriteLine(x));
        }
        else
        {
            Console.WriteLine("Contact not found.");
        }
    }

    static void RemoveContacts()
    {
        Console.WriteLine("Contact Name:");
        string contactName = Console.ReadLine();

        if (contacts.ContainsKey(contactName))
        {
            contacts.Remove(contactName);
            Console.WriteLine("Contact Removed");
        }
        else
        {
            Console.WriteLine("Contact Not Found");
        }
    }
}
