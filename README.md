# ENP Unity Extensions

Install and forget helpers for Unity maintained by **ENPe5v3ldj1nn**.

## What you get
Runtime and Editor modules for Unity mobile projects. Modules that depend on an external SDK
are gated by a scripting define (see [Scripting defines](#scripting-defines)); the rest are
always compiled.

| Module | What it is |
|---|---|
| Language | JSON localization: `LanguageController`, `SetKey` for TMP, plurals, files validator. |
| Window / UI | Window stack (`AbstractUiController`, `AnimatedWindow`, `[UiWindow]`) and UI components: buttons (scale or sink press), sliders, gradients, rounded shapes, scroll, layout, effects. |
| Popup | `PopupController`, `PopupWindow`. |
| Ads | AdMob wrapper with UMP consent, ATT and throttling. Needs `ENP_ADMOB`. |
| Analytics | Vendor-agnostic analytics core with a persisted event queue. |
| Firebase | Firebase Analytics and Crashlytics backend. Needs `ENP_FIREBASE`. |
| Storage | `Storage`, `JsonSerializableBase`, `StorageTemplate`. |
| Pool | `PoolController`, `IPoolService`, `IPoolable`, `PoolConfig`. |
| Timer | `CountdownTimer`, `CountdownTimerUI`. |
| Gestures | `SystemGesturesController`, `BackActionBinder`. |
| Vibration | `VibrationController`. |
| InAppReview | `InAppReviewController` (Google Play In-App Reviews). |
| Helpers | Addressables, AppState, Debug (`Deb`), Fonts, FPS, Sprite2D, Other. |
| Editor | Build Guard, Language Settings, iOS framework linker, Sprite2D / RoundedShape / LiquidEdge tools, TimeScale toolbar. |

Optional integrations with **DOTween** and **UniRx**. An auto-detector on import checks
whether they are present (see [Auto-detector](#auto-detector)).

## Dependencies at a glance

Quick links to grab everything this package can integrate with, so you don't have to hunt each one down separately.


**Newtonsoft Json**
[Unity](https://docs.unity3d.com/Packages/com.unity.nuget.newtonsoft-json@latest)

```
com.unity.nuget.newtonsoft-json
```
**DOTween**
[Asset Store](https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676)


**UniRx**
[OpenUPM](https://openupm.com/packages/com.neuecc.unirx/)
```
com.neuecc.unirx
```

**VContainer**
[GitHub](https://github.com/hadashiA/VContainer)
```
https://github.com/hadashiA/VContainer.git?path=VContainer/Assets/VContainer
```

**Google Play In-App Review**
[GitHub Releases](https://github.com/google/play-in-app-reviews-unity/releases)
```
com.google.play.review
```

**Google Mobile Ads Unity plugin**
[GitHub Releases](https://github.com/googleads/googleads-mobile-unity/releases)


**Firebase Unity SDK**
[Firebase Unity SDK](https://firebase.google.com/download/unity)


**Unity MCP**
[CoplayDev/unity-mcp](https://github.com/CoplayDev/unity-mcp)
```
https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main
```

The package compiles without any optional entry above — related modules stay inactive until you install what you need. See the sections below for step-by-step setup per dependency.

## Install

### Via Git URL
1. In Unity, open **Window -> Package Manager**.
2. Click **+ -> Add package from git URL...**
3. Paste:

```text
https://github.com/ENPe5v3ldj1nn/enp-unity-extensions.git
```

### As classic Assets
You can also copy the needed scripts directly into `Assets/ENP/...` if you do not want to use UPM.

## Package ID
This package uses the UPM id:

```json
"name": "com.enope.unity.extensions"
```

## Scripting defines

| Define | Enables | Who sets it |
|---|---|---|
| `ENP_ADMOB` | Ads module and its integrations | You, in Project Settings -> Player -> Scripting Define Symbols |
| `ENP_FIREBASE` | Firebase module and its integrations | You, same place |
| `ENP_VCONTAINER` | All `*.VContainer` registration assemblies | Automatic, when VContainer (`jp.hadashikick.vcontainer`) is installed |
| `APP_BUILD_RELEASE` | Production ad unit ids, quiet debug logs | [Build Guard](#build-guard) only, per build. **Never add it to Player Settings.** |

## Google Play In-App Reviews
For Android in-app review this package uses the official **Google Play In-App Reviews plugin for Unity** (see [Dependencies at a glance](#dependencies-at-a-glance) for the install link).

You must install this plugin before calling `InAppReviewController` on Android.

### Requirements
- **Unity**: 2021.3 or newer (see `package.json`)
- **Android**: min. SDK **21 (Lollipop)** or higher

When you install the plugin, it will automatically bring in:
- **External Dependency Manager (EDM4U)**
- **Play Core plugin for Unity**
- **Play Common plugin for Unity**

You do not need to install these manually.

## Auto-detector
- On import, you will get a dialog if something is missing.
- You can run it manually anytime from **ENP/Check Dependencies**.
- An option to disable future prompts is available.

## Language System
A lightweight localization system: `LanguageController` loads JSON dictionaries from `Resources`,
`LanguageExtension` puts them into `TMP_Text`, and `LanguageId` identifies languages.

### How it works
- Each language has its own folder inside `Resources/Languages/`, named by `LanguageId.ToFolderName()`.
- A folder may contain any number of JSON files; all of them are merged.
- English (`en_us_english_united_states`) is always loaded first and the selected language on top
  of it, so a key missing from a translation falls back to English.

```text
Assets/Resources/Languages/
  en_us_english_united_states/
    menu.json
    popups.json
  uk_ukrainian/
    menu.json
    popups.json
```

### JSON file format
A value is a string, an array of strings, or a plural object:

```json
{
  "menu_play": "Play",
  "score_label": "Score: {0}",
  "tips": ["Tip one", "Tip two"],
  "hints_left": { "one": "{0} hint left", "other": "{0} hints left" }
}
```

- `{0}`…`{3}` are placeholders; `{{` and `}}` are literal braces.
- Plural forms are the CLDR categories `zero`, `one`, `two`, `few`, `many`, `other`. Each language
  only needs the forms its rules use (e.g. Ukrainian `one`/`few`/`many`, English `one`/`other`);
  `other` is the fallback and should always be present.
- If the same key appears in several files of one language, the last loaded file wins.

### Using localized text in UI
```csharp
title.SetKey("menu_play");
score.SetKey("score_label", points.ToString());
hints.SetPluralKey("hints_left", count);        // {0} = count
tip.SetArrayKey("tips");                         // random item; SetArrayKey(key, index) for a fixed one
string raw = LanguageController.Get("menu_play");
```

A missing key renders as `<key>` so it is visible in testing. A null or empty key clears the text.

### Selecting the language
```csharp
var language = LanguageController.ResolveSelectedLanguage(storedLanguage, wasLaunchedBefore, availableLanguages);
LanguageController.SetLanguage(language);
```

- On first launch the device language is used if available. Otherwise, and on later launches,
  the stored language is used.
- If the exact variant is not available, another variant of the same language is used
  (pt-PT → pt-BR, fr-CA → fr-FR) before falling back to English (`TryResolveAvailable`).
- `SetLanguage` raises `LanguageController.LanguageChanged`; re-apply texts in its handler.
  `FitOnceContentSizeFitter` re-fits automatically after a language change.
- `LanguageId.ToNativeName()` returns the language's own name ("Українська") for pickers.

### Persisting LanguageId
Newtonsoft writes `LanguageId` as its code (`"uk"`, `"pt-BR"`) via `LanguageIdJsonConverter`, and
reads codes, enum names and legacy integers. Unity serialization still stores the integer, so new
languages are always appended at the end of the enum.

### Validation
`LanguageFilesValidator` compares every language folder with English: missing keys, value type and
placeholder mismatches, missing plural forms, invalid JSON, and literal keys used in code
(`SetKey("...")`, `SetPluralKey("...")`, `LanguageController.Get("...")`, …) that English lacks.

- Runs automatically on every Build Guard build: errors fail a Release build, Development only logs.
- Run it manually from the Language Settings window's audit tab ("Validate all language files").

### Custom resources path
If you want a different folder than `Languages/`, set it once at startup:

```csharp
LanguageController.SetResourcesPath("MyLoc");
```

Then place your language folders under `Resources/MyLoc/`.

## Window / UI System
The package provides a small window stack built around `AbstractUiController` and
`AnimatedWindow`. Windows are registered automatically — no manual map to maintain.

### Setup
1. Create your controller by extending `AbstractUiController`:

```csharp
public class UiController : AbstractUiController
{
    public new void Initialize() => base.Initialize();
}
```

2. In the Inspector, assign **Windows Root** (`_windowsRoot`) to the Transform that
   contains your window objects (usually your main Canvas). Leave it empty to scan the
   controller's own children.

### Registering windows
Mark each top-level window type with `[UiWindow]`. On `Initialize()` the controller
scans **Windows Root** and auto-registers every `AnimatedWindow` that carries the
attribute:

```csharp
[UiWindow]
public class MainMenu : AnimatedWindow { }
```

- Opt-in: only attribute-marked types are registered, so nested `AnimatedWindow`
  sub-views stay out of the lookup table.
- Not inherited — each concrete window declares `[UiWindow]` explicitly.
- Registration order follows hierarchy order; it does not affect lookups.

For rare cases (windows outside the root, or not attribute-marked) you may still
override `SetupMap` and call `RegisterWindow(window)` — it is idempotent, so a window
covered by both discovery and a manual call is registered once.

### Opening and querying windows
```csharp
AbstractUiController.ShowExclusive<MainMenu>();          // close others, open this one
AbstractUiController.ShowExclusive<SettingsWindow>(onClose);
var window = AbstractUiController.GetWindow<MultiGameWindow>();

// Disambiguate when several instances of the same type exist, by GameObject name:
var named = AbstractUiController.GetWindow<PopupWindow>("ConfirmPopup");
```

`GetWindow<T>()` returns the exact-type match; if you request a base type and exactly
one subtype is registered, that subtype is returned. Passing a `name` matches the
window's `gameObject.name` directly.

## Ads
AdMob wrapper (`ENP.UnityExtensions.Ads`) with interstitial / rewarded / app open, UMP
consent, ATT and per-session throttling built in. The assembly only compiles when the
project defines **`ENP_ADMOB`** — without it, none of the Ads code (or the GoogleMobileAds
dependency) is part of the build.

### Setup
1. Import the **Google Mobile Ads Unity plugin** (see [Dependencies at a glance](#dependencies-at-a-glance)).
   It brings EDM4U and resolves the native Android/iOS AdMob SDKs.
2. Add the scripting define symbol **`ENP_ADMOB`** (Project Settings → Player → Scripting
   Define Symbols). Do **not** add `APP_BUILD_RELEASE` there: [Build Guard](#build-guard)
   injects it per build when you choose Release. It switches ad units from Google's public
   test ids to your production ids and silences verbose debug logging (`ConsentService`,
   `AdAnalyticsService`).
3. Create an `AdsConfig` asset: **Create → ENP → Ads → Ads Config**. Fill in production ad
   unit ids per platform (interstitial / rewarded / app open) and the UMP/throttling fields;
   test ids are hardcoded and used automatically while `APP_BUILD_RELEASE` is not defined.
4. Set up AdMob's `AndroidManifest.xml` App ID meta-data and the iOS `SKAdNetworkItems` /
   `NSUserTrackingUsageDescription` entries as required by the plugin — this package does not
   generate them.

### Registration (VContainer)
Requires `ENP_VCONTAINER` as well (defined automatically when VContainer is installed;
separate `ENP.UnityExtensions.Ads.VContainer` assembly).

```csharp
builder.RegisterAdsModule(adsConfig);
```

This registers `AdAnalyticsService`, `AdThrottleService`, `ConsentService`, `AdMobService`,
`IosAttAuthorizationRequester` and `AdReadinessCoordinator` as singletons. It does **not**
register an `IAdAnalyticsSink` — `AdAnalyticsService` requires one, so supply it yourself
(see [Ads integration](#ads-integration) below for the built-in Firebase-backed option, or
implement `IAdAnalyticsSink` directly).

You must also register an `IAdSessionState` implementation (app-open ad needs it to know
whether the app is in the foreground) — the package has no default for it.

### Startup flow
```csharp
await _adReadinessCoordinator.WarmupAtStartupAsync();      // UMP consent info, no UI
var isReady = await _adReadinessCoordinator.EnsureAdsReadyAsync(allowUi: true);
// consent flow (shows UI if required) -> ATT prompt -> MobileAds.Initialize -> optional app open init
```

`AdReadinessCoordinator` is the intended single entry point — it sequences consent, ATT and
AdMob initialization so individual ad types don't need to know about that order.

```csharp
_adMobService.ShowInterstitialAd(onShow, placement: "level_complete");
_adMobService.ShowRewardedAd(onShowed, onReward, placement: "extra_life");
_adMobService.PreloadInterstitial();
_adMobService.PreloadRewarded();
```

`ConsentService.SetEditorAdsEnabled(true)` bypasses consent/ATT/init entirely in the Editor
(mock interstitial, `IsAdsReady` reports `true`) so you can iterate without waiting on the
UMP/AdMob SDK.

## Analytics
The analytics core (`ENP.UnityExtensions.Analytics`) is vendor-agnostic: it knows nothing
about Firebase. A backend is plugged in separately.

### What the core does
- Queues events logged before the backend is ready and **persists** that queue, so events
  from the very first session survive an app restart (capped at 200 events).
- Appends common parameters to every event via `IAnalyticsCommonParamsProvider`
  (`app_version` and `session_number` ship built in; add your own for A/B group and similar).
- Owns the per-install session counter (`AnalyticsSessionCounter`, stored via `Storage`).

```csharp
_analyticsService.BeginSession();

_analyticsService.LogEvent("level_completed",
    new AnalyticsParam("level", 12),
    new AnalyticsParam("duration_seconds", 41.5f));

_analyticsService.LogScreenView("MainMenu");
```

Project-specific common parameters:

```csharp
public sealed class AbGroupCommonParamsProvider : IAnalyticsCommonParamsProvider
{
    public void AppendParams(IList<AnalyticsParam> destination)
    {
        destination.Add(new AnalyticsParam("ab_group", ABController.AnalyticsGroup));
    }
}
```

Register it as `IAnalyticsCommonParamsProvider` and it is applied to every event. An event
parameter with the same key always wins over a common one.

### Firebase setup
1. Import the Firebase Unity SDK (`FirebaseAnalytics.unitypackage`, `FirebaseCrashlytics.unitypackage`)
   and add `google-services.json` / `GoogleService-Info.plist` to the project.
2. Add the scripting define symbol **`ENP_FIREBASE`** (Project Settings → Player → Scripting Define Symbols).
   Without it the Firebase assemblies are excluded from compilation entirely.
3. Register the module and call `BeginSession()` once at startup.

`FirebaseBootstrap` runs `CheckAndFixDependenciesAsync` once for both analytics and Crashlytics,
and resumes on the main thread. User ids, user properties and Crashlytics custom keys set before
initialization completes are cached and applied as soon as it does. String parameter values are
truncated to Firebase's 100-character limit; events are capped at 25 parameters.

### Registration (VContainer)
```csharp
builder.RegisterAnalyticsModule();

#if ENP_FIREBASE
builder.RegisterFirebaseAnalyticsBackend();
#else
builder.RegisterNullAnalyticsBackend();
#endif

builder.Register<IAnalyticsCommonParamsProvider, AbGroupCommonParamsProvider>(Lifetime.Singleton);
```

Then, at startup:

```csharp
_analyticsService.BeginSession();
_crashReporter.Initialize();
```

### Ads integration
With the Ads module present (`ENP_ADMOB`), `AnalyticsAdSink` forwards `IAdAnalyticsSink`
callbacks into `AnalyticsService`:

```csharp
builder.RegisterAdsModule(adsConfig);
builder.Register<IAdAnalyticsSink, AnalyticsAdSink>(Lifetime.Singleton);
```

It emits `ad_offer_shown`, `ad_load_failed`, `ad_clicked`, `ad_show_failed`,
`ad_reward_granted`, `ad_retry_stopped`, `ad_load_skipped_throttled` and `ad_load_expired`.

---

## Build Guard

Release vs Development is decided in one place: a dialog shown when you press Build. Code
never has to guess from Unity's Development Build checkbox.

`Editor/BuildGuard/` registers `BuildPlayerWindow.RegisterBuildPlayerHandler`. A build started
from the Build window asks **Release / Development / Cancel**, then:

- **Release** adds the define `APP_BUILD_RELEASE` to that build only
  (`BuildPlayerOptions.extraScriptingDefines`). **Development** adds nothing.
- Every `IBuildGuardProjectAdapter` found in the project runs, ordered by `Order`:
  `Validate`, `Apply`, build, then `Restore`. An adapter needs a public parameterless
  constructor.
  - `LanguageFilesBuildGuardAdapter` (built in) validates language files: Release aborts on
    errors, Development only logs.
  - A project can add its own, for example one that turns off debug logging and DOTween
    debug mode in Release.

### Using it in code

```csharp
#if APP_BUILD_RELEASE
    // production-only values: ad unit ids, release analytics
#else
    // test values
#endif
```

Do not use `Debug.isDebugBuild`, `Application.isEditor` or the Development Build checkbox to
choose between release and test behavior. They do not follow the dialog choice: a build made
as "Development" in the dialog can still have the checkbox off.

### Never add `APP_BUILD_RELEASE` to Player Settings

A define in Player Settings is always on, so every build would behave as Release whatever you
pick in the dialog. If it ends up there anyway (hand edit, merge, copied define list),
`BuildGuardScriptingDefineGuard` removes it on editor load and before each build, and logs a
warning.

### Settings

Stored per project in `ProjectSettings/BuildGuardSettings.asset`.

| Field | Default | Meaning |
|---|---|---|
| `_askEveryBuild` | true | Show the dialog on every build. When false, the last choice is reused silently. |
| `_restoreStateAfterBuild` | true | Run adapters' `Restore` after the build. |
| `_defaultInteractiveMode` | Development | Used only when the dialog is off and the settings file does not exist yet. |
| `_batchModeBuildMode` | Release | Mode used in batch mode, where no dialog can be shown. |
| `_releaseDefineSymbol` | `APP_BUILD_RELEASE` | The define injected for Release. |
| `_lastSelectedMode` | Development | Last dialog choice. |

### Limits

- Only builds that go through the Build window handler are covered. A direct
  `BuildPipeline.BuildPlayer` call does not: no dialog, no define, no adapters, so the build
  behaves as non-Release.
- With `_askEveryBuild` off, an old Release choice silently applies to the next build.

---

## iOS native framework linking

`Editor/iOS/EnpNativeFrameworkLinker.cs` links the system frameworks the plugin's own native
iOS code needs, since Unity does not auto-link a framework for a plain `.mm` file or a
`DllImport`. Runs as a `[PostProcessBuild]` step after every iOS build, idempotently
(`ContainsFramework` guard — safe across repeated builds that append to an existing Xcode
project instead of regenerating it).

Currently links, into the `UnityFramework` Xcode target only (not the main app target — linking
the same framework into both caused duplicate-symbol linker errors, since the main target
already links `UnityFramework`):

- `AppTrackingTransparency.framework` (weak) — used by
  `Runtime/Plugins/iOS/EnpTrackingAuthorizationBridge.mm`.

(`Runtime/Plugins/iOS/EnpHapticBridge.mm`, used by `VibrationController.TriggerIOS`,
only needs `UIKit`, which Unity's iOS template links by default — no entry required here.)

This symbol comes from `Runtime/` code with no define constraint, so it compiles into any iOS
build that consumes this plugin regardless of which optional modules (Ads, VContainer, ...) are
actually used — every consuming project needs it, so this lives in the plugin rather than being
duplicated per-project. If the plugin's native iOS code grows another
`DllImport`/`.mm` needing a new system framework, add it to `RequiredFrameworks` here instead of
writing a project-local linker.

**`[DllImport]` target must be `"__Internal"`, never a framework name.** Linking the framework
makes the symbol available in the binary, but IL2CPP resolves a named-framework `DllImport`
(e.g. `[DllImport("AudioToolbox")]`) by trying to `dlopen` it at runtime — which iOS does not
support for system frameworks (they're statically linked at build time, not loaded by name).
`VibrationController.TriggerIOS` hit exactly this (26.08.2026): switching to `__Internal` fixed
the `DllNotFoundException`, and the underlying `AudioServicesPlaySystemSound` call was then
replaced with `EnpHapticBridge.mm`'s `UIImpactFeedbackGenerator.impactOccurredWithIntensity`
so `intensity01` is actually honored instead of triggering a fixed-strength system buzz.

---

_Last updated: 2026-11-11_
