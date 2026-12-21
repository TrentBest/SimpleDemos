namespace FoxesAndDogs;

public enum FoxEncounterBeat
{
    Approach,
    Jump,
    Land,
    Depart
}

/// <summary>Deterministic presentation path for a fox that visibly clears a sleeping dog.</summary>
/// <remarks>The dog remains authoritative and stationary; this is a scripted fox trajectory, not a collision claim.</remarks>
public readonly record struct FoxEncounterFrame(
    FoxEncounterBeat Beat,
    float X,
    float Height,
    float NormalizedJumpProgress);

public static class FoxJumpEncounter
{
    public const long ApproachEndTick = 20;
    public const long JumpEndTick = 44;
    public const long DepartEndTick = 84;
    public const float JumpApex = 1.65f;

    public static FoxEncounterFrame Evaluate(long tick)
    {
        if (tick < 0)
            throw new ArgumentOutOfRangeException(nameof(tick));

        if (tick <= ApproachEndTick)
        {
            float p = tick / (float)ApproachEndTick;
            return new(FoxEncounterBeat.Approach, Lerp(-3.5f, -1.3f, p), 0f, 0f);
        }

        if (tick <= JumpEndTick)
        {
            float p = (tick - ApproachEndTick) / (float)(JumpEndTick - ApproachEndTick);
            float height = MathF.Sin(p * MathF.PI) * JumpApex;
            // Sin(pi) is a tiny negative float on some runtimes; land exactly on the ground plane.
            if (MathF.Abs(height) < 0.000001f)
                height = 0f;
            return new(FoxEncounterBeat.Jump, Lerp(-1.3f, 1.5f, p), height, p);
        }

        if (tick <= DepartEndTick)
        {
            float p = (tick - JumpEndTick) / (float)(DepartEndTick - JumpEndTick);
            return new(FoxEncounterBeat.Land, Lerp(1.5f, 2.1f, p), 0f, 1f);
        }

        return new(FoxEncounterBeat.Depart, 2.1f + Math.Min(tick - DepartEndTick, 80) * 0.035f, 0f, 1f);
    }

    private static float Lerp(float from, float to, float amount) =>
        from + ((to - from) * Math.Clamp(amount, 0f, 1f));
}
