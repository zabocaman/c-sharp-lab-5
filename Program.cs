using System;  
class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to the Website Visitor Tracker \n"); 

        // Asks the user how many visitors came today
        Console.Write("Enter how many visitors came today: "); //Part 1
        int totalVisitors = Convert.ToInt32(Console.ReadLine()); // Store user input as an integer

        // Create an array of 4 page names
        string[] pages = { "Home", "About", "QA", "Profile" }; //Part 2

        //Create another array for visit counts
        int[] visits = new int[pages.Length]; //  Part 3

        //Show a numbered menu so the user knows which number belongs to which page
        Console.WriteLine("\nSelect which page each visitor visited:"); //Part 4 beginning through \n


        for (int i = 0; i < pages.Length; i++)   // Part 4: Loop through each page, incrase count
        {
            Console.WriteLine($"{i + 1}. {pages[i]}");  // Display menu like: 1. Home, 2. About, etc.
        }

        // 5) Go through each visitor one by one
        for (int i = 1; i <= totalVisitors; i++)   // Big box; Repeat for total number of visitors
        {
            Console.Write($"\nVisitor #{i} - Enter page number: "); // Ask which page they visited by page number and...
            int choice = Convert.ToInt32(Console.ReadLine());       // ...read their page number choice

           
            if (choice >= 1 && choice <= pages.Length) //smaller box, if else in the for loop
            {
                visits[choice - 1]++; // Increase the count for that page starting from zero
            }
            else
            {
                // 5c: If invalid, skip visitor and show a message
                Console.WriteLine("Invalid page number. Skipping visitor.");
            }
        }

        // Part 6 Display report
        Console.WriteLine("\n Daily Report");
        for (int i = 0; i < pages.Length; i++)  // Loop through all pages
        {
            // Calculate the percentage of visits for each page
            double percentage = (double)visits[i] / totalVisitors * 100;

            // Show page name, number of visits, and percentage
            Console.WriteLine($"{pages[i]} - {visits[i]} visits ({percentage:F1}%)");
        }

        int maxVisits = visits[0];   // Start by assuming the first page is most popular
        string mostPopular = pages[0];

        // Loop through remaining pages to find if any has more visits
        for (int i = 1; i < pages.Length; i++)
        {
            if (visits[i] > maxVisits)   // Found a page with more visits
            {
                maxVisits = visits[i];   // Update highest visit count
                mostPopular = pages[i];  // Store name of that page
            }
        }

        // stretch goal part 2
        Console.WriteLine($"\nMost Popular Page: {mostPopular} ({maxVisits} visits)");

        // End of program with nte
        Console.WriteLine("\n End of Report");
    }
}
