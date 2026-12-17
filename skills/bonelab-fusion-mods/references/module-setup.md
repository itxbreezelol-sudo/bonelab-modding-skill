# Setting up a Fusion module

## Reference the DLL

`LabFusion.dll` sits in `<game>\Mods`.

```xml
<Reference Include="LabFusion" HintPath="$(BONELAB_DIR)\Mods\LabFusion.dll" Private="false" />
```

Don't ship `LabFusion.dll` with your mod.

## Keep Fusion optional

If a method that mentions a Fusion type gets compiled at runtime while Fusion is missing, the mod throws. So the main mod class holds **no Fusion types at all**: not in fields, parameters or method bodies.

```csharp
using System.Runtime.CompilerServices;
using MelonLoader;

[assembly: MelonOptionalDependencies("LabFusion")]

public class Mod : MelonMod
{
    public override void OnInitializeMelon()
    {
        if (FindMelon("LabFusion", "Lakatrazz") != null)
            LoadFusion();
    }

    // Separate and not inlined, so Fusion types are resolved only if this is called.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void LoadFusion() => FusionBridge.Load();
}
```

`FusionBridge` lives in its own file and is the only place that touches `LabFusion`. It talks back to the mod through delegates:

```csharp
internal static class Bridge
{
    // Null in single player. The bridge sets it when Fusion is present.
    public static System.Func<int, bool> SendAbility;
}
```

The feature then reads `if (Bridge.SendAbility == null || !Bridge.SendAbility(id)) PlayLocally(id);`.

## The module class

```csharp
using LabFusion.Network;
using LabFusion.SDK.Modules;

public class MyModule : Module
{
    public override string Name => "My Mod";
    public override string Author => "Author";
    public override System.Version Version => new(1, 0, 0);
    public override System.ConsoleColor Color => System.ConsoleColor.Cyan;

    protected override void OnModuleRegistered()
    {
        ModuleMessageManager.RegisterHandler<AbilityMessage>();
    }
}

public class AbilityMessage : ModuleMessageHandler
{
    protected override void OnHandleMessage(ReceivedMessage received) { }
}

internal static class FusionBridge
{
    public static void Load() => ModuleManager.RegisterModule<MyModule>();
}
```

- Register once, from `OnInitializeMelon`. `ModuleMessageManager.LoadHandlers(assembly)` registers every handler in an assembly; registering a handler twice throws.
- A message is identified by a hash of the **assembly name and the handler's full type name**. Renaming either means old and new builds can't talk. The version isn't part of it, so keep the data layout compatible or rename on purpose.
- A client without your mod ignores your messages silently. Everyone who should see an effect needs the mod.

## Quest and LemonLoader

The Fusion wiki says LemonLoader does not support optional dependencies. A mod that must run on Quest **without** Fusion should build the Fusion code as a second class library, embed that DLL in the main mod as an `EmbeddedResource`, and load it only when Fusion is present:

```csharp
using System.IO;
using System.Reflection;

internal static class EmbeddedModule
{
    public static void Load()
    {
        var self = Assembly.GetExecutingAssembly();
        using Stream stream = self.GetManifestResourceStream("MyMod.Resources.MyModule.dll");
        if (stream == null) return;

        using var memory = new MemoryStream();
        stream.CopyTo(memory);

        Assembly.Load(memory.ToArray())
            .GetType("MyModule.Loader")
            .GetMethod("Load")
            .Invoke(null, null);
    }
}
```

The embedded project needs `public static class Loader { public static void Load() { } }` in namespace `MyModule`. A mod that always requires Fusion can just reference it.

## Common failures

| Symptom | Cause |
|---|---|
| `TypeLoadException` or `FileNotFoundException` naming LabFusion | A Fusion type is reachable from the main class |
| Module never appears in the log | `RegisterModule` not called |
| "was already registered" | Registered twice |
| Effect reaches only some players | The others lack the mod, or have a build with different type names |
