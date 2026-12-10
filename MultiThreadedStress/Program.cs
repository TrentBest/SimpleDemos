using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Reflection;
using TheSingularityWorkshop.FSM_API;

const string CsvPath = "multithreaded_stress.csv";

var options = Options.Parse(args);
if (options.Help)
{
    Options.PrintHelp();
    return;
}

Console.WriteLine("SimpleDemos — FSM_API multithreaded stress");
Console.WriteLine($"Runtime: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"OS: {RuntimeInformation.OSDescription}");
Console.WriteLine($"Logical processors: {Environment.ProcessorCount}");
Console.WriteLine($"Workers: {options.Workers}; max parallelism: {options.Concurrency}; iterations per worker: {options.Iterations}; warm-up iterations: {options.WarmupIterations}; lifecycle cycles: {options.LifecycleCycles}; trials: {options.Trials}");
Console.WriteLine();
Console.WriteLine("FSM_API updates remain serialized on one designated owner thread; only non-FSM control workloads use Parallel.For.");
Console.WriteLine("The lifecycle probe is serial and exercises create, update, transition, exit, and destruction.");
Console.WriteLine();

var buildConfiguration = Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration ?? "unknown";
var sourceRef = Environment.GetEnvironmentVariable("GITHUB_REF") ?? "local";
var sourceCommit = Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "unknown";
Console.WriteLine($"Build configuration: {buildConfiguration}");
Console.WriteLine($"Source ref: {sourceRef}; commit: {sourceCommit}");

var internalApiDiagnostics = new ConcurrentQueue<string>();
// FSM_API routes informational registration notices and update-tick threshold warnings through this event too.
// The synthetic Exception attached to a registration notice is not itself a failure.
void CaptureInternalApiDiagnostic(string message, Exception exception)
{
    var detail = exception is null
        ? message
        : $"{message} | {exception.GetType().FullName}: {exception.Message}";
    var isRegistrationNotice = message.EndsWith(" newly registered.", StringComparison.OrdinalIgnoreCase);
    var isPerformanceWarning = message.Contains("tick took", StringComparison.OrdinalIgnoreCase) &&
        message.Contains("Threshold:", StringComparison.OrdinalIgnoreCase);
    var severity = isRegistrationNotice ? "INFO" : isPerformanceWarning ? "WARNING" : "ERROR";
    internalApiDiagnostics.Enqueue($"{severity} | {detail.Replace(Environment.NewLine, " | ")}");
}
FSM_API.Error.OnInternalApiError += CaptureInternalApiDiagnostic;

var cleanupSelfTestsPassed = RunCleanupPathSelfTests(options.Concurrency);

bool RunCleanupPathSelfTests(int maxParallelism)
{
    RunFailureCleanupSelfTest();
    RunCancellationCleanupSelfTest(maxParallelism);
    Console.WriteLine("Failure/cancellation cleanup probes: PASS (expected failure caught, canceled workers joined, FSM contexts exited and invalidated).");
    return true;
}

void RunFailureCleanupSelfTest()
{
    const string expectedFailureMessage = "Expected MultiThreadedStress cleanup-path failure injection.";
    var group = $"MTS_FailureCleanup_{Guid.NewGuid():N}";
    var definition = $"{group}_Worker";
    var context = new WorkerContext("failure-cleanup");
    var expectedFailureObserved = false;

    FSM_API.Create.CreateProcessingGroup(group);
    try
    {
        FSM_API.Create.CreateFiniteStateMachine(definition, 1, group)
            .State("Active", OnEnter, OnUpdate, OnExit)
            .BuildDefinition();
        context.Status = FSM_API.Create.CreateInstance(definition, context, group);
        FSM_API.Interaction.Update(group);
        throw new InvalidOperationException(expectedFailureMessage);
    }
    catch (InvalidOperationException exception) when (exception.Message == expectedFailureMessage)
    {
        expectedFailureObserved = true;
    }
    finally
    {
        FSM_API.Interaction.RemoveProcessingGroup(group);
    }

    if (!expectedFailureObserved || context.IsValid ||
        Interlocked.Read(ref context.EnterCount) != 1 ||
        Interlocked.Read(ref context.ExitCount) != 1)
        throw new InvalidOperationException("Failure-path cleanup probe did not stop and invalidate its FSM instance.");
}

void RunCancellationCleanupSelfTest(int maxParallelism)
{
    var group = $"MTS_CancellationCleanup_{Guid.NewGuid():N}";
    var definition = $"{group}_Worker";
    var context = new WorkerContext("cancellation-cleanup");
    var cancellationObserved = false;

    FSM_API.Create.CreateProcessingGroup(group);
    try
    {
        FSM_API.Create.CreateFiniteStateMachine(definition, 1, group)
            .State("Active", OnEnter, OnUpdate, OnExit)
            .BuildDefinition();
        context.Status = FSM_API.Create.CreateInstance(definition, context, group);
        FSM_API.Interaction.Update(group);

        using var cancellation = new CancellationTokenSource();
        try
        {
            Parallel.For(0, 100_000, new ParallelOptions
            {
                MaxDegreeOfParallelism = maxParallelism,
                CancellationToken = cancellation.Token
            }, iteration =>
            {
                if (iteration == 0)
                    cancellation.Cancel();
                Thread.SpinWait(256);
            });
        }
        catch (OperationCanceledException)
        {
            cancellationObserved = true;
        }
    }
    finally
    {
        // Parallel.For has joined/stopped its workers before this FSM cleanup runs.
        FSM_API.Interaction.RemoveProcessingGroup(group);
    }

    if (!cancellationObserved || context.IsValid ||
        Interlocked.Read(ref context.EnterCount) != 1 ||
        Interlocked.Read(ref context.ExitCount) != 1)
        throw new InvalidOperationException("Cancellation-path cleanup probe did not stop workers and invalidate its FSM instance.");
}

var rows = new List<TrialRow>();

// Warm-up is independently configurable and excluded from measured CSV rows.
var warmupOptions = options with { Iterations = options.WarmupIterations };
var warmupRows = new[]
{
    RunTrial(Scenario.SerialSharedGroup, warmupOptions, trial: 0, isWarmup: true),
    RunTrial(Scenario.SerialIndependentGroups, warmupOptions, trial: 0, isWarmup: true),
    RunTrial(Scenario.RepeatedCreateDestroy, warmupOptions, trial: 0, isWarmup: true),
    RunTrial(Scenario.ParallelControlIndependentCounters, warmupOptions, trial: 0, isWarmup: true),
    RunTrial(Scenario.ParallelControlSharedCounter, warmupOptions, trial: 0, isWarmup: true)
};
if (warmupRows.Any(row => !row.CorrectnessPassed))
    Environment.ExitCode = 1;

for (var trial = 1; trial <= options.Trials; trial++)
{
    rows.Add(RunTrial(Scenario.SerialSharedGroup, options, trial, isWarmup: false));
    rows.Add(RunTrial(Scenario.SerialIndependentGroups, options, trial, isWarmup: false));
    rows.Add(RunTrial(Scenario.RepeatedCreateDestroy, options, trial, isWarmup: false));
    rows.Add(RunTrial(Scenario.ParallelControlIndependentCounters, options, trial, isWarmup: false));
    rows.Add(RunTrial(Scenario.ParallelControlSharedCounter, options, trial, isWarmup: false));
}

WriteCsv(CsvPath, rows);
PrintSummary(rows);
if (rows.Any(row => !row.CorrectnessPassed))
    Environment.ExitCode = 1;
var processDiagnostics = internalApiDiagnostics.ToArray();
var processErrors = processDiagnostics.Count(diagnostic => diagnostic.StartsWith("ERROR |", StringComparison.Ordinal));
var processWarnings = processDiagnostics.Count(diagnostic => diagnostic.StartsWith("WARNING |", StringComparison.Ordinal));
var processInfo = processDiagnostics.Length - processErrors - processWarnings;
Console.WriteLine();
Console.WriteLine($"FSM_API diagnostic totals: INFO={processInfo}; WARNING={processWarnings}; ERROR={processErrors}");
foreach (var diagnostic in processDiagnostics.Where(diagnostic =>
    diagnostic.StartsWith("ERROR |", StringComparison.Ordinal) ||
    diagnostic.StartsWith("WARNING |", StringComparison.Ordinal)).Take(25))
    Console.WriteLine($"  {diagnostic}");
if (processErrors > 0)
    Environment.ExitCode = 1;
Console.WriteLine();
Console.WriteLine($"Raw trial data: {Path.GetFullPath(CsvPath)}");

TrialRow RunTrial(Scenario scenario, Options config, int trial, bool isWarmup)
{
    var setupWatch = Stopwatch.StartNew();
    var diagnosticStart = internalApiDiagnostics.Count;
    var runId = Guid.NewGuid().ToString("N")[..8];
    var workers = new WorkerContext[config.Workers];

    if (scenario == Scenario.SerialSharedGroup)
    {
        var group = $"MTS_Serial_{runId}";
        FSM_API.Create.CreateProcessingGroup(group);
        try
        {
            var definition = $"MTS_Worker_{runId}";
            FSM_API.Create.CreateFiniteStateMachine(definition, 1, group)
                .State("Active", null, OnUpdate, null)
                .BuildDefinition();

            for (var i = 0; i < workers.Length; i++)
            {
                workers[i] = new WorkerContext($"worker-{i}");
                workers[i].Status = FSM_API.Create.CreateInstance(definition, workers[i], group);
            }

            setupWatch.Stop();
            var allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
            var watch = Stopwatch.StartNew();
            string? executionError = null;
            try
            {
                for (var iteration = 0; iteration < config.Iterations; iteration++)
                    FSM_API.Interaction.Update(group);
            }
            catch (Exception exception)
            {
                executionError = exception.ToString().Replace(Environment.NewLine, " | ");
            }
            watch.Stop();
            var allocated = Math.Max(0, GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore);
            return BuildRow(scenario, config, trial, isWarmup, setupWatch.Elapsed.TotalMilliseconds,
                watch.Elapsed, allocated, workers, checked((long)config.Workers * config.Iterations), executionError, diagnosticStart);
        }
        finally
        {
            // RemoveProcessingGroup destroys the instances/definition and runs OnExit.
            // Cleanup happens only after the measured update path has stopped.
            FSM_API.Interaction.RemoveProcessingGroup(group);
        }
    }
    else if (scenario == Scenario.SerialIndependentGroups)
    {
        var groups = new string[config.Workers];
        var createdGroups = new List<string>(config.Workers);
        try
        {
            for (var i = 0; i < workers.Length; i++)
            {
                groups[i] = $"MTS_Independent_{runId}_{i}";
                var definition = $"MTS_Worker_{runId}_{i}";
                FSM_API.Create.CreateProcessingGroup(groups[i]);
                createdGroups.Add(groups[i]);
                FSM_API.Create.CreateFiniteStateMachine(definition, 1, groups[i])
                    .State("Active", null, OnUpdate, null)
                    .BuildDefinition();

                workers[i] = new WorkerContext($"worker-{i}");
                workers[i].Status = FSM_API.Create.CreateInstance(definition, workers[i], groups[i]);
            }

            setupWatch.Stop();
            var allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
            var watch = Stopwatch.StartNew();
            string? executionError = null;
            try
            {
                // FSM_API's central registry is owned by one designated update thread.
                // Keep every FSM_API.Update call on this thread; only non-FSM controls use Parallel.For.
                for (var iteration = 0; iteration < config.Iterations; iteration++)
                    for (var workerIndex = 0; workerIndex < config.Workers; workerIndex++)
                        FSM_API.Interaction.Update(groups[workerIndex]);
            }
            catch (Exception exception)
            {
                executionError = exception.ToString().Replace(Environment.NewLine, " | ");
            }
            watch.Stop();
            var allocated = Math.Max(0, GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore);
            return BuildRow(scenario, config, trial, isWarmup, setupWatch.Elapsed.TotalMilliseconds,
                watch.Elapsed, allocated, workers, checked((long)config.Workers * config.Iterations), executionError, diagnosticStart);
        }
        finally
        {
            // All FSM updates are complete before the designated owner thread cleans up the groups.
            foreach (var group in createdGroups)
                FSM_API.Interaction.RemoveProcessingGroup(group);
        }
    }
    else if (scenario == Scenario.RepeatedCreateDestroy)
    {
        var lifecycleTotals = new WorkerContext("lifecycle-aggregate");
        setupWatch.Stop();
        var allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
        var watch = Stopwatch.StartNew();
        string? executionError = null;
        try
        {
            for (var cycle = 0; cycle < config.LifecycleCycles; cycle++)
            {
                var group = $"MTS_Lifecycle_{runId}_{cycle}";
                var definition = $"MTS_LifecycleWorker_{runId}_{cycle}";
                var cycleContext = new WorkerContext($"lifecycle-{cycle}");
                FSM_API.Create.CreateProcessingGroup(group);
                try
                {
                    FSM_API.Create.CreateFiniteStateMachine(definition, 1, group)
                        .State("Active", OnEnter, OnLifecycleUpdate, OnExit)
                        .State("Completed", OnTransitionEnter, null, OnTransitionExit)
                        .WithInitialState("Active")
                        .Transition("Active", "Completed", ShouldTransitionToCompleted)
                        .BuildDefinition();
                    cycleContext.Status = FSM_API.Create.CreateInstance(definition, cycleContext, group);
                    // First tick evaluates the transition and marks the target state as not-yet-entered.
                    // The next tick executes the target state's OnEnter callback.
                    FSM_API.Interaction.Update(group);
                    FSM_API.Interaction.Update(group);
                    if (cycleContext.Status.CurrentState != "Completed")
                        throw new InvalidOperationException($"Expected lifecycle FSM to reach Completed; observed '{cycleContext.Status.CurrentState}'.");
                }
                finally
                {
                    FSM_API.Interaction.RemoveProcessingGroup(group);
                    // RemoveProcessingGroup invalidates the FSM context. Aggregate only
                    // its completed callback evidence, then discard that context.
                    Interlocked.Add(ref lifecycleTotals.DataValue, Interlocked.Read(ref cycleContext.DataValue));
                    Interlocked.Add(ref lifecycleTotals.EnterCount, Interlocked.Read(ref cycleContext.EnterCount));
                    Interlocked.Add(ref lifecycleTotals.ExitCount, Interlocked.Read(ref cycleContext.ExitCount));
                    Interlocked.Add(ref lifecycleTotals.TransitionEnterCount, Interlocked.Read(ref cycleContext.TransitionEnterCount));
                    Interlocked.Add(ref lifecycleTotals.CompletedExitCount, Interlocked.Read(ref cycleContext.CompletedExitCount));
                }
            }
        }
        catch (Exception exception)
        {
            executionError = exception.ToString().Replace(Environment.NewLine, " | ");
        }
        watch.Stop();
        var allocated = Math.Max(0, GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore);
        workers[0] = lifecycleTotals;
        for (var i = 1; i < workers.Length; i++)
            workers[i] = new WorkerContext($"worker-{i}");
        return BuildRow(scenario, config, trial, isWarmup, setupWatch.Elapsed.TotalMilliseconds,
            watch.Elapsed, allocated, workers, config.LifecycleCycles, executionError, diagnosticStart);
    }
    else if (scenario == Scenario.ParallelControlIndependentCounters)
    {
        for (var i = 0; i < workers.Length; i++)
            workers[i] = new WorkerContext($"worker-{i}");

        setupWatch.Stop();
        var allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
        var watch = Stopwatch.StartNew();
        string? executionError = null;
        try
        {
            Parallel.For(0, config.Workers, new ParallelOptions { MaxDegreeOfParallelism = config.Concurrency }, workerIndex =>
            {
                var worker = workers[workerIndex];
                for (var iteration = 0; iteration < config.Iterations; iteration++)
                    ExecutePayload(worker);
            });
        }
        catch (Exception exception)
        {
            executionError = exception.ToString().Replace(Environment.NewLine, " | ");
        }
        watch.Stop();
        var allocated = Math.Max(0, GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore);
        return BuildRow(scenario, config, trial, isWarmup, setupWatch.Elapsed.TotalMilliseconds,
            watch.Elapsed, allocated, workers, checked((long)config.Workers * config.Iterations), executionError, diagnosticStart);
    }
    else
    {
        long sharedCounter = 0;
        setupWatch.Stop();
        var allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
        var watch = Stopwatch.StartNew();
        string? executionError = null;
        try
        {
            Parallel.For(0, config.Workers, new ParallelOptions { MaxDegreeOfParallelism = config.Concurrency }, _ =>
            {
                for (var iteration = 0; iteration < config.Iterations; iteration++)
                    Interlocked.Increment(ref sharedCounter);
            });
        }
        catch (Exception exception)
        {
            executionError = exception.ToString().Replace(Environment.NewLine, " | ");
        }
        watch.Stop();
        var allocated = Math.Max(0, GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore);
        // Store the aggregate in one slot so the common correctness gate compares the
        // total operation count without pretending the shared counter is per-worker data.
        workers[0] = new WorkerContext("shared-counter") { DataValue = sharedCounter };
        for (var i = 1; i < workers.Length; i++)
            workers[i] = new WorkerContext($"worker-{i}");
        return BuildRow(scenario, config, trial, isWarmup, setupWatch.Elapsed.TotalMilliseconds,
            watch.Elapsed, allocated, workers, checked((long)config.Workers * config.Iterations), executionError, diagnosticStart);
    }
}

static void OnEnter(IStateContext stateContext)
{
    if (stateContext is not WorkerContext worker)
        throw new InvalidOperationException($"Unexpected FSM context type: {stateContext.GetType().FullName}");
    Interlocked.Increment(ref worker.EnterCount);
}

static void OnExit(IStateContext stateContext)
{
    if (stateContext is not WorkerContext worker)
        throw new InvalidOperationException($"Unexpected FSM context type: {stateContext.GetType().FullName}");
    Interlocked.Increment(ref worker.ExitCount);
}

static void OnLifecycleUpdate(IStateContext stateContext)
{
    OnUpdate(stateContext);
    if (stateContext is not WorkerContext worker)
        throw new InvalidOperationException($"Unexpected FSM context type: {stateContext.GetType().FullName}");
    worker.ShouldComplete = true;
}

static bool ShouldTransitionToCompleted(IStateContext stateContext) =>
    stateContext is WorkerContext worker && worker.ShouldComplete;

static void OnTransitionEnter(IStateContext stateContext)
{
    if (stateContext is not WorkerContext worker)
        throw new InvalidOperationException($"Unexpected FSM context type: {stateContext.GetType().FullName}");
    Interlocked.Increment(ref worker.TransitionEnterCount);
}

static void OnTransitionExit(IStateContext stateContext)
{
    if (stateContext is not WorkerContext worker)
        throw new InvalidOperationException($"Unexpected FSM context type: {stateContext.GetType().FullName}");
    Interlocked.Increment(ref worker.CompletedExitCount);
}

static void ExecutePayload(WorkerContext worker)
{
    var value = Interlocked.Increment(ref worker.DataValue);
    var payload = value.ToString(CultureInfo.InvariantCulture);
    if ((value & 1) == 0)
        _ = Math.Abs(value);
    worker.LastPayloadLength = payload.Length;
}

static void OnUpdate(IStateContext stateContext)
{
    if (stateContext is not WorkerContext worker)
        throw new InvalidOperationException($"Unexpected FSM context type: {stateContext.GetType().FullName}");

    // Preserve the string-backed work that is expected to become a useful comparison
    // point for the future integer-backed FSM_API path.
    ExecutePayload(worker);
}

TrialRow BuildRow(Scenario scenario, Options config, int trial, bool warmup,
    double setupMilliseconds, TimeSpan elapsed, long allocatedBytes, WorkerContext[] workers, long expected,
    string? executionError = null, int diagnosticStart = 0)
{
    var workerCounts = workers.Select(worker => Interlocked.Read(ref worker.DataValue)).ToArray();
    var completed = workerCounts.Sum();
    var workerCountsPassed = scenario switch
    {
        Scenario.ParallelControlSharedCounter or Scenario.RepeatedCreateDestroy =>
            workerCounts[0] == expected && workerCounts.Skip(1).All(count => count == 0),
        _ => workerCounts.All(count => count == config.Iterations)
    };
    var diagnostics = internalApiDiagnostics.Skip(diagnosticStart).ToArray();
    var diagnosticErrors = diagnostics.Count(diagnostic => diagnostic.StartsWith("ERROR |", StringComparison.Ordinal));
    var diagnosticWarnings = diagnostics.Count(diagnostic => diagnostic.StartsWith("WARNING |", StringComparison.Ordinal));
    var lifecyclePassed = scenario != Scenario.RepeatedCreateDestroy ||
        (Interlocked.Read(ref workers[0].EnterCount) == config.LifecycleCycles &&
         Interlocked.Read(ref workers[0].ExitCount) == config.LifecycleCycles &&
         Interlocked.Read(ref workers[0].TransitionEnterCount) == config.LifecycleCycles &&
         Interlocked.Read(ref workers[0].CompletedExitCount) == config.LifecycleCycles);
    var lifecycleEnterCallbacks = scenario == Scenario.RepeatedCreateDestroy ? Interlocked.Read(ref workers[0].EnterCount) : 0;
    var lifecycleActiveExitCallbacks = scenario == Scenario.RepeatedCreateDestroy ? Interlocked.Read(ref workers[0].ExitCount) : 0;
    var stateTransitionCount = scenario == Scenario.RepeatedCreateDestroy ? Interlocked.Read(ref workers[0].TransitionEnterCount) : 0;
    var lifecycleCompletedExitCallbacks = scenario == Scenario.RepeatedCreateDestroy ? Interlocked.Read(ref workers[0].CompletedExitCount) : 0;
    var passed = completed == expected && workerCountsPassed && lifecyclePassed &&
        string.IsNullOrWhiteSpace(executionError) && diagnosticErrors == 0 && cleanupSelfTestsPassed;
    var workerCountEvidence = scenario switch
    {
        Scenario.ParallelControlSharedCounter => $"aggregate:{workerCounts[0]}",
        Scenario.RepeatedCreateDestroy => $"cycles:{workerCounts[0]};enter:{workers[0].EnterCount};activeExit:{workers[0].ExitCount};transitions:{workers[0].TransitionEnterCount};completedExit:{workers[0].CompletedExitCount}",
        _ => string.Join(";", workerCounts.Select((count, index) => $"worker-{index}:{count}"))
    };

    if (!string.IsNullOrWhiteSpace(executionError))
        Console.WriteLine($"EXECUTION FAILURE: {scenario}; {executionError}");
    if (diagnostics.Length > 0)
    {
        var infoCount = diagnostics.Count(diagnostic => diagnostic.StartsWith("INFO |", StringComparison.Ordinal));
        Console.WriteLine($"FSM_API DIAGNOSTICS: {scenario}; info={infoCount}; warnings={diagnosticWarnings}; errors={diagnosticErrors}; samples={string.Join(" || ", diagnostics.Where(diagnostic => !diagnostic.StartsWith("INFO |", StringComparison.Ordinal)).Take(3))}");
    }
    if (scenario == Scenario.RepeatedCreateDestroy && !lifecyclePassed)
        Console.WriteLine($"LIFECYCLE FAILURE: expected active enter/exit, completed transition-enter/exit callbacks all {config.LifecycleCycles:N0}; observed {workers[0].EnterCount:N0}/{workers[0].ExitCount:N0}/{workers[0].TransitionEnterCount:N0}/{workers[0].CompletedExitCount:N0}");
    if (!passed && !warmup)
        Console.WriteLine($"CORRECTNESS FAILURE: {scenario}; expected total {expected:N0}, observed {completed:N0}; per-worker: {workerCountEvidence}");

    if (!warmup)
    {
        if (passed)
        {
            var opsPerSecond = elapsed.TotalSeconds > 0 ? completed / elapsed.TotalSeconds : 0;
            Console.WriteLine($"{scenario,-30} trial {trial}: {elapsed.TotalMilliseconds,10:F2} ms | {opsPerSecond,14:N0} callbacks/s | correctness: PASS");
        }
        else
        {
            Console.WriteLine($"{scenario,-30} trial {trial}: correctness FAIL | raw elapsed {elapsed.TotalMilliseconds:F2} ms retained; performance ineligible");
        }
    }

    return new TrialRow(
        DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture),
        scenario.ToString(), trial, config.Workers,
        scenario is Scenario.SerialSharedGroup or Scenario.SerialIndependentGroups or Scenario.RepeatedCreateDestroy ? 1 : config.Concurrency,
        config.Iterations, config.WarmupIterations, config.LifecycleCycles, expected, completed, workerCountEvidence,
        lifecycleEnterCallbacks, lifecycleActiveExitCallbacks, stateTransitionCount, lifecycleCompletedExitCallbacks,
        cleanupSelfTestsPassed, executionError ?? string.Empty,
        diagnostics.Length, diagnosticErrors, diagnosticWarnings, string.Join(" || ", diagnostics),
        elapsed.TotalMilliseconds, passed && elapsed.TotalSeconds > 0 ? completed / elapsed.TotalSeconds : 0,
        setupMilliseconds, allocatedBytes, passed, passed, RuntimeInformation.FrameworkDescription,
        RuntimeInformation.OSDescription, Environment.ProcessorCount,
        Environment.Version.ToString(), buildConfiguration, sourceRef, sourceCommit, warmup);
}

