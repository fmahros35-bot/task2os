using System;

using System;

using System;

namespace Task1_os
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VirtualDisk disk = new VirtualDisk();
            disk.Initialize("virtualdisk.txt");

            SuperblockManager superblock = new SuperblockManager(disk);
            superblock.ReadSuperblock();

            disk.Close();
            Console.WriteLine("Done!");
        }
    }
}
