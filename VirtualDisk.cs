using System;
using System.IO;

namespace Task1_os
{
    internal class VirtualDisk
    {
        private FileStream fileStream;

        public void Initialize(string path)
        {
            fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            Console.WriteLine("Virtual disk initialized.");
        }

        public void Write(string data)
        {
            if (fileStream == null)
            {
                Console.WriteLine("Disk not initialized.");
                return;
            }

            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(data);
            fileStream.Write(bytes, 0, bytes.Length);
            Console.WriteLine("Data written to virtual disk.");
        }

        public void Read()
        {
            if (fileStream == null)
            {
                Console.WriteLine("Disk not initialized.");
                return;
            }

            fileStream.Seek(0, SeekOrigin.Begin);
            byte[] buffer = new byte[fileStream.Length];
            fileStream.Read(buffer, 0, buffer.Length);
            string data = System.Text.Encoding.UTF8.GetString(buffer);
            Console.WriteLine("Disk content: " + data);
        }

        public void Seek(long position)
        {
            if (fileStream == null)
            {
                Console.WriteLine("Disk not initialized.");
                return;
            }

            fileStream.Seek(position, SeekOrigin.Begin);
            Console.WriteLine($"Pointer moved to position {position}.");
        }

        public void Flush()
        {
            if (fileStream == null)
            {
                Console.WriteLine("Disk not initialized.");
                return;
            }

            fileStream.Flush();
            Console.WriteLine("Changes flushed to virtual disk.");
        }

        public void Close()
        {
            if (fileStream != null)
            {
                fileStream.Close();
                Console.WriteLine("Virtual disk closed.");
            }
        }
    }
}