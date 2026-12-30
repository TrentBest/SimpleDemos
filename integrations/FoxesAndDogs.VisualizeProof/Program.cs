using System.Numerics;
using System.Text.Json;
using FoxesAndDogs;
using TheSingularityWorkshop.Gestures;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
using TheSingularityWorkshop.Visualize;
using TheSingularityWorkshop.Visualize.GPU;

var outputDirectory = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.GetFullPath("artifacts/foxes-and-dogs");
Directory.CreateDirectory(outputDirectory);

const int finalTick = 240;
const int frameStride = 4;
const ulong groundEntity = 1;
const ulong patrolFoxEntity = 2;
const ulong encounterFoxEntity = 3;
const ulong firstDogEntity = 10;
const ulong boxGeometryId = 1;
const ulong ellipsoidGeometryId = 2;
const ulong earGeometryId = 3;
const ulong foxMaterialId = 11;
const ulong creamMaterialId = 12;
const ulong darkMaterialId = 13;
const ulong whiteMaterialId = 14;
const ulong dogMaterialId = 15;
const ulong dogMuzzleMaterialId = 16;
const ulong groundMaterialId = 17;

var habitat = new FoxesAndDogsHabitat(
    [
        new SleepingDog("dog-encounter", new Vector3(0.1f, 0f, 0f)),
        new SleepingDog("dog-resting-east", new Vector3(2.8f, 0f, 1.8f))
    ],
    [
        new FoxPatrol(
            "fox-independent-patrol",
            PatrolAxis.X,
            new Vector3(-4f, 0f, -3.1f),
            minimum: -4f,
            maximum: 4f,
            speed: 0.08f)
    ]);
var patrolFox = habitat.Foxes[0];

var catalog = new VisualizerResourceCatalog();
var box = CreateUnitBox();
var ellipsoid = CreateUnitEllipsoid();
var ear = CreateUnitEar();
catalog.SetGeometry(new VisualizerResourceId(boxGeometryId), box);
catalog.SetGeometry(new VisualizerResourceId(ellipsoidGeometryId), ellipsoid);
catalog.SetGeometry(new VisualizerResourceId(earGeometryId), ear);
catalog.SetMaterial(new VisualizerResourceId(foxMaterialId),
    new VisualizerMaterial(1, new Vector4(0.88f, 0.34f, 0.075f, 1f)));
catalog.SetMaterial(new VisualizerResourceId(creamMaterialId),
    new VisualizerMaterial(1, new Vector4(0.96f, 0.82f, 0.61f, 1f)));
catalog.SetMaterial(new VisualizerResourceId(darkMaterialId),
    new VisualizerMaterial(1, new Vector4(0.12f, 0.075f, 0.045f, 1f)));
catalog.SetMaterial(new VisualizerResourceId(whiteMaterialId),
    new VisualizerMaterial(1, new Vector4(0.96f, 0.93f, 0.84f, 1f)));
catalog.SetMaterial(new VisualizerResourceId(dogMaterialId),
    new VisualizerMaterial(1, new Vector4(0.43f, 0.25f, 0.13f, 1f)));
catalog.SetMaterial(new VisualizerResourceId(dogMuzzleMaterialId),
    new VisualizerMaterial(1, new Vector4(0.22f, 0.14f, 0.095f, 1f)));
catalog.SetMaterial(new VisualizerResourceId(groundMaterialId),
    new VisualizerMaterial(1, new Vector4(0.20f, 0.34f, 0.24f, 1f)));

var adapter = new RendererFrameAdapter();
var frameFiles = new List<string>();
var motionSamples = new List<object>();
RenderFrame? finalRendererFrame = null;
RendererVisualizerFrame? finalVisualizerFrame = null;

