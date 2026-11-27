# Sweet Swap

Sweet Swap is an original single-level match-three game for the Universal 2D project. The board has eight columns, eight rows, and six candies with distinct colors and shapes. The default goal is **650 points in 15 moves**.

## Play it in Unity

1. Open the project in Unity Hub with **Unity 6.3 (6000.3.21f1)**. Let Unity finish importing, then open **Window > General > Console** to check for red errors.
2. In the **Project** window, open **Assets > Scenes > SampleScene**. Keep the template's Main Camera.
3. Right-click empty space in the **Hierarchy** and choose **Create Empty**. Name the new GameObject **Sweet Swap**.
4. Select that object. In the **Inspector**, click **Add Component**, search for **Sweet Swap Game**, and add it. Add it once. You can also drag `SweetSwapGame.cs` from **Assets > SweetSwap** onto the GameObject.
5. Save the scene with **Ctrl+S** on Windows or **Cmd+S** on macOS. Press **Play** and use the **Game** tab.

The script creates the Canvas, board, HUD, and Restart button when Play Mode begins. It also creates an EventSystem with an Input System UI Input Module if the scene needs one. The generated items disappear when you exit Play Mode. There are no Inspector references or prefabs to assign. If the Editor crops the title or Restart button, move the **Scale** slider at the top of the Game tab to the left.

If you use a different scene that already has an EventSystem, it should have one active **Input System UI Input Module**. The template already uses the new Input System. Keep the candy artwork under **Assets > SweetSwap > Resources** so the game can load it.

## Rules and controls

- Click or tap one candy, then an adjacent candy. You can also drag with the mouse or swipe on touch. A swipe moves the starting candy one square along the dominant direction.
- A move swaps neighbors horizontally or vertically. A swap that fails to create a straight line of at least three identical candies reverses and costs no moves. A diagonal pair cannot swap.
- Every cleared candy earns **10 points**. Longer lines clear in full, and crossing lines count their shared candy once.
- Candies above a gap fall down. New candies enter from above. If falling candies create another match, the cascade earns more points on the same move.
- The goal is checked after the whole cascade. Reaching it on the last move still wins. Running out of moves below the goal ends the round. If the board runs out of legal swaps while play can continue, it is refreshed with the score and moves preserved.
- **Restart** begins a fresh round. To change the difficulty, exit Play Mode, select **Sweet Swap**, and change **Starting Moves**, **Target Score**, or **Points Per Candy** in the Inspector.

## Read the code in this order

| File | Responsibility |
| --- | --- |
| `SweetSwapBoard.cs` | Stores candy IDs in an `[x, y]` grid. Creates a playable board, marks matches, drops survivors, and fills gaps. Row 0 is at the bottom. |
| `SweetSwapGame.cs` | Runs one turn from swap to settled board. Owns the score, moves, win/loss result, and restart. A coroutine lets animations run between steps. |
| `SweetSwapPointer.cs` | Converts a mouse or finger position to a grid cell and tells the game which cells to select or swap. |
| `SweetSwapView.cs` | Creates the interface, fits it inside the display's safe area, and draws or animates the current board. |

Start with `FindMatches` in the board script. It checks horizontal and vertical triples. A line of four has two overlapping triples, so the method marks all four cells. After marking, it counts the marked cells once. Next read `ResolveTurn` in the game script to see how that result drives each animation and cascade.

## Build and test on each operating system

Install only the modules you need from **Unity Hub > Installs > the gear beside this Unity version > Add modules**. In Unity, open **File > Build Profiles**, add or select the platform, and switch to its profile. In the profile's **Scene List**, check that your saved `SampleScene` is enabled. Use a different output folder for each build. [Unity Build Profiles](https://docs.unity.com/en-us/engine/6000.3/manual/building-and-publishing/build-settings/build-profiles)

| Platform | Build and run |
| --- | --- |
| Windows | Use the Windows profile and **Build and Run**. Keep the entire output folder together if you copy it to another PC. Test window resizing and mouse clicks or drags. |
| macOS | Enable the macOS build module where needed, switch to the macOS profile, and build the app. Run it on a Mac and test mouse or trackpad input. Select Apple silicon, Intel, or a universal build according to the Mac(s) you will test. |
| Android | Install **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK**. Enable USB debugging on a test phone, leave **Build App Bundle** off for an APK, then use **Build and Run**. Test taps and swipes on the phone. |
| iOS | Use the **iOS Build Support** module to export an Xcode project. On a Mac, open it in Xcode, set the bundle identifier and signing team, select a connected iPhone, then build and run there. Test taps, swipes, and safe-area spacing. |

[Unity Android setup](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup) · [Android build steps](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/building-and-delivering/build-process) · [Unity iOS setup](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/getting-started/ios-environment-setup)

### Assignment test checklist

| Test | Expected result |
| --- | --- |
| Start a round | The board has 64 candies, no pre-existing matches, a score of 0, and 15 moves. There is a legal swap. |
| Swap adjacent candies to form a match | One move is spent. A three-candy match earns 30 points. The board refills from above. |
| Swap a pair that forms no match | The candies return to their original cells. Score and moves stay the same. |
| Make four in a row or a crossing match | All candies in the line clear. A crossing cell earns points once. |
| Trigger a cascade | Extra matches earn points without spending more moves. Input waits for the board to settle. |
| Test a win and a loss | Set **Target Score** to 30 for a quick win. For a loss, set **Starting Moves** to 1 and **Target Score** to 999999, then make one successful swap. Restore the defaults afterward. |
| Restart during a cascade and after finishing | The score resets, moves refill, and a fresh playable board appears. |
| Rotate or resize, then play | The board and controls remain visible. Selection and swipe direction still match the displayed cells. |

In the Editor's **Game** tab, try a tall portrait resolution and a wide desktop resolution first. For your assignment, record the OS, device, build type, input tested, and actual result. For performance, use a **Development Build** with **Autoconnect Profiler** and capture an idle board and a cascade on a target device. Compare CPU frame time, GC allocations, and memory. The game already reuses its candy images and matching arrays, shares one artwork texture, and only searches for matches when resolving a turn. [Profile a Unity Player](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/profiler/profiling-applications)
