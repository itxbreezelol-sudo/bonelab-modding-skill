# BoneMenu (BoneLib 3.x)

BoneMenu is BoneLib's in-game menu. It is opened from a button BoneLib adds to the player's preferences panel. `using BoneLib.BoneMenu;`

Checked against the BoneLib 3.2.2 source; not tried in game.

## Contents
- Old API vs current
- How pages work
- Creating pages
- Elements and their exact behaviour
- Full example
- Saving values with MelonPreferences
- Changing things at runtime
- Dynamic pages (lists that change)
- Dialogs
- Menu events
- Design advice
- Common mistakes

## Old API vs current

BoneLib 3.0 rewrote BoneMenu. `MenuManager.CreateCategory`, `MenuCategory`, `CreateFunctionElement` and `CreateBoolElement` are 2.x code and will not compile.

| 2.x (dead) | 3.x |
|---|---|
| `MenuManager.CreateCategory("X", color)` | `Page.Root.CreatePage("X", color)` |
| `category.CreateFunctionElement(...)` | `page.CreateFunction(...)` |
| `category.CreateBoolElement(...)` | `page.CreateBool(...)` |
| `category.CreateSubPanel(...)` | `page.CreatePage(...)` |

## How pages work

- `Page.Root` is the top page, named "BoneMenu", created by BoneLib with a limit of 10 elements. Every mod adds its page to it.
- A page holds **elements**. A child page is reached through a `PageLinkElement` on the parent.
- A page with `maxElements > 0` moves overflow into **index pages** that the player flips through. With `0` (the default) everything stays on one page.
- BoneLib loads before your mod, so `Page.Root` exists in your `OnInitializeMelon`.

## Creating pages

```csharp
Page Page.CreatePage(string name, Color color, int maxElements = 0, bool createLink = true);
```

Calling it again with the same name returns the existing child. That lookup works by searching the parent's links, so a page made with `createLink: false` is not found, and each call makes another one. Keep a reference to such pages in a field.

`parent["name"]` returns the linked child with that name, and returns **the parent itself** when there is none. Use `TryGetChildPage` when you need to know:

```csharp
if (Page.Root.TryGetChildPage("My Mod", out Page existing))
    existing.RemoveAll();
```

Build pages once in `OnInitializeMelon`. Rebuilding on every level load is unnecessary.

## Elements

Argument order matters: for numbers it is **start, increment, min, max**.

```csharp
page.CreateFunction(string name, Color color, Action callback);
page.CreateBool  (string name, Color color, bool start, Action<bool> callback);
page.CreateInt   (string name, Color color, int start, int increment, int min, int max, Action<int> callback);
page.CreateFloat (string name, Color color, float start, float increment, float min, float max, Action<float> callback);
page.CreateEnum  (string name, Color color, Enum start, Action<Enum> callback);
page.CreateString(string name, Color color, string start, Action<string> callback);
page.CreatePageLink(Page target);
```

Each returns the element object.

| Element | Behaviour from the source |
|---|---|
| `FunctionElement` | Runs the callback when pressed. Has an optional `Logo` texture |
| `BoolElement` | Toggle; callback receives the new value |
| `IntElement`, `FloatElement` | Plus/minus buttons; the value is clamped to min and max, then the callback runs |
| `EnumElement` | Each press moves to the next enum value and wraps around (`GetNext()`) |
| `StringElement` | Text box with an on-screen keyboard. Submitting text sets `Value`; the callback runs from `OnElementSelected`. To react to every change, use `OnElementChanged` (below) |
| `PageLinkElement` | Opens `LinkedPage`; takes the target page's name and colour at creation |

Callbacks are invoked inside BoneLib's safe wrapper, so an exception is logged and the menu keeps working.

To read a string as soon as it is typed:

```csharp
StringElement label = page.CreateString("Label", Color.white, "default", v => { });
label.OnElementChanged += () => LoggerInstance.Msg(label.Value);
```

`OnElementChanged` is a plain delegate field the menu itself also uses, so always add with `+=`, never assign with `=`. It also fires when the name, colour or tooltip changes.

## Full example

```csharp
using System;
using BoneLib.BoneMenu;
using UnityEngine;

public enum Difficulty { Easy, Normal, Hard }

internal static class MyMenu
{
    public static void Build()
    {
        Page root = Page.Root.CreatePage("My Mod", Color.green);

        BoolElement enabled = root.CreateBool("Enabled", Color.white, true, v => { });
        enabled.SetTooltip("Turns the whole mod on or off");

        root.CreateFloat("Force", Color.white, 1f, 0.25f, 0f, 5f, v => { });
        root.CreateInt("Count", Color.white, 3, 1, 1, 10, v => { });
        root.CreateEnum("Difficulty", Color.yellow, Difficulty.Normal,
            v => { Difficulty d = (Difficulty)v; });
        root.CreateString("Label", Color.white, "default", v => { });

        Page danger = root.CreatePage("Danger zone", Color.red);
        danger.CreateFunction("Reset settings", Color.red, () =>
            Menu.DisplayDialog("Reset?", "This restores all defaults.",
                Dialog.WarningIcon,
                confirmAction: () => { },
                denyAction: () => { }));
    }
}
```

## Saving values with MelonPreferences

BoneMenu stores nothing. Create the preference first, use it as the start value, and save in the callback:

