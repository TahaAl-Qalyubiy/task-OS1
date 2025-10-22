using System;
using System.IO;

namespace FatFileSystem
{
    internal class VirtualDisk
    {
        private const int CLUSTER_SIZE = 1024;
        private const int CLUSTERS_NUMBER = 1024;
        private readonly long diskSize = CLUSTER_SIZE * CLUSTERS_NUMBER;
        private string diskPath = string.Empty;
        private FileStream diskFileStream;
        private bool isOpen = false;

        public void Initialize(string path, bool createIfMissing = true)
        {
            if (isOpen)
                throw new InvalidOperationException("Disk is already open.");

            diskPath = path;

            if (!File.Exists(path))
            {
                if (!createIfMissing)
                    throw new FileNotFoundException("Disk file not found.");

                CreateEmptyDisk(path);
            }

            diskFileStream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite);
            isOpen = true;
        }

        private void CreateEmptyDisk(string path)
        {
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                byte[] empty = new byte[CLUSTER_SIZE];
                for (int i = 0; i < CLUSTERS_NUMBER; i++)
                {
                    fs.Write(empty, 0, CLUSTER_SIZE);
                }
            }
        }

        public byte[] ReadCluster(int clusterNumber)
        {
            CheckState(clusterNumber);

            byte[] buffer = new byte[CLUSTER_SIZE];
            diskFileStream.Seek(clusterNumber * CLUSTER_SIZE, SeekOrigin.Begin);
            diskFileStream.Read(buffer, 0, CLUSTER_SIZE);

            return buffer;
        }

        public void WriteCluster(int clusterNumber, byte[] data)
        {
            CheckState(clusterNumber);

            if (data.Length != CLUSTER_SIZE)
                throw new ArgumentException($"Data must be exactly {CLUSTER_SIZE} bytes.");

            diskFileStream.Seek(clusterNumber * CLUSTER_SIZE, SeekOrigin.Begin);
            diskFileStream.Write(data, 0, CLUSTER_SIZE);
            diskFileStream.Flush();
        }

        public long GetDiskSize()
        {
            return diskSize;
        }

        public void CloseDisk()
        {
            if (diskFileStream != null)
            {
                diskFileStream.Close();
                diskFileStream = null;
            }
            isOpen = false;
        }

        private void CheckState(int clusterNumber)
        {
            if (!isOpen)
                throw new InvalidOperationException("Disk is not open.");

            if (clusterNumber < 0 || clusterNumber >= CLUSTERS_NUMBER)
                throw new ArgumentOutOfRangeException(nameof(clusterNumber), "Invalid cluster number.");
        }
    }
}