for (var tick = 0; tick <= finalTick; tick++)
{
    if (tick % frameStride == 0 || tick == finalTick)
    {
        var commands = new List<RenderDrawCommand>
        {
            Draw(boxGeometryId, groundMaterialId,
                Matrix4x4.CreateScale(10f, 0.12f, 8f) * Matrix4x4.CreateTranslation(0f, -0.12f, 0f),
                groundEntity, box.Indices.Count)
        };

        var patrolYaw = patrolFox.Direction == PatrolDirection.Positive ? MathF.PI / 2f : -MathF.PI / 2f;
        var patrolGesture = EvaluateFoxWalk(tick, patrolFoxEntity);
        AddFox(commands, patrolFoxEntity, patrolFox.Position, patrolYaw, 0f, patrolGesture, jumping: false);

        var encounter = FoxJumpEncounter.Evaluate(tick);
        motionSamples.Add(new
        {
            tick = habitat.Tick,
            patrolFox = new
            {
                x = patrolFox.Position.X,
                y = patrolFox.Position.Y,
                z = patrolFox.Position.Z,
                direction = patrolFox.Direction.ToString()
            },
            encounterFox = new
            {
                x = encounter.X,
                height = encounter.Height,
                beat = encounter.Beat.ToString()
            }
        });
        var encounterPosition = new Vector3(encounter.X, 0f, 0f);
        var encounterGesture = EvaluateFoxWalk(tick, encounterFoxEntity);
        AddFox(commands, encounterFoxEntity, encounterPosition, MathF.PI / 2f,
            encounter.Height, encounterGesture, jumping: encounter.Beat == FoxEncounterBeat.Jump);

        var dogGesture = GestureEvaluator.Evaluate(
            CanidGestureCatalog.DogRest, 0.5d, 1d, identitySeed: firstDogEntity);
        for (var dogIndex = 0; dogIndex < habitat.Dogs.Count; dogIndex++)
        {
            var dog = habitat.Dogs[dogIndex];
            AddDog(commands, firstDogEntity + (ulong)dogIndex, dog.Position, dogGesture);
        }

        var observer = new Vector3(0f, 7.2f, 14.5f);
        var view = new RenderView(
            observer,
            Matrix4x4.CreateLookAt(observer, new Vector3(0f, 0.35f, -0.25f), Vector3.UnitY),
            Matrix4x4.CreatePerspectiveFieldOfView(0.82f, 16f / 9f, 0.1f, 100f));
        var rendererFrame = new RenderFrame(
            view,
            commands,
            sourceId: "SimpleDemos.FoxesAndDogsHabitat",
            sourceRevision: habitat.Tick,
            sourceRevisionId: $"foxes-dogs-tick-{habitat.Tick:D4}");
        var visualizerFrame = adapter.AdaptWithProvenance(rendererFrame);
        var submission = VisualizerFrameSubmissionExporter.Export(
            visualizerFrame.Frame,
            catalog,
            new VisualizerFrameProvenance(
                visualizerFrame.SourceId,
                visualizerFrame.SourceRevision,
                visualizerFrame.SourceRevisionId));

        var fileName = $"frame-{habitat.Tick:D4}.browser-submission.json";
        await File.WriteAllTextAsync(Path.Combine(outputDirectory, fileName), submission);
        frameFiles.Add(fileName);
        finalRendererFrame = rendererFrame;
        finalVisualizerFrame = visualizerFrame;
    }

    if (tick < finalTick)
        habitat.Step();
}

if (finalRendererFrame is null || finalVisualizerFrame is null)
    throw new InvalidOperationException("The native habitat did not produce a renderer frame.");

var svgPath = Path.Combine(outputDirectory, "foxes-and-dogs.svg");
var backend = new SvgVisualizerBackend(
    svg => File.WriteAllText(svgPath, svg),
    width: 1440,
    height: 900,
    background: "#17251d");
await using (var visualizer = new Visualizer(backend, catalog))
{
    var result = await visualizer.RenderAsync(finalRendererFrame, adapter);
    if (result.SubmittedDrawCount != finalRendererFrame.Commands.Count)
        throw new InvalidOperationException(
            $"Expected {finalRendererFrame.Commands.Count} animal/ground draws, received {result.SubmittedDrawCount}.");
}