static void PrintSummary(List<TrialRow> rows)
{
    Console.WriteLine();
    Console.WriteLine("Summary (min / median / max; timing summaries require every trial to pass correctness):");
    foreach (var group in rows.GroupBy(row => row.Scenario))
    {
        var failed = group.Count(row => !row.CorrectnessPassed);
        if (failed > 0)
        {
            Console.WriteLine($"  {group.Key,-30} PERFORMANCE SUPPRESSED — correctness failed in {failed}/{group.Count()} measured trials");
            continue;
        }

        var elapsed = group.Select(row => row.ElapsedMilliseconds).OrderBy(value => value).ToArray();
        var throughput = group.Select(row => row.CallbacksPerSecond).OrderBy(value => value).ToArray();
        var apiWarnings = group.Sum(row => row.InternalApiWarningCount);
        Console.WriteLine($"  {group.Key,-30} elapsed {elapsed[0]:F2} / {Median(elapsed):F2} / {elapsed[^1]:F2} ms | throughput {throughput[0]:N0} / {Median(throughput):N0} / {throughput[^1]:N0} callbacks/s | correctness PASS | API warnings: {apiWarnings}");
    }
}

static double Median(double[] values) => values.Length % 2 == 0
    ? (values[values.Length / 2 - 1] + values[values.Length / 2]) / 2d
    : values[values.Length / 2];

