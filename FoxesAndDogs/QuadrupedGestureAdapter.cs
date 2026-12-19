using System.Collections.ObjectModel;
using System.Numerics;
using TheSingularityWorkshop.Gestures;

namespace FoxesAndDogs;

/// <summary>
/// A consumer-defined quadruped rig part. The enum is a mapping vocabulary, not a required universal skeleton.
/// A particular fox or dog rig may map only the channels it actually supports.
/// </summary>
public enum QuadrupedRigPart
{
    Root,
    Spine,
    Head,
    Tail,
    FrontLeftUpperLeg,
    FrontLeftLowerLeg,
    FrontRightUpperLeg,
    FrontRightLowerLeg,
    RearLeftUpperLeg,
    RearLeftLowerLeg,
    RearRightUpperLeg,
    RearRightLowerLeg
}

/// <summary>Maps named, engine-neutral Gesture transform channels onto one concrete quadruped rig topology.</summary>
public sealed class QuadrupedRigMap
{
    private readonly IReadOnlyDictionary<string, QuadrupedRigPart> _channels;

    public QuadrupedRigMap(IEnumerable<KeyValuePair<string, QuadrupedRigPart>> channels)
    {
        ArgumentNullException.ThrowIfNull(channels);
        var mapped = new Dictionary<string, QuadrupedRigPart>(StringComparer.Ordinal);
        var usedParts = new HashSet<QuadrupedRigPart>();

        foreach (var (channel, part) in channels)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(channel);
            if (!Enum.IsDefined(part))
                throw new ArgumentOutOfRangeException(nameof(channels), $"Unknown quadruped rig part: {part}.");
            if (!mapped.TryAdd(channel, part))
                throw new ArgumentException($"Gesture channel '{channel}' is mapped more than once.", nameof(channels));
            if (!usedParts.Add(part))
                throw new ArgumentException($"Quadruped rig part '{part}' has more than one source channel.", nameof(channels));
        }

        if (mapped.Count == 0)
            throw new ArgumentException("A quadruped rig map must declare at least one supported channel.", nameof(channels));

        _channels = new ReadOnlyDictionary<string, QuadrupedRigPart>(mapped);
    }

    public IReadOnlyDictionary<string, QuadrupedRigPart> Channels => _channels;
}

/// <summary>Consumer-side quadruped pose projection; it is presentation data, not physical world state.</summary>
public sealed class QuadrupedPoseProjection
{
    internal QuadrupedPoseProjection(
        double normalizedProgress,
        bool isComplete,
        Vector3 rootOffset,
        IDictionary<QuadrupedRigPart, PoseTransform> localTransforms)
    {
        NormalizedProgress = normalizedProgress;
        IsComplete = isComplete;
        RootOffset = rootOffset;
        LocalTransforms = new ReadOnlyDictionary<QuadrupedRigPart, PoseTransform>(
            new Dictionary<QuadrupedRigPart, PoseTransform>(localTransforms));
    }

    public double NormalizedProgress { get; }
    public bool IsComplete { get; }
    public Vector3 RootOffset { get; }
    public IReadOnlyDictionary<QuadrupedRigPart, PoseTransform> LocalTransforms { get; }
}

/// <summary>Maps the reusable Gestures evaluated named-transform output onto a consumer-owned quadruped rig map.</summary>
public static class QuadrupedGestureAdapter
{
    public static QuadrupedPoseProjection Project(EvaluatedPose pose, QuadrupedRigMap rig)
    {
        ArgumentNullException.ThrowIfNull(pose);
        ArgumentNullException.ThrowIfNull(rig);

        var mapped = new Dictionary<QuadrupedRigPart, PoseTransform>();
        foreach (var (channel, part) in rig.Channels)
        {
            if (!pose.LocalTransforms.TryGetValue(channel, out var transform))
                throw new InvalidOperationException(
                    $"Evaluated Gesture pose '{channel}' is required by the quadruped rig map but was not produced.");

            mapped.Add(part, transform);
        }

        return new QuadrupedPoseProjection(
            pose.NormalizedProgress, pose.IsComplete, pose.RootOffset, mapped);
    }
}