var finalEncounter = FoxJumpEncounter.Evaluate(habitat.Tick);
var manifest = new
{
    schema = "simpledemos.foxes-and-dogs.visualize-proof.v1",
    source = new
    {
        domain = "FoxesAndDogs.FoxesAndDogsHabitat + FoxesAndDogs.FoxJumpEncounter",
        finalTick = habitat.Tick,
        frameStride,
        frameCount = frameFiles.Count,
        foxCount = 2,
        dogCount = habitat.Dogs.Count,
        foxes = new object[]
        {
            new
            {
                id = patrolFox.Id,
                role = "independent-patrol-never-enters-dog-encounter-lane",
                axis = patrolFox.Axis.ToString(),
                minimum = patrolFox.Minimum,
                maximum = patrolFox.Maximum,
                finalPosition = new[] { patrolFox.Position.X, patrolFox.Position.Y, patrolFox.Position.Z },
                direction = patrolFox.Direction.ToString()
            },
            new
            {
                id = "fox-jump-encounter",
                role = "approaches-jumps-over-dog-lands-and-departs",
                finalPosition = new[] { finalEncounter.X, finalEncounter.Height, 0f },
                finalBeat = finalEncounter.Beat.ToString(),
                jumpApex = FoxJumpEncounter.JumpApex
            }
        },
        dogs = habitat.Dogs.Select(dog => new
        {
            id = dog.Id,
            position = new[] { dog.Position.X, dog.Position.Y, dog.Position.Z },
            behavior = "stationary-sleeping"
        }).ToArray(),
        motionSamples,
        encounter = new
        {
            approachEndTick = FoxJumpEncounter.ApproachEndTick,
            jumpEndTick = FoxJumpEncounter.JumpEndTick,
            departEndTick = FoxJumpEncounter.DepartEndTick,
            jumpApex = FoxJumpEncounter.JumpApex,
            finalBeat = finalEncounter.Beat.ToString()
        }
    },
    renderer = new
    {
        frameType = nameof(RenderFrame),
        finalCommandCount = finalRendererFrame.Commands.Count,
        sourceId = finalVisualizerFrame.SourceId,
        sourceRevision = finalVisualizerFrame.SourceRevision,
        sourceRevisionId = finalVisualizerFrame.SourceRevisionId
    },
    visualize = new
    {
        backend = nameof(SvgVisualizerBackend),
        diagnosticArtifact = Path.GetFileName(svgPath),
        geometry = "procedural indexed ellipsoid, box, and pointed-ear meshes",
        browserHost = "Visualize WebGPU backend; browser only presents precomputed C# snapshots"
    },
    frames = frameFiles
};
await File.WriteAllTextAsync(
    Path.Combine(outputDirectory, "frames.json"),
    JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));

Console.WriteLine($"FOXES_AND_DOGS_TICK={habitat.Tick}");
Console.WriteLine($"FOXES_AND_DOGS_FRAME_COUNT={frameFiles.Count}");
Console.WriteLine($"FOXES_AND_DOGS_FOX_COUNT=2");
Console.WriteLine($"FOXES_AND_DOGS_DOG_COUNT={habitat.Dogs.Count}");
Console.WriteLine($"FOXES_AND_DOGS_FINAL_COMMAND_COUNT={finalRendererFrame.Commands.Count}");
Console.WriteLine($"FOXES_AND_DOGS_JUMP_APEX={FoxJumpEncounter.JumpApex}");
Console.WriteLine($"VISUALIZE_SVG={svgPath}");
Console.WriteLine("NATIVE_HABITAT_TO_RENDERER_TO_VISUALIZE=PASS");

EvaluatedPose EvaluateFoxWalk(long tick, ulong identity) =>
    GestureEvaluator.Evaluate(
        CanidGestureCatalog.FoxWalk,
        (tick % 24) / 24d,
        1d,
        identitySeed: identity);

