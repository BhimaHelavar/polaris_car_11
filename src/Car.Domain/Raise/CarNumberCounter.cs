namespace Car.Domain.Raise;

/// <summary>A single row (Id = 1) that holds the last CAR number handed out, so CAR-0001, CAR-0002 never repeat.</summary>
public sealed class CarNumberCounter
{
    public int Id { get; init; }

    public int LastNumber { get; set; }
}
