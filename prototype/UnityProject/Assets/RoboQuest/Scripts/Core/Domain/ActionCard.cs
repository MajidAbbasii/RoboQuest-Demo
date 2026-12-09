using System;

namespace RoboQuest.Core.Domain
{
    public enum ActionType
    {
        Approach,
        Grasp,
        Lift,
        Transfer,
        Lower,
        Release
    }

    public sealed class ActionCard
    {
        public string ActionId { get; }
        public ActionType Type { get; }
        public string ObjectInstanceId { get; }
        public string TargetId { get; }
        public Position3? Pose { get; }
        public string PoseFrame { get; }
        public int PlanRevision { get; }

        public ActionCard(
            string actionId,
            ActionType type,
            string objectInstanceId,
            string targetId,
            Position3? pose,
            int planRevision,
            string poseFrame)
        {
            ActionId = actionId ?? string.Empty;
            Type = type;
            ObjectInstanceId = objectInstanceId ?? string.Empty;
            TargetId = targetId ?? string.Empty;
            Pose = pose;
            PlanRevision = planRevision;
            PoseFrame = string.IsNullOrWhiteSpace(poseFrame) ? string.Empty : poseFrame;
        }
    }

    public sealed class ActionPlan
    {
        public string EpisodeId { get; }
        public int Revision { get; }
        private readonly ActionCard[] _actions;
        public ActionCard[] Actions => (ActionCard[])_actions.Clone();

        public ActionPlan(string episodeId, int revision, ActionCard[] actions)
        {
            EpisodeId = episodeId ?? string.Empty;
            Revision = revision;
            _actions = actions == null ? Array.Empty<ActionCard>() : (ActionCard[])actions.Clone();
        }
    }
}