void AddFox(
    List<RenderDrawCommand> commands,
    ulong entity,
    Vector3 position,
    float yaw,
    float height,
    EvaluatedPose gesture,
    bool jumping)
{
    var root = Matrix4x4.CreateRotationY(yaw) *
               Matrix4x4.CreateTranslation(position + new Vector3(0f, height, 0f));
    var headRotation = RotationOf(gesture, "head");
    var tailBaseRotation = RotationOf(gesture, "tail_01");
    var tailTipRotation = RotationOf(gesture, "tail_02");

    AddEllipsoid(commands, foxMaterialId, entity, root, new(0f, 0.48f, 0f), new(0.78f, 0.38f, 0.40f));
    AddEllipsoid(commands, foxMaterialId, entity, root, new(0f, 0.61f, 0.27f), new(0.27f, 0.24f, 0.34f));
    AddEllipsoid(commands, foxMaterialId, entity, root, new(0f, 0.76f, 0.52f), new(0.30f, 0.25f, 0.31f), headRotation);
    AddEllipsoid(commands, creamMaterialId, entity, root, new(0f, 0.68f, 0.77f), new(0.16f, 0.11f, 0.24f));
    AddEar(commands, foxMaterialId, entity, root, new(-0.18f, 1.00f, 0.47f), new(0.16f, 0.30f, 0.13f), -0.12f);
    AddEar(commands, foxMaterialId, entity, root, new(0.18f, 1.00f, 0.47f), new(0.16f, 0.30f, 0.13f), 0.12f);
    AddEllipsoid(commands, darkMaterialId, entity, root, new(-0.19f, 0.80f, 0.76f), new(0.045f, 0.05f, 0.035f));
    AddEllipsoid(commands, darkMaterialId, entity, root, new(0.19f, 0.80f, 0.76f), new(0.045f, 0.05f, 0.035f));
    AddEllipsoid(commands, darkMaterialId, entity, root, new(0f, 0.68f, 0.98f), new(0.075f, 0.055f, 0.075f));

    var legs = new[]
    {
        ("forelimb_left", -0.23f, 0.25f, 0.24f),
        ("forelimb_right", 0.23f, 0.25f, 0.24f),
        ("hindlimb_left", -0.22f, 0.25f, -0.25f),
        ("hindlimb_right", 0.22f, 0.25f, -0.25f)
    };
    foreach (var (channel, x, y, z) in legs)
    {
        var rotation = jumping
            ? Quaternion.CreateFromAxisAngle(Vector3.UnitX, channel.StartsWith("fore", StringComparison.Ordinal) ? -0.78f : 0.92f)
            : RotationOf(gesture, channel);
        AddEllipsoid(commands, darkMaterialId, entity, root, new(x, y, z), new(0.12f, 0.29f, 0.13f), rotation);
        AddEllipsoid(commands, creamMaterialId, entity, root, new(x, 0.075f, z + 0.035f),
            new(0.14f, 0.075f, 0.17f), rotation);
    }

    AddEllipsoid(commands, foxMaterialId, entity, root, new(0f, 0.54f, -0.48f),
        new(0.22f, 0.23f, 0.52f), tailBaseRotation);
    AddEllipsoid(commands, whiteMaterialId, entity, root, new(0f, 0.61f, -0.88f),
        new(0.17f, 0.17f, 0.23f), tailTipRotation);
}

void AddDog(List<RenderDrawCommand> commands, ulong entity, Vector3 position, EvaluatedPose gesture)
{
    var root = Matrix4x4.CreateTranslation(position);
    AddEllipsoid(commands, dogMaterialId, entity, root, new(0f, 0.30f, 0f), new(0.58f, 0.30f, 0.82f));
    AddEllipsoid(commands, dogMaterialId, entity, root, new(0f, 0.42f, 0.53f), new(0.32f, 0.26f, 0.34f));
    AddEllipsoid(commands, dogMuzzleMaterialId, entity, root, new(0f, 0.31f, 0.78f), new(0.18f, 0.12f, 0.23f));
    AddEllipsoid(commands, darkMaterialId, entity, root, new(0f, 0.34f, 0.98f), new(0.08f, 0.06f, 0.07f));
    AddEllipsoid(commands, dogMaterialId, entity, root, new(-0.29f, 0.43f, 0.49f), new(0.14f, 0.25f, 0.18f),
        Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -0.30f));
    AddEllipsoid(commands, dogMaterialId, entity, root, new(0.29f, 0.43f, 0.49f), new(0.14f, 0.25f, 0.18f),
        Quaternion.CreateFromAxisAngle(Vector3.UnitZ, 0.30f));

    var legs = new[]
    {
        ("forelimb_left", -0.34f, 0.14f, 0.45f),
        ("forelimb_right", 0.34f, 0.14f, 0.45f),
        ("hindlimb_left", -0.34f, 0.14f, -0.48f),
        ("hindlimb_right", 0.34f, 0.14f, -0.48f)
    };
    foreach (var (channel, x, y, z) in legs)
    {
        var rotation = RotationOf(gesture, channel);
        AddEllipsoid(commands, dogMuzzleMaterialId, entity, root, new(x, y, z),
            new(0.17f, 0.13f, 0.24f), rotation);
        AddEllipsoid(commands, dogMaterialId, entity, root, new(x, 0.055f, z + 0.10f),
            new(0.18f, 0.065f, 0.20f));
    }
    AddEllipsoid(commands, dogMaterialId, entity, root, new(0f, 0.39f, -0.76f),
        new(0.12f, 0.13f, 0.35f), Quaternion.CreateFromAxisAngle(Vector3.UnitX, 0.4f));
}

void AddEllipsoid(
    List<RenderDrawCommand> commands,
    ulong material,
    ulong entity,
    Matrix4x4 root,
    Vector3 position,
    Vector3 scale,
    Quaternion? rotation = null)
{
    var local = Matrix4x4.CreateScale(scale) *
                Matrix4x4.CreateFromQuaternion(rotation ?? Quaternion.Identity) *
                Matrix4x4.CreateTranslation(position);
    commands.Add(Draw(ellipsoidGeometryId, material, local * root, entity, ellipsoid.Indices.Count));
}

