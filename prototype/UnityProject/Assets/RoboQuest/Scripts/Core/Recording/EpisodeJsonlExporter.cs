#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using RoboQuest.Core.Domain;

namespace RoboQuest.Core.Recording
{
    /// <summary>Produces a deterministic, one-event-per-line JSONL stream for one episode.</summary>
    public sealed class EpisodeJsonlExporter
    {
        public const string SchemaVersion = "0.3-draft";

        public string Export(string episodeId, IReadOnlyList<EpisodeEvent> events)
        {
            if (string.IsNullOrWhiteSpace(episodeId))
                throw new ArgumentException("Episode ID is required.", nameof(episodeId));
            if (events == null)
                throw new ArgumentNullException(nameof(events));
            if (events.Count == 0)
                throw new ArgumentException("At least one event is required for an episode export.", nameof(events));

            var output = new StringBuilder(events.Count * 160);
            for (var index = 0; index < events.Count; index++)
            {
                var item = events[index];
                if (item == null)
                    throw new ArgumentException("Event collection contains a null record.", nameof(events));
                if (!string.Equals(item.EpisodeId, episodeId, StringComparison.Ordinal))
                    throw new ArgumentException("All events must belong to the requested episode.", nameof(events));
                if (item.Sequence != index + 1L)
                    throw new ArgumentException("Event sequence must be contiguous, strictly increasing and start at 1.", nameof(events));
                if (string.IsNullOrWhiteSpace(item.EventType))
                    throw new ArgumentException("Every event must have an event type.", nameof(events));

                if (index > 0)
                    output.Append('\n');
                AppendEvent(output, item);
            }

            return output.ToString();
        }

        private static void AppendEvent(StringBuilder output, EpisodeEvent item)
        {
            output.Append("{\"schema_version\":");
            AppendString(output, SchemaVersion);
            output.Append(",\"event_id\":");
            AppendString(output, item.EpisodeId + ":event:" + item.Sequence.ToString(CultureInfo.InvariantCulture));
            output.Append(",\"episode_id\":");
            AppendString(output, item.EpisodeId);
            output.Append(",\"sequence_index\":");
            output.Append(item.Sequence.ToString(CultureInfo.InvariantCulture));
            output.Append(",\"event_type\":");
            AppendString(output, item.EventType);
            output.Append(",\"actor\":");
            AppendString(output, item.Actor);
            output.Append(",\"plan_revision\":");
            output.Append(item.PlanRevision.ToString(CultureInfo.InvariantCulture));
            output.Append(",\"simulation_time\":");
            if (item.SimulationTimeSeconds.HasValue)
                output.Append(item.SimulationTimeSeconds.Value.ToString("R", CultureInfo.InvariantCulture));
            else
                output.Append("null");
            output.Append(",\"source_component\":");
            AppendNullableString(output, item.SourceComponent);
            output.Append(",\"plan_ref\":");
            if (item.PlanId == null)
            {
                output.Append("null");
            }
            else
            {
                output.Append("{\"plan_id\":");
                AppendString(output, item.PlanId);
                output.Append(",\"revision\":");
                output.Append(item.PlanRevision.ToString(CultureInfo.InvariantCulture));
                output.Append('}');
            }
            output.Append(",\"action_ref\":");
            if (item.ActionId == null || item.ActionType == null)
            {
                output.Append("null");
            }
            else
            {
                output.Append("{\"action_id\":");
                AppendString(output, item.ActionId);
                output.Append(",\"action_type\":");
                AppendString(output, item.ActionType);
                output.Append('}');
            }
            output.Append(",\"entity_refs\":[");
            for (var index = 0; index < item.EntityRefs.Count; index++)
            {
                if (index > 0) output.Append(',');
                AppendString(output, item.EntityRefs[index]);
            }
            output.Append(']');
            output.Append(",\"evidence\":{");
            var evidenceIndex = 0;
            foreach (var pair in item.Evidence)
            {
                if (evidenceIndex++ > 0) output.Append(',');
                AppendString(output, pair.Key);
                output.Append(':');
                AppendString(output, pair.Value);
            }
            output.Append('}');
            output.Append(",\"validation\":");
            AppendValidation(output, item);
            output.Append(",\"robot_state_snapshot\":");
            AppendRobotStateSnapshot(output, item.RobotStateSnapshot);
            output.Append(",\"reason_code\":");
            AppendNullableString(output, string.IsNullOrEmpty(item.ReasonCode) ? null : item.ReasonCode);
            output.Append('}');
        }

