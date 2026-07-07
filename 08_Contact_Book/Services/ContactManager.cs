using System;
using System.Collections.Generic;
using System.IO;

public class ContactManager
{
    public List<Contact> Contacts { get; set; }

    public ContactManager()
    {
        Contacts = new List<Contact>();
    }

    public void AddContact(Contact contact)
    {
        (bool validPhone, string msg) = Validator.ValidatePhone(contact.Phone);

        if (!validPhone)
        {
            Console.WriteLine(msg);
            return;
        }

        (bool validEmail, string message) = Validator.ValidateEmail(contact.Email);

        if (!validEmail)
        {
            Console.WriteLine(message);
            return;
        }

        Contacts.Add(contact);
    }

    public void SaveContacts()
    {
        string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");
        string fileName = Path.Combine(baseDir, "contacts.txt");

        using (StreamWriter writer = new StreamWriter(fileName))
        {
            foreach (Contact contact in Contacts)
            {
                writer.WriteLine(contact.ToString());
            }
        }
    }

    public void LoadContacts()
    {
        Contacts.Clear();

        try
        {
            string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");
            string fileName = Path.Combine(baseDir, "contacts.txt");

            foreach (string line in File.ReadAllLines(fileName))
            {
                string[] data = line.Trim().Split(',');

                if (data.Length != 4)
                {
                    Logger.Log($"{line.Trim()} -> invalid number of fields");
                    continue;
                }

                string name = data[0];
                string phone = data[1];
                string email = data[2];
                string category = data[3];

                (bool validPhone, string message) = Validator.ValidatePhone(phone);

                if (!validPhone)
                {
                    Logger.Log($"{line.Trim()} -> {message}");
                    continue;
                }

                (bool validEmail, string msg) = Validator.ValidateEmail(email);

                if (!validEmail)
                {
                    Logger.Log($"{line.Trim()} -> {msg}");
                    continue;
                }

                Contacts.Add(new Contact(name, phone, email, category));
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("contacts.txt not found");
        }
    }

    public void DisplayContacts()
    {
        if (Contacts.Count == 0)
        {
            Console.WriteLine("No Contact");
            return;
        }

        foreach (Contact contact in Contacts)
        {
            contact.Display();
            Console.WriteLine(new string('-', 20));
        }
    }

    public Contact SearchContact(string name)
    {
        foreach (Contact contact in Contacts)
        {
            if (contact.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return contact;
            }
        }

        return null;
    }

    public void SortContacts()
    {
        Contacts.Sort((c1, c2) =>
            string.Compare(c1.Name, c2.Name, StringComparison.OrdinalIgnoreCase));
    }

    public Contact BinarySearch(string name)
    {
        SortContacts();

        int low = 0;
        int high = Contacts.Count - 1;

        while (low <= high)
        {
            int mid = (low + high) / 2;

            string current = Contacts[mid].Name.ToLower();

            int compare = string.Compare(current, name.ToLower());

            if (compare == 0)
            {
                return Contacts[mid];
            }
            else if (compare < 0)
            {
                low = mid + 1;
            }
            else
            {
                high = mid - 1;
            }
        }

        return null;
    }

    public List<Tuple<string, string, string>> FindDuplicates()
    {
        Dictionary<string, string> phoneDict = new Dictionary<string, string>();

        List<Tuple<string, string, string>> duplicates =
            new List<Tuple<string, string, string>>();

        foreach (Contact contact in Contacts)
        {
            if (phoneDict.ContainsKey(contact.Phone))
            {
                if (phoneDict[contact.Phone] != contact.Name)
                {
                    duplicates.Add(
                        Tuple.Create(
                            phoneDict[contact.Phone],
                            contact.Name,
                            contact.Phone));
                }
            }
            else
            {
                phoneDict[contact.Phone] = contact.Name;
            }
        }

        return duplicates;
    }
}