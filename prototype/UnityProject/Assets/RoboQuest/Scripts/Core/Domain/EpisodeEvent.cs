#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace RoboQuest.Core.Domain
{
    /// <summary>An immutable, provenance-aware event in one episode's ordered trace.</summary>
    public sealed class EpisodeEvent
    {
        public long Sequence { get; }
        public string EpisodeId { get; }
        public string EventType { get; }
        public string Actor { get; }
        public string ReasonCode { get; }
        public int PlanRevision { get; }
        public double? SimulationTimeSeconds { get; }
        public string? SourceComponent { get; }
        public string? PlanId { get; }
        public string? ActionId { get; }
        public string? ActionType { get; }
        public string? ValidationReportId { get; }
        public string? ValidationStage { get; }
        public string? ValidationSeverity { get; }
        public bool? ValidationRetryable { get; }
        public string? ValidationCheckId { get; }
        public string? ValidationExpected { get; }
        public string? ValidationObserved { get; }
        public RobotStateSnapshot? RobotStateSnapshot { get; }
        public IReadOnlyList<string> EntityRefs { get; }
        public IReadOnlyDictionary<string, string> Evidence { get; }

        public EpisodeEvent(
            long sequence,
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
            if (simulationTimeSeconds.HasValue &&
                (double.IsNaN(simulationTimeSeconds.Value) || double.IsInfinity(simulationTimeSeconds.Value) || simulationTimeSeconds.Value < 0))
                throw new ArgumentOutOfRangeException(nameof(simulationTimeSeconds), "Simulation time must be a finite, non-negative number of seconds.");
            if (string.IsNullOrWhiteSpace(actionId) != string.IsNullOrWhiteSpace(actionType))
                throw new ArgumentException("Action ID and action type must either both be supplied or both be omitted.");
            var hasValidationReport = !string.IsNullOrWhiteSpace(validationReportId);
            var hasAnyValidationMetadata = hasValidationReport || !string.IsNullOrWhiteSpace(validationStage) ||
                !string.IsNullOrWhiteSpace(validationSeverity) || validationRetryable.HasValue ||
                !string.IsNullOrWhiteSpace(validationCheckId);
            var hasCompleteValidationMetadata = hasValidationReport && !string.IsNullOrWhiteSpace(validationStage) &&
                !string.IsNullOrWhiteSpace(validationSeverity) && validationRetryable.HasValue &&
                !string.IsNullOrWhiteSpace(validationCheckId);
            if (hasAnyValidationMetadata && !hasCompleteValidationMetadata)
                throw new ArgumentException("Validation report ID, stage, severity, retryability and check ID must be supplied together.");

            Sequence = sequence;
            EpisodeId = episodeId ?? string.Empty;
            EventType = eventType ?? string.Empty;
            Actor = actor ?? string.Empty;
            ReasonCode = reasonCode ?? string.Empty;
            PlanRevision = planRevision;
            SimulationTimeSeconds = simulationTimeSeconds;
            SourceComponent = EmptyToNull(sourceComponent);
            PlanId = EmptyToNull(planId);
            ActionId = EmptyToNull(actionId);
            ActionType = EmptyToNull(actionType);
            ValidationReportId = EmptyToNull(validationReportId);
            ValidationStage = EmptyToNull(validationStage);
            ValidationSeverity = EmptyToNull(validationSeverity);
            ValidationRetryable = validationRetryable;
            ValidationCheckId = EmptyToNull(validationCheckId);
            ValidationExpected = EmptyToNull(validationExpected);
            ValidationObserved = EmptyToNull(validationObserved);
            RobotStateSnapshot = robotStateSnapshot;

            var refsCopy = new List<string>();
            if (entityRefs != null)
            {
                foreach (var entityRef in entityRefs)
                {
                    if (string.IsNullOrWhiteSpace(entityRef))
                        throw new ArgumentException("Entity references cannot contain empty values.", nameof(entityRefs));
                    refsCopy.Add(entityRef);
                }
            }
            EntityRefs = refsCopy.AsReadOnly();

            var evidenceCopy = new SortedDictionary<string, string>(StringComparer.Ordinal);
            if (evidence != null)
            {
                foreach (var pair in evidence)
                {
                    if (string.IsNullOrWhiteSpace(pair.Key) || pair.Value == null)
                        throw new ArgumentException("Evidence keys must be non-empty and evidence values cannot be null.", nameof(evidence));
                    evidenceCopy.Add(pair.Key, pair.Value);
                }
            }
            Evidence = new ReadOnlyDictionary<string, string>(evidenceCopy);
        }

        private static string? EmptyToNull(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
