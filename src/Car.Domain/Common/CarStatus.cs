namespace Car.Domain.Common;

/// <summary>The stages of a CAR. Workflow owns the rules for moving between them; every slice may read them.</summary>
public enum CarStatus
{
    Draft,
    Open,
    Containment,
    RootCauseAnalysis,
    CorrectiveAction,
    Verification,
    Closed,
    Cancelled,
}
