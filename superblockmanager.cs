using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;

using System;
using System.Text;

namespace Task1_os
{
    internal class SuperblockManager
    {
        private VirtualDisk virtualDisk;

        public SuperblockManager(VirtualDisk disk)
        {
            virtualDisk = disk;
            InitializeEmptySuperblock();
        }

        private void InitializeEmptySuperblock()
        {
            byte[] emptySuperblock = new byte[FsConstants.CLUSTER_SIZE];
            for (int i = 0; i < emptySuperblock.Length; i++)
                emptySuperblock[i] = 0;

            WriteSuperblock(emptySuperblock);
        }

        public void WriteSuperblock(byte[] data)
        {
            virtualDisk.Seek(FsConstants.SUPERBLOCK_CLUSTER * FsConstants.CLUSTER_SIZE);
            virtualDisk.Write(Encoding.UTF8.GetString(data));
            virtualDisk.Flush();
            Console.WriteLine("Superblock written successfully.");
        }

        public void ReadSuperblock()
        {
            virtualDisk.Seek(FsConstants.SUPERBLOCK_CLUSTER * FsConstants.CLUSTER_SIZE);
            virtualDisk.Read();
        }
    }
}
