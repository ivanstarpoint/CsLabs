
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using NUnit.Framework;

namespace SaveManager.Tests
{
    [TestFixture]
    public class SaveManagerTests
    {
        private string _testDirectory = "";
        private string _savesDirectory = "";
        private string _backupsDirectory = "";
        private string _indexPath = "";

        private List<global::SaveEntry> _entries = new List<global::SaveEntry>();
        private global::SaveEntry _entry = new global::SaveEntry();

        [SetUp]
        public void Setup()
        {
            _testDirectory = Path.Combine(
                Path.GetTempPath(), Guid.NewGuid().ToString());

            _savesDirectory = Path.Combine(_testDirectory, "saves");
            _backupsDirectory = Path.Combine(_testDirectory, "backups");
            _indexPath = Path.Combine(_testDirectory, "index.json");

            Directory.CreateDirectory(_savesDirectory);
            Directory.CreateDirectory(_backupsDirectory);

            _entry = new global::SaveEntry
            {
                Name = "slot-01",
                FileName = "save-01.json",
                UpdatedAt = DateTime.ParseExact(
                    "2026-04-18T10:15:00",
                    "yyyy-MM-dd'T'HH:mm:ss",
                    CultureInfo.InvariantCulture)
            };

            _entries = new List<global::SaveEntry> { _entry };

            File.WriteAllText(_indexPath,
                @"[
                    {
                        ""name"": ""slot-01"",
                        ""file"": ""save-01.json"",
                        ""updatedAt"": ""2026-04-18T10:15:00""
                    }
                ]");

            File.WriteAllText(
                Path.Combine(_savesDirectory, "save-01.json"),
                @"{
                    ""character"": ""Mira"",
                    ""map"": ""Ashen Coast"",
                    ""position"": {
                        ""x"": 128,
                        ""y"": 47
                    },
                    ""health"": 76,
                    ""inventory"": [""iron sword""]
                }");
        }

        [TearDown]
        public void Cleanup()
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }

        [Test]
        public void LoadIndex_ReadsSaveEntry()
        {
            List<global::SaveEntry>? result =
                global::Program.LoadIndex(_indexPath);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Count, Is.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("slot-01"));
        }

        [Test]
        public void FindByName_IsCaseInsensitive()
        {
            global::SaveEntry? result =
                global::Program.FindByName(_entries, "SLOT-01");

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("slot-01"));
        }

        [Test]
        public void FindByName_ReturnsNullWhenSaveDoesNotExist()
        {
            global::SaveEntry? result =
                global::Program.FindByName(_entries, "unknown");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void LoadSave_ReadsCharacterAndWorldData()
        {
            global::SaveData? result =
                global::Program.LoadSave(_savesDirectory, _entry);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Character, Is.EqualTo("Mira"));
            Assert.That(result.Map, Is.EqualTo("Ashen Coast"));
            Assert.That(result.Position.X, Is.EqualTo(128));
            Assert.That(result.Position.Y, Is.EqualTo(47));
            Assert.That(result.Health, Is.EqualTo(76));
        }

        [Test]
        public void SaveGame_WritesEditedDataThatCanBeLoadedAgain()
        {
            global::SaveData save = new global::SaveData
            {
                Character = "Mira",
                Map = "New Island",
                Position = new global::Position { X = 10, Y = 20 },
                Health = 90,
                Inventory = new List<string> { "magic sword" }
            };

            global::Program.SaveGame(_savesDirectory, _entry, save);

            global::SaveData? result =
                global::Program.LoadSave(_savesDirectory, _entry);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Map, Is.EqualTo("New Island"));
            Assert.That(result.Health, Is.EqualTo(90));
            Assert.That(result.Position.X, Is.EqualTo(10));
        }

        [Test]
        public void SaveIndex_WritesEntriesThatCanBeLoadedAgain()
        {
            global::Program.SaveIndex(_indexPath, _entries);

            List<global::SaveEntry>? result =
                global::Program.LoadIndex(_indexPath);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Count, Is.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("slot-01"));
            Assert.That(result[0].FileName, Is.EqualTo("save-01.json"));
        }

        [Test]
        public void CreateBackup_CopiesSaveFile()
        {
            string savePath = Path.Combine(
                _savesDirectory, _entry.FileName);

            string backupPath = Path.Combine(
                _backupsDirectory, _entry.FileName);

            global::Program.CreateBackup(
                _savesDirectory, _backupsDirectory, _entry);

            Assert.That(File.Exists(backupPath), Is.True);
            Assert.That(
                File.ReadAllText(backupPath),
                Is.EqualTo(File.ReadAllText(savePath)));
        }

        [Test]
        public void RestoreBackup_ReplacesCurrentSaveWithBackup()
        {
            string savePath = Path.Combine(
                _savesDirectory, _entry.FileName);

            string backupPath = Path.Combine(
                _backupsDirectory, _entry.FileName);

            string backupContent = "{ \"character\": \"Backup Hero\" }";

            File.WriteAllText(backupPath, backupContent);
            File.WriteAllText(savePath, "{ \"character\": \"Changed Hero\" }");

            global::Program.RestoreBackup(
                _savesDirectory, _backupsDirectory, _entry);

            Assert.That(
                File.ReadAllText(savePath),
                Is.EqualTo(backupContent));
        }

        [Test]
        public void DeleteSave_RemovesFileAndIndexEntry()
        {
            string savePath = Path.Combine(
                _savesDirectory, _entry.FileName);

            global::Program.DeleteSave(
                _savesDirectory, _entry, _entries, _indexPath);

            Assert.That(File.Exists(savePath), Is.False);
            Assert.That(_entries.Count, Is.EqualTo(0));

            List<global::SaveEntry>? result =
                global::Program.LoadIndex(_indexPath);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Count, Is.EqualTo(0));
        }
    }
}
