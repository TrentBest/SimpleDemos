using System.Numerics;
using System.Text.Json;
using FoxesAndDogs;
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
const ulong foxEntity = 2;
const ulong firstDogEntity = 10;
const ulong geometryIdValue = 1;
const ulong foxMaterialIdValue = 11;
const ulong dogMaterialIdValue = 12;
const ulong groundMaterialIdValue = 13;

var habitat = new FoxesAndDogsHabitat(
    [
        new SleepingDog("dog-west", new Vector3(-2.4f, 0f, 1.8f)),
        new SleepingDog("dog-east", new Vector3(2.5f, 0f, -1.7f))
    ],
    [
        new FoxPatrol(
            "fox-patrol",
            PatrolAxis.X,
            new Vector3(-4f, 0f, 0f),
            minimum: -4f,
            maximum: 4f,
            speed: 0.08f)
    ]);

var catalog = new VisualizerResourceCatalog();
var unitBox = CreateUnitBox();
catalog.SetGeometry(new VisualizerResourceId(geometryIdValue), unitBox);
catalog.SetMaterial(new VisualizerResourceId(foxMaterialIdValue),
    new VisualizerMaterial(1, new Vector4(0.88f, 0.39f, 0.12f, 1f)));
catalog.SetMaterial(new VisualizerResourceId(dogMaterialIdValue),
    new VisualizerMaterial(1, new Vector4(0.62f, 0.68f, 0.72f, 1f)));
catalog.SetMaterial(new VisualizerResourceId(groundMaterialIdValue),
    new VisualizerMaterial(1, new Vector4(0.20f, 0.34f, 0.24f, 1f)));

var adapter = new RendererFrameAdapter();
var frameFiles = new List<string>();
RenderFrame? finalRendererFrame = null;
RendererVisualizerFrame? finalVisualizerFrame = null;

for (var tick = 0; tick <= finalTick; tick++)
{
    if (tick % frameStride == 0 || tick == finalTick)
    {
        var commands = new List<RenderDrawCommand>
        {
            Draw(groundMaterialIdValue,
                Matrix4x4.CreateScale(10f, 0.12f, 8f) * Matrix4x4.CreateTranslation(0f, -0.12f, 0f),
                groundEntity)
        };

        var fox = habitat.Foxes[0];
        var facing = fox.Direction == PatrolDirection.Positive ? 1f : -1f;
        commands.Add(Draw(foxMaterialIdValue,
            Matrix4x4.CreateScale(0.82f, 0.34f, 0.30f) *
            Matrix4x4.CreateRotationY(facing > 0f ? 0f : MathF.PI) *
            Matrix4x4.CreateTranslation(fox.Position + new Vector3(0f, 0.36f, 0f)),
            foxEntity));

        for (var dogIndex = 0; dogIndex < habitat.Dogs.Count; dogIndex++)
        {
            var dog = habitat.Dogs[dogIndex];
            commands.Add(Draw(dogMaterialIdValue,
                Matrix4x4.CreateScale(0.72f, 0.28f, 0.42f) *
                Matrix4x4.CreateTranslation(dog.Position + new Vector3(0f, 0.30f, 0f)),
                firstDogEntity + (ulong)dogIndex));
        }

        var observer = new Vector3(0f, 8.5f, 15f);
        var view = new RenderView(
            observer,
            Matrix4x4.CreateLookAt(observer, new Vector3(0f, 0f, 0f), Vector3.UnitY),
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
    if (result.SubmittedDrawCount != 4)
        throw new InvalidOperationException($"Expected 4 scene draws, received {result.SubmittedDrawCount}.");
}

var manifest = new
{
    schema = "simpledemos.foxes-and-dogs.visualize-proof.v1",
    source = new
    {
        domain = "FoxesAndDogs.FoxesAndDogsHabitat",
        finalTick = habitat.Tick,
        frameStride,
        frameCount = frameFiles.Count,
        fox = new
        {
            id = habitat.Foxes[0].Id,
            axis = habitat.Foxes[0].Axis.ToString(),
            minimum = habitat.Foxes[0].Minimum,
            maximum = habitat.Foxes[0].Maximum,
            finalPosition = new[] { habitat.Foxes[0].Position.X, habitat.Foxes[0].Position.Y, habitat.Foxes[0].Position.Z },
            direction = habitat.Foxes[0].Direction.ToString()
        },
        dogs = habitat.Dogs.Select(dog => new
        {
            id = dog.Id,
            position = new[] { dog.Position.X, dog.Position.Y, dog.Position.Z },
            behavior = "stationary-sleeping"
        }).ToArray()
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
        browserHost = "Visualize WebGPU backend; browser only presents precomputed C# snapshots"
    },
    frames = frameFiles
};
await File.WriteAllTextAsync(
    Path.Combine(outputDirectory, "frames.json"),
    JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));

Console.WriteLine($"FOXES_AND_DOGS_TICK={habitat.Tick}");
Console.WriteLine($"FOXES_AND_DOGS_FRAME_COUNT={frameFiles.Count}");
Console.WriteLine($"RENDERER_COMMAND_COUNT={finalRendererFrame.Commands.Count}");
Console.WriteLine($"VISUALIZE_SVG={svgPath}");
Console.WriteLine("NATIVE_HABITAT_TO_RENDERER_TO_VISUALIZE=PASS");

static RenderDrawCommand Draw(ulong materialId, Matrix4x4 transform, ulong entityId) =>
    new(
        new RenderResourceId(geometryId: 1),
        new RenderResourceId(materialId),
        transform,
        indexCount: 36,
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
        position, Vector3.UnitY, Vector2.Zero, Vector4.One)).ToArray();
    uint[] indices =
    [
        0, 2, 1, 0, 3, 2,
        4, 5, 6, 4, 6, 7,
        0, 1, 5, 0, 5, 4,
        3, 7, 6, 3, 6, 2,
        0, 4, 7, 0, 7, 3,
        1, 2, 6, 1, 6, 5
    ];
    return new VisualizerGeometry(1, vertices, indices);
}
