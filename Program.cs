using System.Management;

namespace BootFileCreator;

internal abstract class Program
{
    private static void Main()
    {
        try
        {
            var scope = new ManagementScope(@"\\.\root\Microsoft\Windows\Storage");
            var diskQuery = new ObjectQuery("SELECT * FROM MSFT_DISK");
            using var diskSearcher = new ManagementObjectSearcher(scope, diskQuery);
            var disks = diskSearcher.Get();
            
            if (disks == null) return;
        
            var item = ShowMenu(disks);
            if (item == null) return;
        
            Console.WriteLine($"Selected {item["Number"]}");
            
            disks.Dispose();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        
        
    }

    private static string GetPartitionInformation(ManagementObjectCollection items)
    {
        var output = "";
        foreach (var item in items)
        {
            output += $"{item["PartitionNumber"]} | " +
                       $"{item["DriveLetter"]} | " +
                       $"System: {item["IsSystem"]} | " +
                       $"Boot: {item["IsBoot"]} \n";
        }
        return output;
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

    private static ManagementBaseObject? ShowMenu(ManagementObjectCollection options)
    {
        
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
                
                var partitionQuery = new ObjectQuery($"SELECT * FROM MSFT_Partition WHERE DiskNumber = {item["Number"]}");
                using var partitionSearcher = new ManagementObjectSearcher(scope, partitionQuery);
                var partitions = partitionSearcher.Get();
                if (partitions == null) break;

                Console.WriteLine($"Disk {item["Number"]} contains the following partitions: ");
                Console.WriteLine(GetPartitionInformation(partitions));

                i++;
            }

            Console.ResetColor();
            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow or ConsoleKey.LeftArrow:
                {
                    if (currentSelection != 0) currentSelection--;
                    Console.Clear();
                    
                    break;
                }
                case ConsoleKey.DownArrow or ConsoleKey.RightArrow:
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