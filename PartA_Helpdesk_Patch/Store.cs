using System;
using System.IO;
namespace Helpdesk
{
    static class Store
    {
        static string file = @"C:\Users\Dev\Desktop\data\tickets.csv";

        public static void Add(string who)
        {
            Console.Write("Title: ");
            var title = Console.ReadLine();
            File.AppendAllText(file, who + "," + title + ",OPEN\n");
        }

        // PATCH v1.0.1: only ListAll changed.
        // First field = user, LAST field = status, everything in between = title (may contain commas).
        public static void ListAll()
        {
            foreach (var line in File.ReadAllLines(file))
            {
                var f = line.Split(',');
                var title = string.Join(",", f, 1, f.Length - 2);
                Console.WriteLine(title + " [" + f[f.Length - 1] + "] by " + f[0]);
            }
        }
    }
}
