#nullable enable
using RoboQuest.Core.Domain;

namespace RoboQuest.Core.Validation
{
    public interface IReachabilityChecker
    {
        bool IsReachable(Position3 pickPosition, out string evidence);
    }

    /// <summary>Provides a read-only robot state snapshot at validation time.</summary>
    public interface IRobotStateSnapshotProvider
    {
        RoboQuest.Core.Domain.RobotStateSnapshot? CaptureSnapshot();
    }
}
