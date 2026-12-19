using System.Numerics;
using TheSingularityWorkshop.Gestures;

namespace FoxesAndDogs;

/// <summary>
/// Consumer-owned reference procedure for a stylized fox walk. Channel names are fixture-local
/// examples, not canonical anatomy or a production asset-rig contract.
/// </summary>
public static class FoxesAndDogsGestureFixtures
{
    public static GestureDefinition CreateFoxWalk()
    {
        return new GestureDefinition("simpledemos.fox.walk.reference.v1",
        [
            Frame(0d, 0f, 0f, 0f),
            Frame(0.25d, 0.035f, 0.08f, 0.06f),
            Frame(0.5d, 0f, 0f, 0f),
            Frame(0.75d, -0.035f, -0.08f, -0.06f),
            Frame(1d, 0f, 0f, 0f)
        ]);
    }

    private static GestureKeyframe Frame(double time, float bodyBob, float forePhase, float hindPhase)
    {
        var transforms = new Dictionary<string, PoseTransform>(StringComparer.Ordinal)
        {
            ["fox.root"] = PoseTransform.Identity,
            ["fox.spine"] = At(new Vector3(0f, bodyBob, 0f), RotationZ(0f)),
            ["fox.neck"] = At(new Vector3(0f, -bodyBob * 0.2f, 0f), RotationZ(-bodyBob)),
            ["fox.head"] = At(new Vector3(0f, 0f, 0f), RotationZ(-bodyBob * 0.5f)),
            ["fox.left_forepaw"] = Paw(-forePhase, 0.06f * MathF.Abs(forePhase)),
            ["fox.right_forepaw"] = Paw(forePhase, 0.06f * MathF.Abs(forePhase)),
            ["fox.left_hindpaw"] = Paw(hindPhase, 0.06f * MathF.Abs(hindPhase)),
            ["fox.right_hindpaw"] = Paw(-hindPhase, 0.06f * MathF.Abs(hindPhase)),
            ["fox.tail_01"] = At(Vector3.Zero, RotationZ(bodyBob * 0.7f)),
            ["fox.tail_02"] = At(Vector3.Zero, RotationZ(bodyBob * 1.2f))
        };
        return new GestureKeyframe(time, transforms);
    }

    private static PoseTransform Paw(float stride, float lift) =>
        At(new Vector3(stride, lift, 0f), RotationZ(-stride * 0.5f));

    private static PoseTransform At(Vector3 position, Quaternion rotation) =>
        new(position, rotation, Vector3.One);

    private static Quaternion RotationZ(float radians) =>
        Quaternion.CreateFromAxisAngle(Vector3.UnitZ, radians);
}
