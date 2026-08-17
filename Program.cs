using System.Management;

namespace BootFileCreator;

internal abstract class Program
{
    private static void Main()
    {
        ManagementObjectCollection? disks = null;
        try
        {
            var diskScope = new ManagementScope(@"\\.\root\Microsoft\Windows\Storage");
            var diskQuery = new ObjectQuery("SELECT * FROM MSFT_DISK WHERE IsSystem = TRUE");
            using var diskSearcher = new ManagementObjectSearcher(diskScope, diskQuery);
            disks = diskSearcher.Get();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        var item = ShowMenu(disks);
        if (item != null) Console.WriteLine($"Selected {item["Number"]}");
    }

    private static string GetDiskInformation(ManagementBaseObject disk)
    {
        var type = (ushort)disk["PartitionStyle"] switch
        {
            1 => "MBR (Master Boot Record)",
            2 => "GPT (GUID Partition Table)",
            _ => "Unknown/RAW"
        };

        return $"Disk {disk["Number"]} | " +
               $"{disk["FriendlyName"]} | " +
               $"Partition Style: {type}";
    }

    private static ManagementBaseObject? ShowMenu(ManagementObjectCollection? options)
    {
        
        if (options == null) return null;
        var currentSelection = 0;
        
        ManagementBaseObject? currentDisk = null;
        Console.Clear();
        do
        {
            Console.WriteLine("Boot File Creator");
            Console.WriteLine();
            Console.WriteLine("Select a Disk");
            Console.CursorVisible = false;
            var i = 0;
            foreach (var option in options)
            {
                var output = "";
                if (i == currentSelection)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    currentDisk = option;
                    output += "> ";
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;
                }

                output += GetDiskInformation(option);
                Console.WriteLine(output);

                i++;
            }

            Console.ResetColor();
            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                {
                    if (currentSelection != 0) currentSelection--;
                    Console.Clear();
                    
                    break;
                }
                case ConsoleKey.DownArrow:
                {
                    if (currentSelection != options.Count - 1) currentSelection++;
                    Console.Clear();

                    break;
                }
                case ConsoleKey.Enter:
                {
                    Console.ResetColor();
                    return currentDisk;
                }
                default:
                    Console.Clear();
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Invalid Input");
                    Console.ResetColor();
                    break;
            }
        } while (true);

    }
}