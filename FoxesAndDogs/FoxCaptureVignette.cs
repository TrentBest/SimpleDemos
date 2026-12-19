namespace FoxesAndDogs;

public enum FoxCaptureBeat
{
    DogReachesIntoCloud,
    DustCloudScuffle,
    CartoonReveal,
    DogReleasesFox,
    TombstoneManifests,
    AngelFoxAscends,
    Complete
}

/// <summary>Deterministic presentation values for one instant of the optional capture vignette.</summary>
public readonly record struct FoxCaptureFrame(
    FoxCaptureBeat Beat,
    float DogForelimbReach,
    float DustCloudShake,
    bool FoxVisible,
    bool FoxHasCartoonXEyes,
    float TombstoneProgress,
    float AngelRiseProgress);

/// <summary>
/// Evaluates a fixed-duration, replayable slapstick vignette independently of the baseline habitat.
/// It does not wake sleeping dogs, move agents, resolve contact, or assert a physical capture.
/// </summary>
public sealed class FoxCaptureVignette
{
    public static readonly TimeSpan ReachDuration = TimeSpan.FromSeconds(1.2);
    public static readonly TimeSpan ScuffleDuration = TimeSpan.FromSeconds(3.0);
    public static readonly TimeSpan RevealDuration = TimeSpan.FromSeconds(1.0);
    public static readonly TimeSpan ReleaseDuration = TimeSpan.FromSeconds(0.6);
    public static readonly TimeSpan TombstoneDuration = TimeSpan.FromSeconds(0.7);
    public static readonly TimeSpan AngelDuration = TimeSpan.FromSeconds(3.5);

    public static readonly TimeSpan Duration =
        ReachDuration + ScuffleDuration + RevealDuration +
        ReleaseDuration + TombstoneDuration + AngelDuration;

    public FoxCaptureFrame Evaluate(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(elapsed), "Elapsed time cannot be negative.");

        double t = Math.Min(elapsed.TotalSeconds, Duration.TotalSeconds);
        double reachEnd = ReachDuration.TotalSeconds;
        double scuffleEnd = reachEnd + ScuffleDuration.TotalSeconds;
        double revealEnd = scuffleEnd + RevealDuration.TotalSeconds;
        double releaseEnd = revealEnd + ReleaseDuration.TotalSeconds;
        double tombstoneEnd = releaseEnd + TombstoneDuration.TotalSeconds;

        if (t < reachEnd)
        {
            float p = Unit(t / reachEnd);
            return new(FoxCaptureBeat.DogReachesIntoCloud, p, 0f, false, false, 0f, 0f);
        }

        if (t < scuffleEnd)
        {
            float p = Unit((t - reachEnd) / ScuffleDuration.TotalSeconds);
            float shake = 0.35f + 0.65f * MathF.Abs(MathF.Sin(p * MathF.Tau * 5f));
            return new(FoxCaptureBeat.DustCloudScuffle, 1f, shake, false, false, 0f, 0f);
        }

        if (t < revealEnd)
        {
            float p = Unit((t - scuffleEnd) / RevealDuration.TotalSeconds);
            return new(FoxCaptureBeat.CartoonReveal, 1f - p, 0f, true, true, 0f, 0f);
        }

        if (t < releaseEnd)
            return new(FoxCaptureBeat.DogReleasesFox, 0f, 0f, true, true, 0f, 0f);

        if (t < tombstoneEnd)
        {
            float p = Unit((t - releaseEnd) / TombstoneDuration.TotalSeconds);
            return new(FoxCaptureBeat.TombstoneManifests, 0f, 0f, true, true, SmoothStep(p), 0f);
        }

        float angel = Unit((t - tombstoneEnd) / AngelDuration.TotalSeconds);
        return new(
            angel >= 1f ? FoxCaptureBeat.Complete : FoxCaptureBeat.AngelFoxAscends,
            0f, 0f, true, true, 1f, SmoothStep(angel));
    }

    private static float Unit(double value) => (float)Math.Clamp(value, 0d, 1d);
    private static float SmoothStep(float value) => value * value * (3f - 2f * value);
}
