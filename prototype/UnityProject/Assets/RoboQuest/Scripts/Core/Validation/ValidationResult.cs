#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using RoboQuest.Core.Domain;

namespace RoboQuest.Core.Validation
{
    public sealed class ValidationResult
    {
        public bool Accepted { get; }
        public string ReasonCode { get; }
        public string Message { get; }
        public string Stage { get; }
        public string Severity { get; }
        public bool Retryable { get; }
        public string CheckId { get; }
        public string Expected { get; }
        public string Observed { get; }
        public IReadOnlyDictionary<string, string> Evidence { get; }
        public RobotStateSnapshot? RobotStateSnapshot { get; }

        private ValidationResult(
            bool accepted,
            string reasonCode,
            string message,
            string stage,
            string severity,
            bool retryable,
            string checkId,
            string expected,
            string observed,
            IReadOnlyDictionary<string, string>? evidence,
            RobotStateSnapshot? robotStateSnapshot)
        {
            if (string.IsNullOrWhiteSpace(stage) || string.IsNullOrWhiteSpace(checkId))
                throw new ArgumentException("Validation stage and check ID are required.");
            if (severity != "info" && severity != "warning" && severity != "error" && severity != "critical")
                throw new ArgumentException("Validation severity must be info, warning, error or critical.", nameof(severity));

            Accepted = accepted;
            ReasonCode = reasonCode ?? string.Empty;
            Message = message ?? string.Empty;
            Stage = stage ?? string.Empty;
            Severity = severity ?? string.Empty;
            Retryable = retryable;
            CheckId = checkId ?? string.Empty;
            Expected = expected ?? string.Empty;
            Observed = observed ?? string.Empty;
            RobotStateSnapshot = robotStateSnapshot;

            var copy = new SortedDictionary<string, string>(StringComparer.Ordinal);
            if (evidence != null)
            {
                foreach (var pair in evidence)
                {
                    if (string.IsNullOrWhiteSpace(pair.Key) || pair.Value == null)
                        throw new ArgumentException("Evidence keys must be non-empty and values cannot be null.", nameof(evidence));
                    copy.Add(pair.Key, pair.Value);
                }
            }
            Evidence = new ReadOnlyDictionary<string, string>(copy);
        }

        public static ValidationResult Pass(string message = "Plan accepted.", string checkId = "pnp.plan.accepted")
        {
            return new ValidationResult(true, string.Empty, message, "plan_validation", "info", false,
                checkId, "all_required_checks_pass", "accepted", null, null);
        }

        public static ValidationResult Reject(
            string reasonCode,
            string message,
            string stage = "plan_validation",
            string severity = "error",
            bool retryable = false,
            string checkId = "validation.generic.failure",
            string expected = "",
            string observed = "",
            IReadOnlyDictionary<string, string>? evidence = null,
            RobotStateSnapshot? robotStateSnapshot = null)
        {
            return new ValidationResult(false, reasonCode, message, stage, severity, retryable,
                checkId, expected, observed, evidence, robotStateSnapshot);
        }
    }
}
