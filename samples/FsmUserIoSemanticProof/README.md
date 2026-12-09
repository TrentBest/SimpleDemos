# FSM_UserIO Semantic Interaction Proof

This .NET 10 consumer compiles against the current FSM_UserIO development project source. It is a SimpleDemos-owned fixture adapter and host-policy example; the semantic contracts remain owned by FSM_UserIO.

## Run locally

Clone [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO/tree/development) into the `dependencies/FSM_UserIO` directory at the SimpleDemos repository root, then run:

```powershell
dotnet run --project samples/FsmUserIoSemanticProof/FsmUserIoSemanticProof.csproj --configuration Release
```

The bounded fixtures translate keyboard Enter and pointer primary-click descriptions into the same semantic intent. A Delete fixture is rejected by a separate host policy. The executable checks correlation preservation, source evidence, feedback, and the descriptive—not authorizing—nature of an `Act` capability.

## Evidence and limits

- **Compiled proof:** this is a real .NET consumer of the FSM_UserIO development project, not a browser imitation of the assembly.
- **Adapter boundary:** keyboard and pointer values are deterministic fixtures. No live browser-to-.NET transport or native device acquisition is implemented.
- **Policy boundary:** the allowlist is owned by this sample's host. FSM_UserIO does not authorize or execute the request.
- **No side effects:** accepted feedback means only that this illustrative host policy accepted the interaction for further handling.
- **Package compatibility:** the expanded semantic interaction contracts are not in the published `0.1.0-alpha.1` package. This sample intentionally uses the development source.

The `userio-semantic-proof` workflow checks out FSM_UserIO's `development` ref, records the resolved 40-character dependency SHA, compiles and runs this consumer, and uploads a machine-readable proof manifest containing that SHA.
