# Repro: Stale UI Flash on Android Back-Navigation ([dotnet/maui#31173](https://github.com/dotnet/maui/issues/31173))

## Problem Description

When navigating **back** to a page on Android in a .NET MAUI Shell app, the **previously rendered ("stale") UI** is shown for a brief moment before .NET MAUI updates the page with fresh data. This happens because:

1. MAUI **reuses existing page instances** (they are cached).
2. Android **re-renders the cached native view buffer** immediately when the page becomes visible.
3. `OnAppearing` and data binding updates only run **after** Android has already painted the stale frame.

The result is a visible **flicker** where outdated information is shown briefly before the updated UI appears. This is most noticeable on **Android** and is less apparent (or absent) on iOS and Windows.

## Prerequisites

| Requirement | Version |
|---|---|
| .NET SDK | 10.0 or later |
| .NET MAUI workload | Installed (`dotnet workload install maui`) |
| Android SDK | API 21+ (configured via Visual Studio or `dotnet` CLI) |
| Android Emulator or Device | Any Android 5.0+ device/emulator |

### Verify Your Environment

```bash
dotnet --version        # Should be 10.0.x
dotnet workload list    # Should include "maui" or "maui-android"
```

## Getting Started

### 1. Clone the Repository

```bash
git clone <this-repo-url>
cd 31173
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Run on Android

Using the .NET CLI:

```bash
dotnet build -t:Run -f net10.0-android
```

Or open `MauiStaleUiRepro.csproj` in **Visual Studio 2022+** and select an Android emulator/device target, then press F5.

## Steps to Reproduce the Stale UI Flash

1. **Launch the app** on an Android emulator or device.
2. You will see **PageA** with the following data displayed:
   - Visit Count: `0`
   - Last Updated By: `Nobody`
   - Message: `Initial state — no changes yet.`
   - Background color: light green
3. **Tap "Navigate to PageB →"** to go to PageB.
4. On PageB, **tap "🔄 Increment Counter & Update Data"** one or more times. Notice the counter increases.
5. **Navigate back to PageA** using either:
   - The hardware Back button
   - The software back arrow
   - The "← Go Back to PageA" button
6. **Observe carefully:** On Android, you will briefly see the **old values** (e.g., Visit Count `0`, old background color) before the page updates with the new data.

### What to Look For

| Moment | What You See |
|---|---|
| **Stale frame** (< 1 second) | Old visit count, old background color, old message — the data from *before* you navigated to PageB |
| **Updated frame** | New visit count, new background color, updated timestamp and message |

The stale frame is the bug. On a correctly behaving platform, you should **never** see outdated data when returning to a page.

### Making It More Obvious

- The app intentionally adds a **300ms async delay** in `OnAppearing` (simulating a real-world API call) to make the stale flash more pronounced.
- The **background color alternates** between light green and light orange based on the visit count, making the stale-vs-fresh state visually distinct.
- Repeat steps 3–6 multiple times to see it clearly.

## Expected Behavior

When navigating back to PageA, the page should **immediately** show the updated data (or a loading indicator), **not** the stale cached content.

## Actual Behavior

On Android, the stale (old) UI is painted for a split second before `OnAppearing` fires and data bindings update. This creates a visual flicker and can display **incorrect or outdated information** to the user.

## Root Cause

The stale UI flash occurs because of the interaction between MAUI's page caching and Android's native rendering pipeline:

1. **Page reuse** — MAUI reuses existing page instances (they are cached in memory).
2. **Native view buffer** — Android immediately re-renders the cached native view buffer when a page becomes visible during back-navigation.
3. **Late lifecycle hooks** — `OnAppearing` and data binding updates only execute **after** Android has already painted the stale frame.

The result is a race condition: Android draws the old cached frame before MAUI has a chance to update the bindings with fresh data.

## Project Structure

```
├── MauiStaleUiRepro.csproj       # Project file (targets net10.0-android/ios/etc.)
├── MauiProgram.cs                # DI registration (services, viewmodels, pages)
├── App.xaml / App.xaml.cs        # Application entry point
├── AppShell.xaml / AppShell.xaml.cs  # Shell configuration and routing
├── Services/
│   └── SharedDataService.cs      # Singleton holding shared state (counter, timestamps)
├── ViewModels/
│   ├── PageAViewModel.cs         # Refreshes bindings in OnAppearing (with async delay)
│   └── PageBViewModel.cs         # Modifies shared data
├── Views/
│   ├── PageA.xaml / PageA.xaml.cs # Main page showing data-bound content
│   └── PageB.xaml / PageB.xaml.cs # Page that changes the shared data
└── README.md                     # This file
```

## Workarounds

No official workaround exists. Potential mitigations to explore:

- **Clear bindings in `OnDisappearing`** — Reset data-bound properties to default/empty values when leaving the page, so the cached frame shows neutral content instead of stale data.
- **Overlay a loading indicator** — Show a full-screen overlay in `OnDisappearing` that hides the stale content, then remove it after data refreshes in `OnAppearing`.
- **Use `NavigationPage` instead of `Shell`** — A MAUI team member asked whether `NavigationPage` exhibits the same behavior. Testing with `NavigationPage` may yield different caching behavior.

## Environment Tested

- **OS:** Windows 11
- **.NET SDK:** 10.0
- **MAUI Workload:** Latest
- **Android Emulator:** Pixel 5 API 34
- **IDE:** Visual Studio 2022 (17.x)

## Verification

This issue has **not** been independently reproduced by others. The only team response is a [question from @PureWeen](https://github.com/dotnet/maui/issues/31173#issuecomment-3212519348) (MAUI team member) asking whether `NavigationPage` (instead of `Shell`) exhibits the same behavior.

## Additional Notes

- The issue is **Android-specific** — iOS and Windows may not exhibit this behavior.
- A MAUI team member asked whether `NavigationPage` (instead of `Shell`) shows the same behavior. This repro uses **Shell** as described in the original issue. You can test with `NavigationPage` by modifying `AppShell` to use `NavigationPage` instead.
- The proposed fix in the issue suggests adding a lifecycle hook like `OnBeforeAppearing()` that fires **before** the native view is drawn, or a `NavigationCacheMode` to control page reuse on back-navigation.

## Related Links

- **Issue:** [dotnet/maui#31173](https://github.com/dotnet/maui/issues/31173)
- **Type:** Enhancement (`proposal/open`)
- **Labels:** `platform/android`, `proposal/open`
