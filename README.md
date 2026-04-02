# Repro: Stale UI Flash on Android Back-Navigation ([dotnet/maui#31173](https://github.com/dotnet/maui/issues/31173))

> **Status:** ✅ Reproduced on a physical Android device with both **Shell** and **NavigationPage** navigation.
> See the [video demonstration](https://youtube.com/shorts/hwdjFvGfgjM?si=Pp2_Le5MSLHB_rW6).

## Problem Description

When navigating **back** to a page on Android in a .NET MAUI app, the **previously rendered ("stale") UI** is shown for a brief moment before .NET MAUI updates the page with fresh data. This happens regardless of whether **Shell** or **NavigationPage** is used for navigation. The root cause is:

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
git clone https://github.com/Oxymoron290/maui_repro_31173.git
cd maui_repro_31173
```

> **Branches:**
> - `main` — Shell-based navigation (original repro)
> - [`try-navigationpage`](https://github.com/Oxymoron290/maui_repro_31173/tree/try-navigationpage) — NavigationPage-based navigation (same bug confirmed)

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
├── App.xaml / App.xaml.cs        # Application entry point (NavigationPage on this branch, AppShell on main)
├── AppShell.xaml / AppShell.xaml.cs  # Shell configuration and routing (used on main branch)
├── Services/
│   ├── SharedDataService.cs      # Singleton holding shared state (counter, timestamps)
│   └── NavigationService.cs      # INavigationService abstraction (try-navigationpage branch)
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
- ~~**Use `NavigationPage` instead of `Shell`**~~ — Tested and **confirmed the same behavior occurs with `NavigationPage`**. See the [`try-navigationpage`](https://github.com/Oxymoron290/maui_repro_31173/tree/try-navigationpage) branch.

## Environment Tested

| Component | Version |
|---|---|
| **OS** | Windows 11 |
| **.NET SDK** | 10.0.104 |
| **MAUI Workload** | 10.0.20 (maui-windows, maui-desktop) |
| **Android Workload** | 36.1.43/10.0.100 |
| **Workload Version** | 10.0.105 |
| **IDE** | Visual Studio 2022 (18.3.11505.172) |

### Physical Device

| Property | Value |
|---|---|
| **Device** | Motorola Razr Plus 2024 |
| **Android Version** | 16 (API 36) |
| **Build ID** | W1UX36H.72-45-10 |
| **Hardware** | Qualcomm (qcom) |

## Verification

✅ **Independently reproduced** on a physical Motorola Razr Plus 2024 (Android 16, API 36) with both Shell and NavigationPage navigation.

- **Video:** [YouTube demonstration](https://youtube.com/shorts/hwdjFvGfgjM?si=Pp2_Le5MSLHB_rW6) showing the stale UI flash with NavigationPage
- **Shell repro:** [`main` branch](https://github.com/Oxymoron290/maui_repro_31173/tree/main)
- **NavigationPage repro:** [`try-navigationpage` branch](https://github.com/Oxymoron290/maui_repro_31173/tree/try-navigationpage)
- [@PureWeen asked](https://github.com/dotnet/maui/issues/31173#issuecomment-3212519348) whether `NavigationPage` exhibits the same behavior — **answer: yes, it does**.

## Additional Notes

- The issue is **Android-specific** — iOS and Windows may not exhibit this behavior.
- **NavigationPage does not fix this.** @PureWeen (MAUI team member) asked whether `NavigationPage` shows the same behavior. We tested it and confirmed the stale UI flash occurs identically with both Shell and NavigationPage. This rules out Shell-specific caching as the cause and points to a lower-level issue in how Android's native view buffer interacts with MAUI's lifecycle hooks.
- The proposed fix in the issue suggests adding a lifecycle hook like `OnBeforeAppearing()` that fires **before** the native view is drawn, or a `NavigationCacheMode` to control page reuse on back-navigation.

## Related Links

- **Issue:** [dotnet/maui#31173](https://github.com/dotnet/maui/issues/31173)
- **Video:** [YouTube demonstration](https://youtube.com/shorts/hwdjFvGfgjM?si=Pp2_Le5MSLHB_rW6)
- **Repro repo:** [Oxymoron290/maui_repro_31173](https://github.com/Oxymoron290/maui_repro_31173)
- **Type:** Enhancement (`proposal/open`)
- **Labels:** `platform/android`, `proposal/open`
