using System.Numerics;

namespace FoxesAndDogs;

public enum PatrolAxis
{
    X,
    Y,
    Z
}

public enum PatrolDirection
{
    Negative = -1,
    Positive = 1
}

public sealed record SleepingDog(string Id, Vector3 Position);

/// <summary>
/// A fox that patrols one world axis between two inclusive endpoints.
/// Every step preserves the other two coordinates and reverses direction
/// exactly at an endpoint without overshooting or accumulating route drift.
/// </summary>
public sealed class FoxPatrol
{
    public string Id { get; }
    public PatrolAxis Axis { get; }
    public Vector3 Position { get; private set; }
    public float Minimum { get; }
    public float Maximum { get; }
    public float Speed { get; }
    public PatrolDirection Direction { get; private set; }

    public FoxPatrol(
        string id,
        PatrolAxis axis,
        Vector3 start,
        float minimum,
        float maximum,
        float speed = 1f,
        PatrolDirection direction = PatrolDirection.Positive)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("A fox ID is required.", nameof(id));
        if (!Enum.IsDefined(axis))
            throw new ArgumentOutOfRangeException(nameof(axis), "Patrol axis must be a defined world axis.");
        if (!Enum.IsDefined(direction))
            throw new ArgumentOutOfRangeException(nameof(direction), "Patrol direction must be positive or negative.");
        if (!float.IsFinite(minimum) || !float.IsFinite(maximum) || maximum <= minimum)
            throw new ArgumentOutOfRangeException(nameof(maximum), "Patrol maximum must be finite and greater than minimum.");
        if (!float.IsFinite(speed) || speed <= 0)
            throw new ArgumentOutOfRangeException(nameof(speed), "Patrol speed must be finite and positive.");
        if (!IsFinite(start)) throw new ArgumentOutOfRangeException(nameof(start), "Start position must be finite.");

        float coordinate = ReadAxis(start, axis);
        if (coordinate < minimum || coordinate > maximum)
            throw new ArgumentOutOfRangeException(nameof(start), "Start coordinate must be inside the patrol interval.");

        Id = id;
        Axis = axis;
        Position = start;
        Minimum = minimum;
        Maximum = maximum;
        Speed = speed;
        Direction = direction;
    }

    public void Step()
    {
        float current = ReadAxis(Position, Axis);

        // Encode the current point and direction as progress along an unfolded
        // reflected path. This keeps the direction correct on the return leg,
        // including when one update crosses one or more endpoints.
        // Use double precision for the unfolded path: two individually finite float
        // endpoints can have a difference larger than float.MaxValue.
        double span = (double)Maximum - Minimum;
        double period = 2d * span;
        double offset = (double)current - Minimum;
        double phase = Direction == PatrolDirection.Positive ? offset : period - offset;
        double folded = (phase + Speed) % period;
        if (folded < 0d) folded += period;

        double nextCoordinate = folded <= span
            ? Minimum + folded
            : Maximum - (folded - span);
        float next = (float)Math.Clamp(nextCoordinate, Minimum, Maximum);
        Direction = folded < span ? PatrolDirection.Positive : PatrolDirection.Negative;

        Position = WriteAxis(Position, Axis, next);
    }

    private static float ReadAxis(Vector3 value, PatrolAxis axis) => axis switch
    {
        PatrolAxis.X => value.X,
        PatrolAxis.Y => value.Y,
        PatrolAxis.Z => value.Z,
        _ => throw new ArgumentOutOfRangeException(nameof(axis))
    };

    private static Vector3 WriteAxis(Vector3 value, PatrolAxis axis, float coordinate) => axis switch
    {
        PatrolAxis.X => new Vector3(coordinate, value.Y, value.Z),
        PatrolAxis.Y => new Vector3(value.X, coordinate, value.Z),
        PatrolAxis.Z => new Vector3(value.X, value.Y, coordinate),
        _ => throw new ArgumentOutOfRangeException(nameof(axis))
    };

    private static bool IsFinite(Vector3 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);
}

/// <summary>
/// Minimal deterministic habitat domain. Dogs remain asleep and stationary;
/// foxes independently patrol their assigned single axis.
/// </summary>
public sealed class FoxesAndDogsHabitat
{
    private readonly SleepingDog[] _dogs;
    private readonly FoxPatrol[] _foxes;

    public IReadOnlyList<SleepingDog> Dogs => _dogs;
    public IReadOnlyList<FoxPatrol> Foxes => _foxes;
    public long Tick { get; private set; }

    public FoxesAndDogsHabitat(IEnumerable<SleepingDog> dogs, IEnumerable<FoxPatrol> foxes)
    {
        ArgumentNullException.ThrowIfNull(dogs);
        ArgumentNullException.ThrowIfNull(foxes);
        _dogs = dogs.ToArray();
        _foxes = foxes.ToArray();

        if (_dogs.Any(dog => string.IsNullOrWhiteSpace(dog.Id)))
            throw new ArgumentException("Every sleeping dog needs a stable ID.", nameof(dogs));
        if (_foxes.Any(fox => fox is null))
            throw new ArgumentException("Fox collection cannot contain null entries.", nameof(foxes));

        string[] ids = _dogs.Select(d => d.Id).Concat(_foxes.Select(f => f.Id)).ToArray();
        if (ids.Distinct(StringComparer.Ordinal).Count() != ids.Length)
            throw new ArgumentException("Animal IDs must be unique across the habitat.");
        if (_dogs.Any(d => !float.IsFinite(d.Position.X) || !float.IsFinite(d.Position.Y) || !float.IsFinite(d.Position.Z)))
            throw new ArgumentException("Dog positions must be finite.", nameof(dogs));
    }

    public void Step()
    {
        foreach (FoxPatrol fox in _foxes)
            fox.Step();
        Tick = checked(Tick + 1);
    }
}
