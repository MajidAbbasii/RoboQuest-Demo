#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace RoboQuest.Core.Domain
{
    /// <summary>A point-in-time robot state supplied by a simulator adapter; absent fields remain absent.</summary>
    public sealed class RobotStateSnapshot
    {
        public string RobotProfileId { get; }
        public string CoordinateFrame { get; }
        public double? SimulationTimeSeconds { get; }
        public IReadOnlyDictionary<string, double> JointPositionsRadians { get; }
        public Position3? TcpPositionMetres { get; }
        public string? GripperState { get; }
        public string? ActiveActionId { get; }

        public RobotStateSnapshot(
            string robotProfileId,
            string coordinateFrame,
            double? simulationTimeSeconds = null,
            IReadOnlyDictionary<string, double>? jointPositionsRadians = null,
            Position3? tcpPositionMetres = null,
            string? gripperState = null,
            string? activeActionId = null)
        {
            if (string.IsNullOrWhiteSpace(robotProfileId))
                throw new ArgumentException("Robot profile ID is required.", nameof(robotProfileId));
            if (string.IsNullOrWhiteSpace(coordinateFrame))
                throw new ArgumentException("Coordinate frame is required.", nameof(coordinateFrame));
            if (simulationTimeSeconds.HasValue && !IsFiniteNonNegative(simulationTimeSeconds.Value))
                throw new ArgumentOutOfRangeException(nameof(simulationTimeSeconds));
            if (tcpPositionMetres.HasValue && !tcpPositionMetres.Value.IsFinite)
                throw new ArgumentException("TCP position must contain finite metre coordinates.", nameof(tcpPositionMetres));

            RobotProfileId = robotProfileId;
            CoordinateFrame = coordinateFrame;
            SimulationTimeSeconds = simulationTimeSeconds;
            TcpPositionMetres = tcpPositionMetres;
            GripperState = string.IsNullOrWhiteSpace(gripperState) ? null : gripperState;
            ActiveActionId = string.IsNullOrWhiteSpace(activeActionId) ? null : activeActionId;

            var joints = new SortedDictionary<string, double>(StringComparer.Ordinal);
            if (jointPositionsRadians != null)
            {
                foreach (var pair in jointPositionsRadians)
                {
                    if (string.IsNullOrWhiteSpace(pair.Key) || double.IsNaN(pair.Value) || double.IsInfinity(pair.Value))
                        throw new ArgumentException("Joint names must be non-empty and joint positions must be finite radians.", nameof(jointPositionsRadians));
                    joints.Add(pair.Key, pair.Value);
                }
            }
            JointPositionsRadians = new ReadOnlyDictionary<string, double>(joints);
        }

        private static bool IsFiniteNonNegative(double value)
            => !double.IsNaN(value) && !double.IsInfinity(value) && value >= 0;
    }
}
