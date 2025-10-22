using System;
using System.Text;

namespace FatFileSystem
{
    internal class Program
    {
        static void Main()
        {
            VirtualDisk disk = new VirtualDisk();
            string diskPath = "minifat.bin";

            try
            {
                disk.Initialize(diskPath);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===== Virtual Disk Ready =====");
                Console.ResetColor();

                Console.WriteLine($"Disk size: {disk.GetDiskSize() / 1024} KB\n");

                byte[] dataToWrite = Encoding.UTF8.GetBytes("Hello Virtual Disk!");
                Array.Resize(ref dataToWrite, 1024); // Fill to full cluster size

                disk.WriteCluster(0, dataToWrite);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✔ Data written to cluster 0 successfully!");
                Console.ResetColor();

                byte[] readData = disk.ReadCluster(0);
                string text = Encoding.UTF8.GetString(readData).Trim('\0');

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n📖 Data read from cluster 0:");
                Console.ResetColor();
                Console.WriteLine(text);

                disk.CloseDisk();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n===== Disk closed successfully =====");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
