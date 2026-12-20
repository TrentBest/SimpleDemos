using System.Numerics;
using FoxesAndDogs;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace FoxesAndDogs.Tests;

public sealed class QuadrupedGestureAdapterTests
{
    [Fact]
    public void Projects_feline_style_named_channels_onto_an_explicit_consumer_rig()
    {
        var start = new Dictionary<string, PoseTransform>
        {
            ["fox.spine"] = PoseTransform.Identity,
            ["fox.head"] = PoseTransform.Identity,
            ["fox.left_forepaw"] = PoseTransform.Identity
        };
        var finish = new Dictionary<string, PoseTransform>
        {
            ["fox.spine"] = new(new Vector3(0, 0.2f, 0), Quaternion.Identity, Vector3.One),
            ["fox.head"] = new(new Vector3(0, 0.1f, 0), Quaternion.Identity, Vector3.One),
            ["fox.left_forepaw"] = new(new Vector3(0.1f, 0, 0), Quaternion.Identity, Vector3.One)
        };
        var gesture = new GestureDefinition("fox.walk.fixture",
        [
            new GestureKeyframe(0d, start),
            new GestureKeyframe(1d, finish)
        ]);
        EvaluatedPose evaluated = GestureEvaluator.Evaluate(gesture, 0.5d, 1d);
        var rig = new QuadrupedRigMap(
        [
            new("fox.spine", "foxAsset/axial/spine"),
            new("fox.head", "foxAsset/axial/head"),
            new("fox.left_forepaw", "foxAsset/limbs/fore-left/paw")
        ]);

        QuadrupedPoseProjection projected = QuadrupedGestureAdapter.Project(evaluated, rig);

        Assert.Equal(0.5d, projected.NormalizedProgress);
        Assert.False(projected.IsComplete);
        Assert.Equal(3, projected.LocalTransforms.Count);
        Assert.Equal(new Vector3(0, 0.1f, 0), projected.LocalTransforms["foxAsset/axial/spine"].Position);
        Assert.Equal(new Vector3(0, 0.05f, 0), projected.LocalTransforms["foxAsset/axial/head"].Position);
        Assert.Equal(new Vector3(0.05f, 0, 0), projected.LocalTransforms["foxAsset/limbs/fore-left/paw"].Position);
    }

    [Fact]
    public void Fox_walk_consumes_the_shared_Gestures_canid_catalog_and_replays_deterministically()
    {
        var gesture = FoxesAndDogsGestureFixtures.CreateFoxWalk();
        Assert.Same(CanidGestureCatalog.FoxWalk, gesture);
        var rig = new QuadrupedRigMap(gesture.Keyframes[0].LocalTransforms.Keys
            .Select(channel => new KeyValuePair<string, string>(channel, $"foxAsset/{channel}")));

        var start = QuadrupedGestureAdapter.Project(GestureEvaluator.Evaluate(gesture, 0d, 1d), rig);
        var quarter = QuadrupedGestureAdapter.Project(GestureEvaluator.Evaluate(gesture, 0.25d, 1d), rig);
        var end = QuadrupedGestureAdapter.Project(GestureEvaluator.Evaluate(gesture, 1d, 1d), rig);
        var replay = QuadrupedGestureAdapter.Project(GestureEvaluator.Evaluate(gesture, 0.25d, 1d), rig);

        Assert.Equal(15, start.LocalTransforms.Count);
        Assert.True(end.IsComplete);
        Assert.Equal(start.LocalTransforms["foxAsset/spine"].Position, end.LocalTransforms["foxAsset/spine"].Position);
        Assert.Equal(quarter.LocalTransforms["foxAsset/forepaw_left"].Position,
            replay.LocalTransforms["foxAsset/forepaw_left"].Position);
        Assert.NotEqual(start.LocalTransforms["foxAsset/forepaw_left"].Position,
            quarter.LocalTransforms["foxAsset/forepaw_left"].Position);
    }

    [Fact]
    public void Dog_rest_consumes_the_shared_Gestures_catalog_without_introducing_wake_or_motion()
    {
        var gesture = CanidGestureCatalog.DogRest;
        var rig = new QuadrupedRigMap(gesture.Keyframes[0].LocalTransforms.Keys
            .Select(channel => new KeyValuePair<string, string>(channel, $"dogAsset/{channel}")));

        var start = QuadrupedGestureAdapter.Project(GestureEvaluator.Evaluate(gesture, 0d, 1d), rig);
        var middle = QuadrupedGestureAdapter.Project(GestureEvaluator.Evaluate(gesture, 0.5d, 1d), rig);
        var end = QuadrupedGestureAdapter.Project(GestureEvaluator.Evaluate(gesture, 1d, 1d), rig);

        Assert.Equal(15, start.LocalTransforms.Count);
        Assert.Equal(start.LocalTransforms, middle.LocalTransforms);
        Assert.Equal(start.LocalTransforms, end.LocalTransforms);
        Assert.False(start.IsComplete);
        Assert.False(middle.IsComplete);
        Assert.True(end.IsComplete);
    }

    [Fact]
    public void Consumer_map_accepts_a_different_dog_topology_without_feline_role_assumptions()
    {
        var rig = new QuadrupedRigMap(
        [
            new("dog.body", "dogAsset/body-root"),
            new("dog.front_left_paw", "dogAsset/limb-A/foot"),
            new("dog.rear_right_paw", "dogAsset/limb-D/foot")
        ]);

        Assert.Equal("dogAsset/body-root", rig.Channels["dog.body"]);
        Assert.Equal(3, rig.Channels.Count);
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
            new("fox.spine", "foxAsset/spine"),
            new("fox.head", "foxAsset/head")
        ]);

        Assert.Throws<InvalidOperationException>(() => QuadrupedGestureAdapter.Project(pose, rig));
    }

    [Fact]
    public void Rig_map_rejects_duplicate_source_channels_target_nodes_and_empty_maps()
    {
        Assert.Throws<ArgumentException>(() => new QuadrupedRigMap(
        [
            new("front-left", "same-node"),
            new("rear-left", "same-node")
        ]));
        Assert.Throws<ArgumentException>(() => new QuadrupedRigMap([]));
    }
}
