using System.Text;
using System.Text.Json;
using TheSingularityWorkshop.FSM_UserIO;

const string participant = "gauntlet-visitor";
var observedAt = DateTimeOffset.Parse("2026-01-01T00:00:00Z");
var correlationId = Guid.Parse("6b6f2e3a-0a6c-4c13-8d0f-3a7f7a9b2c11");

var capabilities = new[]
{
    new InteractionCapability("keyboard.confirm", InteractionMode.Express),
    new InteractionCapability("pointer.activate", InteractionMode.Express),
    new InteractionCapability("host.confirm-order", InteractionMode.Act)
};

var keyboard = KeyboardAdapter.Translate("Enter", correlationId, observedAt);
var pointer = PointerAdapter.Translate("primary", correlationId, observedAt);
var destructive = KeyboardAdapter.Translate("Delete", correlationId, observedAt);

var keyboardFeedback = HostPolicy.Decide(keyboard);
var pointerFeedback = HostPolicy.Decide(pointer);
var destructiveFeedback = HostPolicy.Decide(destructive);

var checks = new Dictionary<string, bool>
{
    ["keyboard and pointer converge on one semantic intent"] = keyboard.Intent == pointer.Intent,
    ["interaction retains its correlation identifier"] = keyboard.Context.CorrelationId == correlationId,
    ["host accepts an explicitly permitted intent"] = keyboardFeedback.Kind == FeedbackKind.Accepted,
    ["host rejects an unpermitted intent"] = destructiveFeedback.Kind == FeedbackKind.Rejected,
    ["feedback preserves interaction correlation"] = keyboardFeedback.CorrelationId == correlationId
        && pointerFeedback.CorrelationId == pointer.Context.CorrelationId
        && destructiveFeedback.CorrelationId == destructive.Context.CorrelationId,
    ["Act capability does not bypass host policy"] = capabilities.Any(x => x.Mode == InteractionMode.Act)
        && HostPolicy.Decide(KeyboardAdapter.Translate("Delete", Guid.NewGuid(), observedAt)).Kind == FeedbackKind.Rejected,
    ["fixture evidence is carried without becoming authority"] = keyboard.Observation?.Source == "keyboard-fixture"
        && keyboard.Expression?.Name == "confirm"
        && keyboard.Payload is not null
};

foreach (var (name, passed) in checks)
{
    Console.WriteLine($"{(passed ? "PASS" : "FAIL")}: {name}");
}

if (checks.Values.Any(passed => !passed))
{
    Environment.ExitCode = 1;
    return;
}

Console.WriteLine();
Console.WriteLine("FSM_UserIO semantic interaction proof");
Console.WriteLine($"Intent: {keyboard.Intent.Name}");
Console.WriteLine($"Correlation: {keyboard.Context.CorrelationId}");
Console.WriteLine($"Host feedback: keyboard={keyboardFeedback.Kind}, pointer={pointerFeedback.Kind}, delete={destructiveFeedback.Kind}");
Console.WriteLine("Boundary: adapters translate fixtures; host policy decides; no command or side effect is executed.");

var outputDirectory = Environment.GetEnvironmentVariable("PROOF_OUTPUT_DIRECTORY");
if (!string.IsNullOrWhiteSpace(outputDirectory))
{
    Directory.CreateDirectory(outputDirectory);
    var manifest = new
    {
        schema = "simpledemos.userio-semantic-proof.v1",
        repository = "TrentBest/SimpleDemos",
        dependency = "TrentBest/FSM_UserIO",
        dependencyRef = "development",
        dependencySha = Environment.GetEnvironmentVariable("FSM_USERIO_SOURCE_SHA") ?? "local-unpinned",
        proof = "compiled-dotnet-consumer",
        checks = checks.Select(entry => new { name = entry.Key, passed = entry.Value }),
        boundaries = new[]
        {
            "keyboard and pointer inputs are deterministic fixtures, not live browser transport",
            "FSM_UserIO carries semantic values and does not acquire native input",
            "capabilities describe interaction modes and do not grant authorization",
            "host policy is illustrative and performs no domain operation"
        }
    };
    await File.WriteAllTextAsync(
        Path.Combine(outputDirectory, "userio-proof.json"),
        JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));
}

static class KeyboardAdapter
{
    public static SemanticInteraction Translate(string key, Guid correlationId, DateTimeOffset observedAt)
    {
        var normalized = key.Trim().ToLowerInvariant();
        var intent = normalized == "enter" ? "confirm" : "delete";
        return InteractionFixture.Create(
            "keyboard-fixture",
            $"key.{normalized}",
            intent,
            intent,
            correlationId,
            observedAt);
    }
}

static class PointerAdapter
{
    public static SemanticInteraction Translate(string button, Guid correlationId, DateTimeOffset observedAt)
    {
        var normalized = button.Trim().ToLowerInvariant();
        var intent = normalized == "primary" ? "confirm" : "unrecognized";
        return InteractionFixture.Create(
            "pointer-fixture",
            $"pointer.{normalized}",
            intent,
            intent,
            correlationId,
            observedAt);
    }
}

static class InteractionFixture
{
    public static SemanticInteraction Create(
        string source,
        string observation,
        string expression,
        string intent,
        Guid correlationId,
        DateTimeOffset observedAt) =>
        new(
            new SemanticIntent(intent),
            new InteractionContext(correlationId, "gauntlet-visitor"),
            new SemanticObservation(observation, observedAt, source, Confidence: 1d),
            new SemanticExpression(expression, observedAt, source),
            new SemanticPayload(
                "text/plain",
                "simpledemos.semantic-expression.v1",
                Encoding.UTF8.GetBytes(expression)));
}

static class HostPolicy
{
    private static readonly HashSet<string> AllowedIntents = ["confirm"];

    public static SemanticFeedback Decide(SemanticInteraction interaction)
    {
        var accepted = AllowedIntents.Contains(interaction.Intent.Name);
        return new SemanticFeedback(
            interaction.Context.CorrelationId,
            accepted ? FeedbackKind.Accepted : FeedbackKind.Rejected,
            accepted
                ? "Host policy accepted this fixture for further handling; no operation was executed."
                : "Host policy rejected this fixture; no operation was executed.");
    }
}
