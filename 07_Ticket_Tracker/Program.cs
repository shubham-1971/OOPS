using System;

class Program
{
    static void Main(string[] args)
    {
        TicketManager manager = new TicketManager();

        manager.LoadTickets();

        while (true)
        {
            Console.WriteLine("\n========== Ticket Tracker ==========");
            Console.WriteLine("1. Add Bug Ticket");
            Console.WriteLine("2. Add Feature Ticket");
            Console.WriteLine("3. Update Ticket Status");
            Console.WriteLine("4. Close Ticket");
            Console.WriteLine("5. Sort by Priority");
            Console.WriteLine("6. Display Kanban Board");
            Console.WriteLine("7. Exit");

            Console.Write("Enter choice : ");
            string choice = Console.ReadLine();

            // Add Bug Ticket
            if (choice == "1")
            {
                Console.Write("Ticket ID : ");
                string ticketId = Console.ReadLine();

                Console.Write("Title : ");
                string title = Console.ReadLine();

                Console.Write("Priority (High/Medium/Low) : ");
                string priority = Console.ReadLine();

                Console.Write("Status (To Do/In Progress/Done) : ");
                string status = Console.ReadLine();

                Console.Write("Severity : ");
                string severity = Console.ReadLine();

                BugTicket bug = new BugTicket(
                    ticketId,
                    title,
                    priority,
                    status,
                    severity
                );

                manager.AddTicket(bug);
                manager.SaveTickets();

                Console.WriteLine("Bug Ticket Added Successfully.");
            }

            // Add Feature Ticket
            else if (choice == "2")
            {
                Console.Write("Ticket ID : ");
                string ticketId = Console.ReadLine();

                Console.Write("Title : ");
                string title = Console.ReadLine();

                Console.Write("Priority (High/Medium/Low) : ");
                string priority = Console.ReadLine();

                Console.Write("Status (To Do/In Progress/Done) : ");
                string status = Console.ReadLine();

                Console.Write("Effort Estimate : ");
                int effort = int.Parse(Console.ReadLine());

                FeatureTicket feature = new FeatureTicket(
                    ticketId,
                    title,
                    priority,
                    status,
                    effort
                );

                manager.AddTicket(feature);
                manager.SaveTickets();

                Console.WriteLine("Feature Ticket Added Successfully.");
            }

            // Update Status
            else if (choice == "3")
            {
                Console.Write("Ticket ID : ");
                string ticketId = Console.ReadLine();

                Console.Write("New Status : ");
                string status = Console.ReadLine();

                if (manager.UpdateStatus(ticketId, status))
                {
                    manager.SaveTickets();
                    Console.WriteLine("Status Updated.");
                }
                else
                {
                    Console.WriteLine("Ticket Not Found.");
                }
            }

            // Close Ticket
            else if (choice == "4")
            {
                Console.Write("Ticket ID : ");
                string ticketId = Console.ReadLine();

                if (manager.CloseTicket(ticketId))
                {
                    manager.SaveTickets();
                    Console.WriteLine("Ticket Closed.");
                }
                else
                {
                    Console.WriteLine("Ticket Not Found.");
                }
            }

            // Sort Tickets
            else if (choice == "5")
            {
                manager.SortByPriority();

                Console.WriteLine("\nTickets Sorted by Priority\n");

                foreach (Ticket ticket in manager.Tickets)
                {
                    Console.WriteLine(ticket.Summary());
                }
            }

            // Kanban View
            else if (choice == "6")
            {
                manager.DisplayKanban();
            }

            // Exit
            else if (choice == "7")
            {
                Console.WriteLine("Exiting Program...");
                break;
            }

            else
            {
                Console.WriteLine("Invalid Choice.");
            }
        }
    }
}