using System.Numerics;
using FoxesAndDogs;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace FoxesAndDogs.Tests;

public sealed class QuadrupedGestureAdapterTests
{
    [Fact]
    public void Projects_named_gesture_channels_onto_an_explicit_consumer_rig()
    {
        var start = new Dictionary<string, PoseTransform>
        {
            ["fox.spine"] = PoseTransform.Identity,
            ["fox.head"] = PoseTransform.Identity
        };
        var finish = new Dictionary<string, PoseTransform>
        {
            ["fox.spine"] = new(new Vector3(0, 0.2f, 0), Quaternion.Identity, Vector3.One),
            ["fox.head"] = new(new Vector3(0, 0.1f, 0), Quaternion.Identity, Vector3.One)
        };
        var gesture = new GestureDefinition("fox.walk.fixture",
        [
            new GestureKeyframe(0d, start),
            new GestureKeyframe(1d, finish)
        ]);
        EvaluatedPose evaluated = GestureEvaluator.Evaluate(gesture, 0.5d, 1d);
        var rig = new QuadrupedRigMap(
        [
            new("fox.spine", QuadrupedRigPart.Spine),
            new("fox.head", QuadrupedRigPart.Head)
        ]);

        QuadrupedPoseProjection projected = QuadrupedGestureAdapter.Project(evaluated, rig);

        Assert.Equal(0.5d, projected.NormalizedProgress);
        Assert.False(projected.IsComplete);
        Assert.Equal(2, projected.LocalTransforms.Count);
        Assert.Equal(new Vector3(0, 0.1f, 0), projected.LocalTransforms[QuadrupedRigPart.Spine].Position);
        Assert.Equal(new Vector3(0, 0.05f, 0), projected.LocalTransforms[QuadrupedRigPart.Head].Position);
    }

    [Fact]
    public void Rig_map_does_not_require_every_possible_quadruped_part()
    {
        var rig = new QuadrupedRigMap(
        [
            new("dog.body", QuadrupedRigPart.Spine),
            new("dog.tail", QuadrupedRigPart.Tail)
        ]);

        Assert.Equal(2, rig.Channels.Count);
    }

    [Fact]
    public void Projection_fails_when_a_declared_rig_channel_is_absent()
    {
        var gesture = new GestureDefinition("fox.partial.fixture",
        [
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform> { ["fox.spine"] = PoseTransform.Identity }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform> { ["fox.spine"] = PoseTransform.Identity })
        ]);
        var pose = GestureEvaluator.Evaluate(gesture, 0.25d, 1d);
        var rig = new QuadrupedRigMap(
        [
            new("fox.spine", QuadrupedRigPart.Spine),
            new("fox.head", QuadrupedRigPart.Head)
        ]);

        Assert.Throws<InvalidOperationException>(() => QuadrupedGestureAdapter.Project(pose, rig));
    }

    [Fact]
    public void Rig_map_rejects_duplicate_target_parts_and_empty_maps()
    {
        Assert.Throws<ArgumentException>(() => new QuadrupedRigMap(
        [
            new("front-left", QuadrupedRigPart.Spine),
            new("rear-left", QuadrupedRigPart.Spine)
        ]));
        Assert.Throws<ArgumentException>(() => new QuadrupedRigMap([]));
    }
}
