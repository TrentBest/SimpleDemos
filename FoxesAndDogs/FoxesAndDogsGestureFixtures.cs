using TheSingularityWorkshop.Gestures;

namespace FoxesAndDogs;

/// <summary>
/// Compatibility entry point for the Workshop-owned canid reference procedure.
/// The procedure definition itself lives in Gestures; this consumer does not fork its keyframes.
/// </summary>
public static class FoxesAndDogsGestureFixtures
{
    public static GestureDefinition CreateFoxWalk() => CanidGestureCatalog.FoxWalk;
}
