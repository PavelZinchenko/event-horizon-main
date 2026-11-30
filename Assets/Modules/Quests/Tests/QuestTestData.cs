using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using GameDatabase;
using GameDatabase.Storage;
using GameDiagnostics;

namespace Quests.Tests
{
    internal static class QuestTestData
    {
        // The built-in database from Assets/Modules/Database/Resources/Database.
        public static GameDatabase.Database LoadBuiltIn()
        {
            var database = new GameDatabase.Database(new FolderDatabaseStorage(BuiltInPath()), new NewtonJsonSerializer(), string.Empty);
            database.LoadDefault();
            return database;
        }

        // A database that holds only the given items. Each item is one JSON record; enums may use their names.
        public static GameDatabase.Database Load(params string[] items)
        {
            var database = new GameDatabase.Database(new MemoryStorage(items), new NewtonJsonSerializer(), string.Empty);
            database.LoadDefault();
            return database;
        }

        private static string BuiltInPath([CallerFilePath] string path = "") =>
            Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path), "..", "..", "Database", "Resources", "Database"));

        private sealed class MemoryStorage : IDataStorage
        {
            public MemoryStorage(string[] items) => _items = items;

            public string Name => "Test";
            public string Id => "test";
            public GameDatabase.Storage.Version Version => new(GameDatabase.Database.VersionMajor, GameDatabase.Database.VersionMinor);
            public bool IsEditable => false;

            public void UpdateItem(string name, string content) => throw new NotSupportedException();

            public void LoadContent(IContentLoader loader)
            {
                for (var i = 0; i < _items.Length; ++i)
                    loader.LoadJson("item" + i + ".json", _items[i]);
            }

            private readonly string[] _items;
        }
    }

    // Collects errors and exceptions logged through GameDiagnostics.Trace while it is installed.
    internal sealed class LogCapture : ILogger, IDisposable
    {
        public LogCapture()
        {
            _previous = Trace.Logger;
            Trace.Logger = this;
        }

        public List<string> Errors { get; } = new();

        public void Log(string message, object context = null) {}
        public void LogWarning(string message, object context = null) {}
        public void LogError(string message, object context = null) => Errors.Add(message);
        public void LogException(Exception e, object context = null) => Errors.Add(e.Message);

        public void Dispose() => Trace.Logger = _previous == Trace.DefaultLogger ? null : _previous;

        private readonly ILogger _previous;
    }
}