static void WriteCsv(string path, List<TrialRow> rows)
{
    using var writer = new StreamWriter(path, false);
    writer.WriteLine("TimestampUtc,Scenario,Trial,Workers,MaxParallelism,IterationsPerWorker,WarmupIterations,LifecycleCycles,ExpectedCallbacks,CompletedCallbacks,WorkerCompletedCallbacks,LifecycleEnterCallbacks,LifecycleActiveExitCallbacks,StateTransitionCount,LifecycleCompletedExitCallbacks,CleanupSelfTestsPassed,ExecutionError,InternalApiDiagnosticCount,InternalApiErrorCount,InternalApiWarningCount,InternalApiDiagnostics,ElapsedMilliseconds,CallbacksPerSecond,SetupMilliseconds,AllocatedBytes,CorrectnessPassed,PerformanceEligible,Runtime,OS,LogicalProcessors,DotnetVersion,BuildConfiguration,SourceRef,SourceCommit,IsWarmup");
    foreach (var row in rows)
    {
        writer.WriteLine(string.Join(",", new[]
        {
            Csv(row.TimestampUtc), Csv(row.Scenario), row.Trial.ToString(CultureInfo.InvariantCulture),
            row.Workers.ToString(CultureInfo.InvariantCulture), row.MaxParallelism.ToString(CultureInfo.InvariantCulture),
            row.IterationsPerWorker.ToString(CultureInfo.InvariantCulture), row.WarmupIterations.ToString(CultureInfo.InvariantCulture),
            row.LifecycleCycles.ToString(CultureInfo.InvariantCulture),
            row.ExpectedCallbacks.ToString(CultureInfo.InvariantCulture), row.CompletedCallbacks.ToString(CultureInfo.InvariantCulture),
            Csv(row.WorkerCompletedCallbacks),
            row.LifecycleEnterCallbacks.ToString(CultureInfo.InvariantCulture),
            row.LifecycleActiveExitCallbacks.ToString(CultureInfo.InvariantCulture),
            row.StateTransitionCount.ToString(CultureInfo.InvariantCulture),
            row.LifecycleCompletedExitCallbacks.ToString(CultureInfo.InvariantCulture),
            row.CleanupSelfTestsPassed.ToString(), Csv(row.ExecutionError),
            row.InternalApiDiagnosticCount.ToString(CultureInfo.InvariantCulture), row.InternalApiErrorCount.ToString(CultureInfo.InvariantCulture),
            row.InternalApiWarningCount.ToString(CultureInfo.InvariantCulture), Csv(row.InternalApiDiagnostics),
            row.ElapsedMilliseconds.ToString("F4", CultureInfo.InvariantCulture),
            row.CallbacksPerSecond.ToString("F2", CultureInfo.InvariantCulture), row.SetupMilliseconds.ToString("F4", CultureInfo.InvariantCulture),
            row.AllocatedBytes.ToString(CultureInfo.InvariantCulture), row.CorrectnessPassed.ToString(), row.PerformanceEligible.ToString(),
            Csv(row.Runtime), Csv(row.OS), row.LogicalProcessors.ToString(CultureInfo.InvariantCulture),
            Csv(row.DotnetVersion), Csv(row.BuildConfiguration), Csv(row.SourceRef), Csv(row.SourceCommit), row.IsWarmup.ToString()
        }));
    }
}

