using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using PUXTask.Classes;
using System.Collections.Generic;
using System.Linq;

namespace PUXTask.Tests
{
    [TestClass]
    public class UnitTest1
    {
        readonly static string logFile = @"C:\Temp\PUXTask.test.debug";

        public static void MyDebug(string message)
        {
            message = message + Environment.NewLine;

            if (File.Exists(logFile))
                File.AppendAllText(logFile, message);
            else
                File.WriteAllText(logFile, message);
        }

        private string testDir = "TestFolder123";
        [TestInitialize]
        public void Init()
        {
            if (Directory.Exists(testDir)) Directory.Delete(testDir, true);
            Directory.CreateDirectory(testDir);
        }

        [TestMethod]
        public void Test_InicialFolderScan()
        {
            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "hello");
            var fs = new FolderScan();
            var folder = fs.InicialFolderScan(testDir);
            Assert.AreEqual(1, folder.MyFiles.Count);
        }

        [TestMethod]
        public void Test_ChangesFolderScan_NewFile()
        {
            var fs = new FolderScan();
            var folder = fs.InicialFolderScan(testDir);

            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "hello");

            List<MyFileInfo> newFiles, changedFiles, deletedFiles;
            folder = fs.ChangesFolderScan(folder, out newFiles, out changedFiles, out deletedFiles);

            Assert.AreEqual(1, newFiles.Count);
            Assert.AreEqual(0, changedFiles.Count);
            Assert.AreEqual(0, deletedFiles.Count);
            Assert.AreEqual(1, folder.MyFiles.Count);
        }

        [TestMethod]
        public void Test_ChangesFolderScan_ChangedFile()
        {
            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "hello");
            var fs = new FolderScan();
            var folder = fs.InicialFolderScan(testDir);

            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "hello world");

            List<MyFileInfo> newFiles, changedFiles, deletedFiles;
            folder = fs.ChangesFolderScan(folder, out newFiles, out changedFiles, out deletedFiles);

            Assert.AreEqual(0, newFiles.Count);
            Assert.AreEqual(1, changedFiles.Count);
            Assert.AreEqual(0, deletedFiles.Count);
            Assert.AreEqual(2, folder.MyFiles[0].Version);
        }

        [TestMethod]
        public void Test_ChangesFolderScan_DeletedFile()
        {
            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "hello");
            var fs = new FolderScan();
            var folder = fs.InicialFolderScan(testDir);

            File.Delete(Path.Combine(testDir, "file1.txt"));

            List<MyFileInfo> newFiles, changedFiles, deletedFiles;
            folder = fs.ChangesFolderScan(folder, out newFiles, out changedFiles, out deletedFiles);

            Assert.AreEqual(0, newFiles.Count);
            Assert.AreEqual(0, changedFiles.Count);
            Assert.AreEqual(1, deletedFiles.Count);
            Assert.IsTrue(folder.MyFiles[0].Deleted);
        }

        [TestMethod]
        public void Test_ChangesFolderScan_ResurrectDeletedFile()
        {
            var testDir2 = "TestFolderResurrect";
            if (Directory.Exists(testDir2)) Directory.Delete(testDir2, true);
            Directory.CreateDirectory(testDir2);

            File.WriteAllText(Path.Combine(testDir2, "file1.txt"), "hello");
            var fs = new FolderScan();
            var folder = fs.InicialFolderScan(testDir2);

            File.Delete(Path.Combine(testDir2, "file1.txt"));
            List<MyFileInfo> newFiles, changedFiles, deletedFiles;
            folder = fs.ChangesFolderScan(folder, out newFiles, out changedFiles, out deletedFiles);

            Assert.AreEqual(1, deletedFiles.Count);
            Assert.IsTrue(folder.MyFiles[0].Deleted);

            File.WriteAllText(Path.Combine(testDir2, "file1.txt"), "hello world");
            folder = fs.ChangesFolderScan(folder, out newFiles, out changedFiles, out deletedFiles);

            Assert.IsFalse(folder.MyFiles[0].Deleted, "Resurrected file should no longer be marked deleted");
            Assert.AreEqual(0, deletedFiles.Count);
            Assert.AreEqual(1, changedFiles.Count, "Resurrected file should be detected as changed");
        }

        [TestMethod]
        public void Test_ChangesFolderScan_ChangedFile_SameLength()
        {
            var testDir3 = "TestFolderSameLength";
            if (Directory.Exists(testDir3)) Directory.Delete(testDir3, true);
            Directory.CreateDirectory(testDir3);

            File.WriteAllText(Path.Combine(testDir3, "file1.txt"), "hello");
            var fs = new FolderScan();
            var folder = fs.InicialFolderScan(testDir3);

            // Change file content but keep the same length
            System.Threading.Thread.Sleep(1000); // wait a bit so LastWriteTime is different
            File.WriteAllText(Path.Combine(testDir3, "file1.txt"), "world");

            List<MyFileInfo> newFiles, changedFiles, deletedFiles;
            folder = fs.ChangesFolderScan(folder, out newFiles, out changedFiles, out deletedFiles);

            Assert.AreEqual(1, changedFiles.Count, "File should be detected as changed even if length is the same.");
        }
    }
}