```csharp
using BoneLib.BoneMenu;
using MelonLoader;
using UnityEngine;

public enum Mode { Off, Normal, Extreme }

internal static class Settings
{
    private static MelonPreferences_Category _category;
    private static MelonPreferences_Entry<bool> _enabled;
    private static MelonPreferences_Entry<float> _force;
    private static MelonPreferences_Entry<Mode> _mode;

    public static void Init()
    {
        _category = MelonPreferences.CreateCategory("MyMod");
        _enabled = _category.CreateEntry("Enabled", true);
        _force = _category.CreateEntry("Force", 1f);
        _mode = _category.CreateEntry("Mode", Mode.Normal);

        Page page = Page.Root.CreatePage("My Mod", Color.green);
        page.CreateBool("Enabled", Color.white, _enabled.Value, v => { _enabled.Value = v; Save(); });
        page.CreateFloat("Force", Color.white, _force.Value, 0.5f, 0f, 10f, v => { _force.Value = v; Save(); });
        page.CreateEnum("Mode", Color.white, _mode.Value, v => { _mode.Value = (Mode)v; Save(); });
    }

    private static void Save() => _category.SaveToFile(false);
}
```

## Changing things at runtime

| What | How | Note |
|---|---|---|
| Name, colour | `ElementName`, `ElementColor` | Display updates |
| Tooltip | `SetTooltip(text)` or `ElementTooltip` | Shows an info button that opens a dialog |
| Value | `Value` on typed elements | Updates the display but **does not call the callback** and does not clamp. Apply the effect yourself |
| Limits | `MinValue`, `MaxValue` | Setting one clamps the current value |
| Step | `IncrementValue` | |
| Press plus/minus in code | `Increment()`, `Decrement()` | These clamp and do call the callback |
| Style | `SetProperty(ElementProperties.NoBorder)` | Flags: `Default`, `NoBorder`, `Passwor` (spelled that way in BoneLib) |
| Page look | `Name`, `Color`, `Logo`, `Background`, `BackgroundOpacity` (0 to 1), `ElementSpacing` | `Background = null` restores the default grid |
| Remove elements | `page.Remove(element)`, `page.RemoveAll()` | |
| Remove a page | `Menu.DestroyPage(childPage)` | If it is open, the menu goes to its parent |
| Navigate | `Menu.OpenPage(page)`, `Menu.OpenParentPage()`, `Menu.NextPage()`, `Menu.PreviousPage()` | Never pass null to `OpenPage` |

## Dynamic pages (lists that change)

For a list such as "guns in my hands" or "saved positions", keep the page and refill it:

```csharp
using System.Collections.Generic;
using BoneLib.BoneMenu;
using UnityEngine;

internal static class Positions
{
    private static Page _list;
    private static readonly List<Vector3> _saved = new List<Vector3>();

    public static void Build(Page parent)
    {
        parent.CreateFunction("Save position", Color.white, () =>
        {
            _saved.Add(new Vector3(0f, 0f, 0f)); // use Player.Head.position in a real mod
            Refresh();
        });
        _list = parent.CreatePage("Saved", Color.yellow, maxElements: 0);
    }

    private static void Refresh()
    {
        _list.RemoveAll();
        for (int i = 0; i < _saved.Count; i++)
        {
            int index = i; // capture a copy, not the loop variable
            _list.CreateFunction($"Position {index + 1}", Color.white,
                () => MelonLoader.MelonLogger.Msg($"Position {index + 1}: {_saved[index]}"));
        }
    }
}
```

The buttons here only log. Moving the player needs the rig's own teleport, not a transform; find it in ILSpy before adding it.

## Dialogs

```csharp
Menu.DisplayDialog(string title, string message, Texture2D icon = null,
    Action confirmAction = null, Action denyAction = null);
Menu.DisplayDialog(DialogData data);
```

```csharp
Menu.DisplayDialog(new DialogData
{
    Title = "Delete saves?",
    Message = "This cannot be undone.",
    Icon = Dialog.ErrorIcon,
    Primary = Dialog.DefaultPrimaryColor,
    Secondary = Dialog.DefaultSecondaryColor,
    Confirm = () => { },
    Deny = () => { }
});
```

With `DialogData`, **set both colours**: the overload always applies them, and an unset `Color` is transparent black. Built-in icons: `Dialog.ErrorIcon`, `WarningIcon`, `InfoIcon`, `QuestionIcon`. Keep titles short. Use a dialog for anything destructive.

## Menu events

```csharp
Menu.OnPageOpened += page => { };   // also OnPageCreated, OnPageUpdated, OnPageRemoved
Dialog.OnDialogOpened += dialog => { };
FloatElement.OnValueChanged += (element, value) => { };
IntElement.OnValueChanged += (element, value) => { };
```

`OnPageOpened` is handy for refreshing a list only when the player looks at it:

```csharp
Menu.OnPageOpened += opened =>
{
    if (opened.Name == "Saved") { /* refill the page here */ }
};
```

Don't call `RemoveAll` and refill from `OnPageUpdated`: adding elements updates the page again and recurses.

## Design advice

- One top-level page per mod, in one colour. Put rare or destructive options on a sub-page.
- Short names; the panel is narrow. Put explanations in tooltips.
- Start every toggle from the saved preference so the menu never lies.
- Choose increments that reach the useful range in a few presses; a player presses each step with a VR hand.

## Common mistakes

| Symptom | Cause |
|---|---|
| Toggle shows the wrong state after restart | Start value hard-coded instead of the preference |
| Changing `Value` from code does nothing in game | The callback does not run; apply the effect too |
| Number jumps straight to max | Increment, min and max passed in the wrong order |
| Duplicate pages | Page created with `createLink: false` and recreated |
| Dialog invisible | `DialogData` without colours |
| Every list button does the last item | Loop variable captured by the lambda; copy it first |