static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

enum Scenario
{
    SerialSharedGroup,
    SerialIndependentGroups,
    RepeatedCreateDestroy,
    ParallelControlIndependentCounters,
    ParallelControlSharedCounter
}

sealed class WorkerContext : IStateContext
{
    public WorkerContext(string name) => Name = name;
    public long DataValue;
    public long EnterCount;
    public long ExitCount;
    public long TransitionEnterCount;
    public long CompletedExitCount;
    public bool ShouldComplete;
    public int LastPayloadLength;
    public bool IsValid { get; set; } = true;
    public string Name { get; set; }
    public FSMHandle Status { get; set; } = null!;
}

sealed record TrialRow(
    string TimestampUtc, string Scenario, int Trial, int Workers, int MaxParallelism, int IterationsPerWorker, int WarmupIterations, int LifecycleCycles,
    long ExpectedCallbacks, long CompletedCallbacks, string WorkerCompletedCallbacks,
    long LifecycleEnterCallbacks, long LifecycleActiveExitCallbacks, long StateTransitionCount, long LifecycleCompletedExitCallbacks,
    bool CleanupSelfTestsPassed, string ExecutionError,
    int InternalApiDiagnosticCount, int InternalApiErrorCount, int InternalApiWarningCount, string InternalApiDiagnostics, double ElapsedMilliseconds,
    double CallbacksPerSecond, double SetupMilliseconds, long AllocatedBytes, bool CorrectnessPassed, bool PerformanceEligible,
    string Runtime, string OS, int LogicalProcessors, string DotnetVersion, string BuildConfiguration,
    string SourceRef, string SourceCommit, bool IsWarmup);

