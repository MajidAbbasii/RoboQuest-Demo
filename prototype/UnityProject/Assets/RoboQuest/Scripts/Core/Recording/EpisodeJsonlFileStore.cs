#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using RoboQuest.Core.Domain;

namespace RoboQuest.Core.Recording
{
    /// <summary>Persists a validated episode event snapshot as UTF-8 JSONL without a BOM.</summary>
    /// <remarks>
    /// The recorder remains the source of truth in memory. Each save rewrites the complete
    /// append-only event history to a temporary file and then replaces the previous snapshot,
    /// so a failed serialization/write cannot leave a half-written events.jsonl file.
    /// </remarks>
    public sealed class EpisodeJsonlFileStore
    {
        private static readonly object FileWriteLock = new object();
        private static readonly UTF8Encoding Utf8WithoutBom = new UTF8Encoding(false);

        private readonly string _rootDirectory;
        private readonly EpisodeJsonlExporter _exporter;

        public EpisodeJsonlFileStore(string rootDirectory, EpisodeJsonlExporter? exporter = null)
        {
            if (string.IsNullOrWhiteSpace(rootDirectory))
                throw new ArgumentException("A storage root directory is required.", nameof(rootDirectory));

            _rootDirectory = Path.GetFullPath(rootDirectory);
            _exporter = exporter ?? new EpisodeJsonlExporter();
        }

        public string SaveSnapshot(string episodeId, IReadOnlyList<EpisodeEvent> events)
        {
            ValidateEpisodeId(episodeId);
            var jsonl = _exporter.Export(episodeId, events);
            var episodeDirectory = Path.Combine(_rootDirectory, "episodes", episodeId);
            var destinationPath = Path.Combine(episodeDirectory, "events.jsonl");
            var temporaryPath = Path.Combine(episodeDirectory, "events.jsonl." + Guid.NewGuid().ToString("N") + ".tmp");
            var backupPath = Path.Combine(episodeDirectory, "events.jsonl." + Guid.NewGuid().ToString("N") + ".bak");

            lock (FileWriteLock)
            {
                Directory.CreateDirectory(episodeDirectory);
                try
                {
                    var contents = Utf8WithoutBom.GetBytes(jsonl + "\n");
                    using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        stream.Write(contents, 0, contents.Length);
                        stream.Flush(true);
                    }

                    if (File.Exists(destinationPath))
                    {
                        File.Move(destinationPath, backupPath);
                        try
                        {
                            File.Move(temporaryPath, destinationPath);
                        }
                        catch
                        {
                            if (!File.Exists(destinationPath) && File.Exists(backupPath))
                                File.Move(backupPath, destinationPath);
                            throw;
                        }

                        if (File.Exists(backupPath))
                        {
                            try { File.Delete(backupPath); }
                            catch (IOException) { /* The new snapshot is committed; a stale backup is recoverable. */ }
                            catch (UnauthorizedAccessException) { /* Do not report a committed save as failed. */ }
                        }
                    }
                    else
                    {
                        File.Move(temporaryPath, destinationPath);
                    }
                }
                finally
                {
                    if (File.Exists(temporaryPath))
                    {
                        try { File.Delete(temporaryPath); }
                        catch (IOException) { /* Best-effort cleanup; the committed snapshot remains valid. */ }
                        catch (UnauthorizedAccessException) { /* Best-effort cleanup; the committed snapshot remains valid. */ }
                    }
                }
            }

            return destinationPath;
        }

        public string GetEventsFilePath(string episodeId)
        {
            ValidateEpisodeId(episodeId);
            return Path.Combine(_rootDirectory, "episodes", episodeId, "events.jsonl");
        }

        private static void ValidateEpisodeId(string episodeId)
        {
            if (string.IsNullOrWhiteSpace(episodeId))
                throw new ArgumentException("Episode ID is required.", nameof(episodeId));
            if (episodeId == "." || episodeId == ".." || episodeId[0] == '.')
                throw new ArgumentException("Episode ID is not a safe path segment.", nameof(episodeId));

            for (var index = 0; index < episodeId.Length; index++)
            {
                var character = episodeId[index];
                var allowed = (character >= 'a' && character <= 'z') ||
                              (character >= 'A' && character <= 'Z') ||
                              (character >= '0' && character <= '9') ||
                              character == '-' || character == '_' || character == '.';
                if (!allowed)
                    throw new ArgumentException("Episode ID may contain only ASCII letters, digits, dot, underscore and hyphen.", nameof(episodeId));
            }
        }
    }
}
