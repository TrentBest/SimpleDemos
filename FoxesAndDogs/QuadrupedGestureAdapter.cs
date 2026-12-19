using System.Collections.ObjectModel;
using System.Numerics;
using TheSingularityWorkshop.Gestures;

namespace FoxesAndDogs;

/// <summary>
/// Consumer-owned mapping from a Gesture's named transform channels to one concrete quadruped asset's
/// local rig-node names. Neither side is forced into a universal skeleton vocabulary.
/// </summary>
public sealed class QuadrupedRigMap
{
    private readonly IReadOnlyDictionary<string, string> _channels;

    public QuadrupedRigMap(IEnumerable<KeyValuePair<string, string>> channels)
    {
        ArgumentNullException.ThrowIfNull(channels);
        var mapped = new Dictionary<string, string>(StringComparer.Ordinal);
        var targetNodes = new HashSet<string>(StringComparer.Ordinal);

        foreach (var (gestureChannel, rigNode) in channels)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(gestureChannel);
            ArgumentException.ThrowIfNullOrWhiteSpace(rigNode);
            if (!mapped.TryAdd(gestureChannel, rigNode))
                throw new ArgumentException($"Gesture channel '{gestureChannel}' is mapped more than once.", nameof(channels));
            if (!targetNodes.Add(rigNode))
                throw new ArgumentException($"Rig node '{rigNode}' has more than one source channel.", nameof(channels));
        }

        if (mapped.Count == 0)
            throw new ArgumentException("A quadruped rig map must declare at least one supported channel.", nameof(channels));

        _channels = new ReadOnlyDictionary<string, string>(mapped);
    }

    public IReadOnlyDictionary<string, string> Channels => _channels;
}

/// <summary>Consumer-side rig pose projection; it is presentation data, not physical world state.</summary>
public sealed class QuadrupedPoseProjection
{
    internal QuadrupedPoseProjection(
        double normalizedProgress,
        bool isComplete,
        Vector3 rootOffset,
        IDictionary<string, PoseTransform> localTransforms)
    {
        NormalizedProgress = normalizedProgress;
        IsComplete = isComplete;
        RootOffset = rootOffset;
        LocalTransforms = new ReadOnlyDictionary<string, PoseTransform>(
            new Dictionary<string, PoseTransform>(localTransforms, StringComparer.Ordinal));
    }

    public double NormalizedProgress { get; }
    public bool IsComplete { get; }
    public Vector3 RootOffset { get; }
    public IReadOnlyDictionary<string, PoseTransform> LocalTransforms { get; }
}

/// <summary>Maps reusable Gestures named-transform output onto a consumer-owned quadruped rig topology.</summary>
public static class QuadrupedGestureAdapter
{
    public static QuadrupedPoseProjection Project(EvaluatedPose pose, QuadrupedRigMap rig)
    {
        ArgumentNullException.ThrowIfNull(pose);
        ArgumentNullException.ThrowIfNull(rig);

        var mapped = new Dictionary<string, PoseTransform>(StringComparer.Ordinal);
        foreach (var (gestureChannel, rigNode) in rig.Channels)
        {
            if (!pose.LocalTransforms.TryGetValue(gestureChannel, out var transform))
                throw new InvalidOperationException(
                    $"Evaluated Gesture pose channel '{gestureChannel}' is required by rig node '{rigNode}' but was not produced.");

            mapped.Add(rigNode, transform);
        }

        return new QuadrupedPoseProjection(
            pose.NormalizedProgress, pose.IsComplete, pose.RootOffset, mapped);
    }
}