sealed record Options(int Workers, int Concurrency, int Iterations, int WarmupIterations, int LifecycleCycles, int Trials, bool Help)
{
    public static Options Parse(string[] args)
    {
        var workers = Math.Clamp(Environment.ProcessorCount, 2, 8);
        var concurrency = 0;
        var iterations = 2_000;
        var warmupIterations = 2_000;
        var lifecycleCycles = 100;
        var trials = 3;
        var help = false;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--workers":
                    workers = ReadPositive(args, ref i, "--workers", 1, 64);
                    break;
                case "--concurrency":
                    concurrency = ReadPositive(args, ref i, "--concurrency", 1, 64);
                    break;
                case "--iterations":
                    iterations = ReadPositive(args, ref i, "--iterations", 1, 1_000_000);
                    break;
                case "--warmup-iterations":
                    warmupIterations = ReadPositive(args, ref i, "--warmup-iterations", 1, 1_000_000);
                    break;
                case "--lifecycle-cycles":
                    lifecycleCycles = ReadPositive(args, ref i, "--lifecycle-cycles", 1, 100_000);
                    break;
                case "--trials":
                    trials = ReadPositive(args, ref i, "--trials", 1, 25);
                    break;
                case "--help":
                case "-h":
                    help = true;
                    break;
                default:
                    throw new ArgumentException($"Unknown argument '{args[i]}'. Use --help for usage.");
            }
        }

        if (concurrency == 0)
            concurrency = Math.Min(workers, Math.Clamp(Environment.ProcessorCount, 1, 8));
        if (concurrency > workers)
            throw new ArgumentException("--concurrency cannot exceed --workers.");

        return new Options(workers, concurrency, iterations, warmupIterations, lifecycleCycles, trials, help);
    }

    private static int ReadPositive(string[] args, ref int index, string option, int min, int max)
    {
        if (++index >= args.Length || !int.TryParse(args[index], out var value) || value < min || value > max)
            throw new ArgumentException($"{option} requires an integer from {min} to {max}.");
        return value;
    }

    public static void PrintHelp()
    {
        Console.WriteLine("MultiThreadedStress");
        Console.WriteLine("  dotnet run --project MultiThreadedStress/MultiThreadedStress.csproj -c Release");
        Console.WriteLine("Options:");
        Console.WriteLine("  --workers N             Independent worker contexts/groups (1-64; default: bounded by logical CPU count)");
        Console.WriteLine("  --concurrency N          Max parallelism for non-FSM controls (1-workers; default: min(workers, logical CPUs))");
        Console.WriteLine("  --iterations N           Measured ticks per worker (1-1000000; default: 2000)");
        Console.WriteLine("  --warmup-iterations N    Warm-up ticks per worker (1-1000000; default: 2000)");
        Console.WriteLine("  --lifecycle-cycles N     Repeated serial FSM create/update/destroy cycles (1-100000; default: 100)");
        Console.WriteLine("  --trials N               Measured trials (1-25; default: 3)");
        Console.WriteLine("  --help                   Show this help");
    }
}