        private static void AppendNullableString(StringBuilder output, string? value)
        {
            if (value == null) output.Append("null");
            else AppendString(output, value);
        }

        private static void AppendValidation(StringBuilder output, EpisodeEvent item)
        {
            if (item.ValidationReportId == null)
            {
                output.Append("null");
                return;
            }

            output.Append("{\"report_id\":");
            AppendString(output, item.ValidationReportId);
            output.Append(",\"stage\":");
            AppendNullableString(output, item.ValidationStage);
            output.Append(",\"severity\":");
            AppendNullableString(output, item.ValidationSeverity);
            output.Append(",\"retryable\":");
            output.Append(item.ValidationRetryable == true ? "true" : "false");
            output.Append(",\"check_id\":");
            AppendNullableString(output, item.ValidationCheckId);
            output.Append(",\"expected\":");
            AppendNullableString(output, item.ValidationExpected);
            output.Append(",\"observed\":");
            AppendNullableString(output, item.ValidationObserved);
            output.Append('}');
        }

        private static void AppendRobotStateSnapshot(StringBuilder output, RobotStateSnapshot? snapshot)
        {
            if (snapshot == null)
            {
                output.Append("null");
                return;
            }

            output.Append("{\"robot_profile_id\":");
            AppendString(output, snapshot.RobotProfileId);
            output.Append(",\"coordinate_frame\":");
            AppendString(output, snapshot.CoordinateFrame);
            output.Append(",\"simulation_time\":");
            if (snapshot.SimulationTimeSeconds.HasValue)
                output.Append(snapshot.SimulationTimeSeconds.Value.ToString("R", CultureInfo.InvariantCulture));
            else
                output.Append("null");
            output.Append(",\"joint_positions_rad\":{");
            var jointIndex = 0;
            foreach (var joint in snapshot.JointPositionsRadians)
            {
                if (jointIndex++ > 0) output.Append(',');
                AppendString(output, joint.Key);
                output.Append(':');
                output.Append(joint.Value.ToString("R", CultureInfo.InvariantCulture));
            }
            output.Append('}');
            output.Append(",\"tcp_position_m\":");
            if (snapshot.TcpPositionMetres.HasValue)
            {
                var position = snapshot.TcpPositionMetres.Value;
                output.Append("{\"x\":");
                output.Append(position.X.ToString("R", CultureInfo.InvariantCulture));
                output.Append(",\"y\":");
                output.Append(position.Y.ToString("R", CultureInfo.InvariantCulture));
                output.Append(",\"z\":");
                output.Append(position.Z.ToString("R", CultureInfo.InvariantCulture));
                output.Append('}');
            }
            else
            {
                output.Append("null");
            }
            output.Append(",\"gripper_state\":");
            AppendNullableString(output, snapshot.GripperState);
            output.Append(",\"active_action_id\":");
            AppendNullableString(output, snapshot.ActiveActionId);
            output.Append('}');
        }

        private static void AppendString(StringBuilder output, string value)
        {
            output.Append('"');
            for (var index = 0; index < value.Length; index++)
            {
                var character = value[index];
                switch (character)
                {
                    case '"': output.Append("\\\""); break;
                    case '\\': output.Append("\\\\"); break;
                    case '\b': output.Append("\\b"); break;
                    case '\f': output.Append("\\f"); break;
                    case '\n': output.Append("\\n"); break;
                    case '\r': output.Append("\\r"); break;
                    case '\t': output.Append("\\t"); break;
                    default:
                        if (character < 0x20)
                        {
                            output.Append("\\u");
                            output.Append(((int)character).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            output.Append(character);
                        }
                        break;
                }
            }
            output.Append('"');
        }
    }
}