void AddEar(
    List<RenderDrawCommand> commands,
    ulong material,
    ulong entity,
    Matrix4x4 root,
    Vector3 position,
    Vector3 scale,
    float tilt)
{
    var local = Matrix4x4.CreateScale(scale) *
                Matrix4x4.CreateRotationZ(tilt) *
                Matrix4x4.CreateTranslation(position);
    commands.Add(Draw(earGeometryId, material, local * root, entity, ear.Indices.Count));
}

static Quaternion RotationOf(EvaluatedPose pose, string channel) =>
    pose.LocalTransforms.TryGetValue(channel, out var transform)
        ? transform.Rotation
        : Quaternion.Identity;

static RenderDrawCommand Draw(
    ulong geometryId,
    ulong materialId,
    Matrix4x4 transform,
    ulong entityId,
    int indexCount) =>
    new(
        new RenderResourceId(geometryId),
        new RenderResourceId(materialId),
        transform,
        indexCount,
        firstIndex: 0,
        baseVertex: 0,
        RendererRepresentation.Interactive,
        entity: new RenderEntityId(entityId));

static VisualizerGeometry CreateUnitBox()
{
    var positions = new[]
    {
        new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(0.5f, -0.5f, -0.5f),
        new Vector3(0.5f, 0.5f, -0.5f), new Vector3(-0.5f, 0.5f, -0.5f),
        new Vector3(-0.5f, -0.5f, 0.5f), new Vector3(0.5f, -0.5f, 0.5f),
        new Vector3(0.5f, 0.5f, 0.5f), new Vector3(-0.5f, 0.5f, 0.5f)
    };
    var vertices = positions.Select(position => new VisualizerVertex(
        position, Vector3.Normalize(position), Vector2.Zero, Vector4.One)).ToArray();
    uint[] indices =
    [
        0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7,
        0, 1, 5, 0, 5, 4, 3, 7, 6, 3, 6, 2,
        0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5
    ];
    return new VisualizerGeometry(1, vertices, indices);
}

static VisualizerGeometry CreateUnitEllipsoid()
{
    const int segments = 16;
    const int rings = 10;
    var vertices = new List<VisualizerVertex>();
    var indices = new List<uint>();
    for (var ring = 0; ring <= rings; ring++)
    {
        var latitude = -MathF.PI / 2f + MathF.PI * ring / rings;
        var y = MathF.Sin(latitude);
        var radius = MathF.Cos(latitude);
        for (var segment = 0; segment <= segments; segment++)
        {
            var longitude = MathF.Tau * segment / segments;
            var normal = new Vector3(
                radius * MathF.Cos(longitude),
                y,
                radius * MathF.Sin(longitude));
            vertices.Add(new VisualizerVertex(normal * 0.5f, normal, Vector2.Zero, Vector4.One));
        }
    }
    for (var ring = 0; ring < rings; ring++)
    for (var segment = 0; segment < segments; segment++)
    {
        uint a = (uint)(ring * (segments + 1) + segment);
        uint b = a + (uint)segments + 1;
        indices.AddRange([a, b, a + 1, a + 1, b, b + 1]);
    }
    return new VisualizerGeometry(2, vertices, indices);
}

static VisualizerGeometry CreateUnitEar()
{
    var vertices = new[]
    {
        new VisualizerVertex(new(-0.5f, -0.5f, 0.5f), Vector3.UnitZ, Vector2.Zero, Vector4.One),
        new VisualizerVertex(new(0.5f, -0.5f, 0.5f), Vector3.UnitZ, Vector2.Zero, Vector4.One),
        new VisualizerVertex(new(0f, 0.5f, 0.5f), Vector3.UnitZ, Vector2.Zero, Vector4.One),
        new VisualizerVertex(new(-0.5f, -0.5f, -0.5f), -Vector3.UnitZ, Vector2.Zero, Vector4.One),
        new VisualizerVertex(new(0.5f, -0.5f, -0.5f), -Vector3.UnitZ, Vector2.Zero, Vector4.One),
        new VisualizerVertex(new(0f, 0.5f, -0.5f), -Vector3.UnitZ, Vector2.Zero, Vector4.One)
    };
    uint[] indices =
    [
        0, 1, 2, 5, 4, 3,
        0, 3, 4, 0, 4, 1,
        1, 4, 5, 1, 5, 2,
        2, 5, 3, 2, 3, 0
    ];
    return new VisualizerGeometry(3, vertices, indices);
}
