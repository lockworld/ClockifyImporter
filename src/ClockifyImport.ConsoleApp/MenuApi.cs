using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ClockifyImport.ConsoleApp
{
    internal static class MenuApi
    {
        internal static void MainMenu()
        {
            // Verify config sections before continuing
                        

            bool cont = true;
            while (cont)
            {
                Console.Clear();
                Console.WriteLine("Welcome to the Clockify Data Importer!");
                Console.WriteLine("API Edition. Version " + Assembly.GetExecutingAssembly().GetName().Version);
                Console.WriteLine();

                Dictionary<string, string> mainopts = new()
                {
                    {"settings", "Configure application settings" },
                    {"get", "Get events to review in memory" }
                };
                string mainout = MenuHelper.WriteMenu(mainopts);
                switch (mainout.ToLower())
                {
                    case "settings":
                        Console.Write("Workspace ID: ");
                        string workspaceId = Console.ReadLine();
                        Console.Write("User ID: ");
                        string userId = Console.ReadLine();
                        Console.Write("API Key: ");
                        string apiKey = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(workspaceId)
                            && !string.IsNullOrWhiteSpace(userId)
                            && !string.IsNullOrWhiteSpace(apiKey))
                        {
                            SecretStore.Save(workspaceId, userId, apiKey);
                        }
                        else
                        {
                            MenuHelper.Continue("Invalid entries. Settings were not saved.");
                        }
                        break;
                    case "get":
                        ApiHelper.GetTimeEntries(DateTime.Now, DateTime.Now);
                        break;
                    default:
                        Console.WriteLine("Invalid entry. Press [Enter] to try again.");
                        Console.ReadLine();
                        break;
                }

                // Check for continuation
                Console.Write("Continue? (Y/N) ");
                string constr = Console.ReadLine();
                if (!constr.Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    cont = false;
                }
            }
        }
    }
}
