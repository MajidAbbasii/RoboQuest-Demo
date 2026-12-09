namespace RoboQuest.Core.Domain
{
    public enum EpisodeState
    {
        Draft,
        ReadyForValidation,
        Rejected,
        Validated,
        Executing,
        PausedForHumanRepair,
        Revalidating,
        Completed,
        Aborted
    }

    public sealed class EpisodeLifecycle
    {
        public EpisodeState State { get; private set; } = EpisodeState.Draft;

        public bool TryTransition(EpisodeState next)
        {
            if (!IsAllowed(State, next))
                return false;

            State = next;
            return true;
        }

        private static bool IsAllowed(EpisodeState current, EpisodeState next)
        {
            if (next == EpisodeState.Aborted && current != EpisodeState.Completed && current != EpisodeState.Aborted)
                return true;

            switch (current)
            {
                case EpisodeState.Draft:
                    return next == EpisodeState.ReadyForValidation;
                case EpisodeState.ReadyForValidation:
                    return next == EpisodeState.Rejected || next == EpisodeState.Validated;
                case EpisodeState.Rejected:
                    return next == EpisodeState.Draft || next == EpisodeState.ReadyForValidation || next == EpisodeState.Revalidating;
                case EpisodeState.Validated:
                    return next == EpisodeState.Executing;
                case EpisodeState.Executing:
                    return next == EpisodeState.PausedForHumanRepair || next == EpisodeState.Completed;
                case EpisodeState.PausedForHumanRepair:
                    return next == EpisodeState.Revalidating;
                case EpisodeState.Revalidating:
                    return next == EpisodeState.Rejected || next == EpisodeState.Validated;
                default:
                    return false;
            }
        }
    }
}
