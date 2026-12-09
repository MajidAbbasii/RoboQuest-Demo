#nullable enable
using System;
using System.Collections.Generic;
using RoboQuest.Core.Domain;

namespace RoboQuest.Core.Recording
{
    public sealed class EpisodeEventRecorder
    {
        private readonly List<EpisodeEvent> _events = new List<EpisodeEvent>();
        private readonly string? _persistentEpisodeId;
        private readonly EpisodeJsonlFileStore? _fileStore;

        public EpisodeEventRecorder()
        {
        }

        public EpisodeEventRecorder(string persistentEpisodeId, EpisodeJsonlFileStore fileStore)
        {
            if (string.IsNullOrWhiteSpace(persistentEpisodeId))
                throw new ArgumentException("Persistent episode ID is required.", nameof(persistentEpisodeId));
            if (fileStore == null)
                throw new ArgumentNullException(nameof(fileStore));

            _persistentEpisodeId = persistentEpisodeId;
            _fileStore = fileStore;
        }

        public IReadOnlyList<EpisodeEvent> Events => _events.AsReadOnly();

        public EpisodeEvent Append(
            string episodeId,
            string eventType,
            string actor,
            string reasonCode,
            int planRevision,
            double? simulationTimeSeconds = null,
            string? sourceComponent = null,
            string? planId = null,
            string? actionId = null,
            string? actionType = null,
            IReadOnlyList<string>? entityRefs = null,
            IReadOnlyDictionary<string, string>? evidence = null,
            string? validationReportId = null,
            string? validationStage = null,
            string? validationSeverity = null,
            bool? validationRetryable = null,
            string? validationCheckId = null,
            string? validationExpected = null,
            string? validationObserved = null,
            RobotStateSnapshot? robotStateSnapshot = null)
        {
            if (string.IsNullOrWhiteSpace(episodeId))
                throw new ArgumentException("Episode ID is required.", nameof(episodeId));
            if (string.IsNullOrWhiteSpace(eventType))
                throw new ArgumentException("Event type is required.", nameof(eventType));
            if (_fileStore != null && !string.Equals(episodeId, _persistentEpisodeId, StringComparison.Ordinal))
                throw new ArgumentException("Event episode ID does not match this recorder's persistent episode.", nameof(episodeId));

            var item = new EpisodeEvent(
                _events.Count + 1L, episodeId, eventType, actor, reasonCode, planRevision,
                simulationTimeSeconds, sourceComponent, planId, actionId, actionType, entityRefs, evidence,
                validationReportId, validationStage, validationSeverity, validationRetryable,
                validationCheckId, validationExpected, validationObserved, robotStateSnapshot);
            _events.Add(item);
            if (_fileStore != null)
            {
                try
                {
                    _fileStore.SaveSnapshot(_persistentEpisodeId!, _events);
                }
                catch
                {
                    _events.RemoveAt(_events.Count - 1);
                    throw;
                }
            }
            return item;
        }
    }
}
