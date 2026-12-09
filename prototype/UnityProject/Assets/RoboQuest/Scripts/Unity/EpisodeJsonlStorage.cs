using System.Collections.Generic;
using System.IO;
using RoboQuest.Core.Domain;
using RoboQuest.Core.Recording;
using UnityEngine;

namespace RoboQuest.Unity
{
    /// <summary>Routes episode event snapshots to Unity's per-application persistent storage.</summary>
    public sealed class EpisodeJsonlStorage
    {
        private readonly EpisodeJsonlFileStore _fileStore;

        public EpisodeJsonlStorage()
        {
            var root = Path.Combine(Application.persistentDataPath, "RoboQuest");
            _fileStore = new EpisodeJsonlFileStore(root);
        }

        public string SaveSnapshot(string episodeId, IReadOnlyList<EpisodeEvent> events)
        {
            return _fileStore.SaveSnapshot(episodeId, events);
        }

        public EpisodeEventRecorder CreateRecorder(string episodeId)
        {
            return new EpisodeEventRecorder(episodeId, _fileStore);
        }

        public string GetEventsFilePath(string episodeId)
        {
            return _fileStore.GetEventsFilePath(episodeId);
        }
    }
}
