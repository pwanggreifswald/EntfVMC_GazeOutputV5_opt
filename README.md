# EntfVMC_GazeOutputV5_opt

## Open this project

1. Download this repository using **Code → Download ZIP**, or clone it with `git clone https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt.git`.
2. In Unity Hub, add the extracted repository folder and open it with **Unity 2022.3.24f1**. Allow package resolution and asset import to finish.
3. Open `Assets/GloveScene.unity`. Configure the hardware, output directory and recording components as described below before entering Play mode.

This standalone distribution contains `Assets`, `Packages` and `ProjectSettings`. Unity regenerates `Library` and other caches locally. Generated caches, logs, temporary files and user-specific Editor settings are excluded. It has a fresh history containing only this project.

Hardware drivers and device software must be installed separately. Hardware operation and a clean Unity import have not been tested for this distribution. Bundled third-party components retain their existing notices; no new license is granted by this README.

## Purpose and scope

This Unity project presents a paced hand-movement experiment, delays the displayed virtual hand, records glove and gaze data, and sends page markers to an external acquisition system through a serial trigger box.

This README describes the source on `main` inspected on 2026-12-01 in [the project folder](https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt). The recorded Unity version is **2022.3.24f1**. The project includes `Assets/GloveScene.unity`.

**Verification boundary:** the C# scripts were inspected, but the scene, build settings and TimeManager asset could not be decoded as UTF-8 by the GitHub connector. Therefore, scene object assignments, Inspector overrides, the enabled build scene and the actual saved fixed timestep remain unverified. No hardware recording was performed. Values below are source-code values unless explicitly stated otherwise.

## 1. Presentation control logic

`Manager01` controls 17 pages. Each page has an `objectsOnPage` list, a duration, and previous/next page links. Showing a page activates its objects; leaving it deactivates them. This also starts and stops recording components through their `OnEnable` and `OnDisable` callbacks, depending on the scene wiring.

| Page | Purpose | Advance |
|---|---|---|
| 0 | Output folder and participant input | Manual |
| 1–2 | Welcome and introduction | Manual |
| 3 | Hand-only demonstration | Manual |
| 4–7 | Hand and ball demonstrations | Manual |
| 8 | Ready to begin | Manual |
| 9 | Fixation, preceding score and upcoming condition | After 3 s |
| 10 | Fixation only | After 1 s |
| 11–14 | Experimental condition | After the condition duration |
| 15 | Run summary / break | Manual |
| 16 | End page | Remains displayed |

```mermaid
flowchart TD
    A[0: participant and output folder] --> B[1–8: instructions and demonstrations]
    B --> C[9: feedback and next condition, 3 s]
    C --> D[10: fixation, 1 s]
    D --> E[11–14: next condition in stored order]
    E --> C
    C -->|All conditions completed; after feedback| F[15: summary and break]
    F -->|Keypad 6, another run remains| C
    F -->|Keypad 6, final run completed| G[16: end]
```

Internally, page 10's next-page link is set from `page4rand`. After the final trial, page 9 still displays the last score; the next transition is redirected to page 15 instead of displaying page 10.

### Keyboard controls

| Key | Action | Restrictions |
|---|---|---|
| Numeric keypad 6 | Next page | Disabled on pages 9–14 |
| Numeric keypad 4 | Previous page | Disabled on pages 1 and 9–16 |
| Backspace | Return to page 0 and reset several counters | Not protected during trials |

These are numeric-keypad keys, not the arrow keys or number-row keys. Backspace is **not a complete new-session reset**: it does not reset `currentRunIndex`, erase output files, or clear the accumulated trigger history. Restart the application with a fresh session identifier for a clean recording.

### Conditions and hand delay

| Trial page | Label | Ball frequency | Queue delay, fixed ticks | Duration | Delay if fixed timestep = 0.01 s |
|---|---|---:|---:|---:|---:|
| 11 | Fast Speed / Small Delay | 0.5 Hz | 30 | 37.01 s | 300 ms |
| 12 | Slow Speed / Small Delay | 0.3 Hz | 50 | 61.01 s | 500 ms |
| 13 | Fast Speed / Large Delay | 0.5 Hz | 50 | 37.01 s | 500 ms |
| 14 | Slow Speed / Large Delay | 0.3 Hz | 83 | 61.01 s | 830 ms |

Delay is implemented by enqueueing finger rotations and applying the oldest rotation when the queue length exceeds `currentHandDelay`. The parameter called “frames” means **FixedUpdate ticks**, not display frames:

`nominal delay in seconds = delay ticks × Time.fixedDeltaTime`

This is the software queue delay; sensor, rendering and display latency add to it. Do not divide these delays by monitor refresh rate. Demonstration pages 4–7 use frequency/delay pairs `(0.5,30)`, `(0.5,50)`, `(0.3,50)`, `(0.3,83)`; their order differs from trial pages 11–14.

The active `page4randDict` is labelled `p32b` and contains five runs of 12 trials, with each condition appearing three times per run. It is a hard-coded order, not a random shuffle performed at runtime. Entering a different participant number changes filenames; it does **not** select another condition order. Choose the correct order in the source before collecting a participant.

### Initial hold and ball presentation

`invisDuration` defaults to 1 s. On trial pages, renderers are initially hidden through page transitions and revealed when the page timer reaches this duration. The ball's `OnEnable` explicitly enables its own renderers, so it remains visible while the hand is initially hidden. Verify this in the scene.

`DotController.FixedUpdate` holds the ball at its maximum size during the initial interval and then follows:

`size = 0.025 × [cos(2π × frequency × (elapsed − invisDuration)) + 1]`

The scale ranges from 0 to 0.05. Data collection can continue while renderers are hidden because the objects remain active. Page timing runs in `Update` using `Time.deltaTime`; ball motion runs in `FixedUpdate`. A requested duration is therefore not a measured physical screen-onset duration.

## 2. Recording from each device

### Glove: FDT / 5DT wrapper

`GloveHandInteraction` opens `CfdGlove` at `USB0`. Install and verify the corresponding driver and native dependencies for `FDTGloveUltraCSharpWrapper.dll` on the acquisition computer. The custom CSV recording path uses this wrapper; the presence of a separate Manus plugin does not establish that Manus data are written by this logger.

On each `FixedUpdate`, while the glove is open, it reads scaled sensor values, updates finger rotations, appends one hand row, and updates calibration extrema.

| Finger | Sensor indices |
|---|---|
| Index | 3, 4 |
| Middle | 6, 7 |
| Ring | 9, 10 |
| Pinky | 12, 13 |

The CSV contains SDK-scaled values, not raw ADC measurements or delayed joint angles. `Sensor Avg` is the mean across the four finger-pair means. With `isFingerValEnabled` enabled, the active animation formula instead uses the index and middle finger means; visual feedback and the logged overall average are therefore different quantities. Animation thresholds and dead zones also affect the displayed motion.

The source does not configure or record the glove's native sampling frequency or a device sample counter. Repeated polls can read the same underlying hardware sample. Confirm the native rate separately using the device software or SDK.

### Eye tracker: Gazepoint TCP stream

Start the Gazepoint server on the same computer, connect and calibrate the tracker, and verify valid gaze output before the experiment. `GazeManager` connects to **127.0.0.1:4242** and requests data transmission, best point of gaze, and left/right pupil fields.

The reader thread reads at most one line per iteration, then sleeps according to `gazeUpdateInterval = 1/60`. Unity's `Update` processes up to five queued lines per rendered frame. Only lines beginning with `<REC` become data rows.

Recorded fields are `BPOGX`, `BPOGY`, `BPOGV`, `LPD`, `LPS`, `LPV`, `RPD`, `RPS`, `RPV`. Keep the validity fields during analysis; do not treat invalid values as valid fixation or pupil observations. Missing attributes are returned as null and can appear as empty CSV cells.

`BlockId` increments whenever the component is enabled, including any nontrial activation. It is not necessarily the experimental run number. Gaze `Time` and `realWorldTime` are assigned when Unity **processes** a queued record, not when the tracker samples it or the thread receives it. Multiple records processed in one frame can share `Time`.

On disable, the thread stops and the TCP connection closes. The queue is neither drained nor cleared by these callbacks: trailing records may remain unsaved or be processed under a later block ID. The blocking `ReadLine` / `Join` shutdown path also needs testing under connection loss.

### External recorder, such as EEG: serial TTL markers

The custom scripts send event markers; they do **not** acquire EEG or set the external amplifier's sampling rate. Start and configure continuous recording in the external acquisition software independently.

Enable `Manager01.usingTriggerBox` and select the port: `usingCOM5 = true` chooses **COM5**, otherwise **COM3**. The serial baud rate is **2,000,000**; this is a communication speed, not an EEG sample rate.

Each page sends `page index + 1`, followed by zero. Trial markers are:

| Page | Decimal marker | Hex |
|---|---:|---|
| 9: feedback | 10 | 0x0A |
| 10: fixation | 11 | 0x0B |
| 11: fast/small | 12 | 0x0C |
| 12: slow/small | 13 | 0x0D |
| 13: fast/large | 14 | 0x0E |
| 14: slow/large | 15 | 0x0F |
| 15: summary | 16 | 0x10 |
| 16: end | 17 | 0x11 |

`SendTTL` writes the marker, sleeps 10 ms, writes zero, and sleeps another 10 ms on Unity's main thread. The code then logs the trigger timestamp, writes the trigger CSV, and activates the page objects. Consequently, the saved trigger time is after the send routine, and the electrical pulse precedes page activation. Neither is a measured screen onset. Measure physical onset with a photodiode if that timing is required.

`TriggerBoxUnitySpace` is a separate manual test component: Space sends marker 1. Do not let this component and `Manager01` simultaneously open the same serial port.

## 3. Output files and save lifecycle

Enter an **existing writable directory** in `ExperimentordnerInput` and a unique participant/session prefix in `ParticipantnumberInput`. The save code does not create the directory. With triggers enabled, page 0 already sends and saves a marker during startup, so the input fields must contain usable initial values before entering Play mode.

`DataOutputManager.OnDisable` reads the ball, hand and gaze buffers, saves them, and clears its copies and the gaze list. Recording is not controlled by an independent global Record button. Verify that every intended trial activates the correct collectors and disables its output manager before those buffers are cleared by the next activation.

| Filename suffix | Contents | Save behavior |
|---|---|---|
| `_FrameInfoFromManager.csv` | `Frame;Time;RealWorldTime;Amplitude` | Appended on output-manager disable |
| `_HandInfoFromManager.csv` | Object name, frame, time, deltaTime, wall time, eight sensors, calibration max/min, sensor average | Appended on output-manager disable |
| `_GazeInfoFromManager.csv` | Block ID, Unity time, wall time, gaze and pupil fields | Appended on output-manager disable |
| `_trigger.csv` | `Frame;Time;RealWorldTime;Trigger` | Rewritten from in-memory trigger history at each page marker |
| `_testSaveScores.csv` | Run score entries | Appended at summary page |

CSV fields use semicolons and include blank separator lines. Numeric formatting follows the computer's culture in several writers; inspect decimal separators when importing. `RealWorldTime` is local `DateTime.Now` formatted as `yyyy-MM-dd-HH:mm:ss:fff`, without a timezone.

Reusing a filename can append new hand/ball/gaze data while replacing an earlier session's trigger file. Use a unique prefix or directory for every session. Data remain in memory until a save callback; a crash before saving can lose a block.

`ScoreCaculator2.OnDisable` calculates an MSE after normalizing/inverting the ball and normalizing the hand average. It removes 100 ball samples and offsets the hand by the queue delay. Thus its “remove first 1 s” assumption requires a 100 Hz fixed stream. Empty or constant signals and mismatched lengths require validation before interpreting scores. A score is not a recording-quality or sampling-rate check.

## 4. Sampling rates: configuration and verification

**The current implementation does not guarantee synchronized, constant-rate hardware sampling across devices.** Distinguish the following rates:

| Stream | Scheduling mechanism | What is established |
|---|---|---|
| Ball | One row per active `FixedUpdate` | Nominal simulation rate `1 / fixedDeltaTime` |
| Glove | Poll and row per active `FixedUpdate`, if open | Same nominal polling rate; native device rate unrecorded |
| Gaze | TCP reader with nominal 1/60 s interval | Reader pacing target; not a tracker configuration or guarantee |
| Display | Rendering and monitor refresh | Independent of fixed ticks |
| External recorder | Its own hardware clock | Configure and verify in its acquisition software |

### Configure the intended 100 Hz fixed stream

The source comments, delay values and score trimming indicate an intended **0.01 s / 100 Hz** fixed timestep. This setting could not be verified in the serialized asset. Inspect **Edit → Project Settings → Time → Fixed Timestep**, confirm 0.01 s for this protocol, and verify `Time.timeScale = 1` during recording. Record the actual runtime values in session notes. The inspected experiment scripts do not explicitly set `Time.fixedDeltaTime`.

Unity can execute multiple fixed updates during one rendered frame to catch up. Regular simulation timestamps do not prove equally spaced physical sensor reads. `Time.frameCount` can repeat across fixed rows and is not a sample counter. `CheckFPS` reports render FPS only. See [Unity 2022.3 time and frame management](https://docs.unity3d.com/2022.3/Documentation/Manual/TimeFrameManagement.html).

Changing fixed timestep also changes the hand delay in seconds and invalidates the score's fixed 100-sample trimming assumption unless those calculations are updated.

### Why the gaze loop is not guaranteed 60 Hz

The sleep interval is converted to integer milliseconds and depends on thread scheduling and read time. Reading one line per iteration can leave data buffered, and non-record messages also consume iterations. The code does not request or save a device timestamp or sequence number. Five records per render frame is a processing limit, not a sampling rate. Do not label the output as verified 60 Hz solely because `gazeUpdateInterval` is `1/60`.

### Validation procedure for each acquisition computer

1. Run a pilot containing every condition and at least one transition between runs, with all devices recording. Include the same display and trigger settings used for participants.
2. Check that the expected files contain rows for every intended block, that glove values respond to movement, and that gaze validity is acceptable for the protocol.
3. Segment contiguous recordings before calculating rates. Exclude pauses and instruction intervals. Gaze has `BlockId`; hand and ball need transition times, object names and recording boundaries because they lack explicit trial IDs.
4. For monotonically increasing timestamps in seconds, calculate `rate = (N − 1) / (last_time − first_time)` and inspect every adjacent interval. Report median interval, spread, maximum gap, zero/negative intervals and row count. At 100 Hz a continuously recorded interval of duration T should contain approximately `100 × T` rows, with boundary differences assessed separately.
5. For hand and ball, check the Unity-time spacing against the configured fixed timestep, then inspect wall-time spacing for bursts or stalls. The logged hand `deltaTime` is not an independent hardware timing measurement. Millisecond wall times provide only a coarse diagnostic.
6. For gaze, current timestamps quantify processing throughput and backlog effects, not true device sampling intervals. A hardware sampling-rate claim requires device timestamps/counters or an independently validated native recording.
7. Verify external-recorder rate and discontinuities from its native recording metadata and sample counters. Confirm trial TTL values and order in the actual event channel. Do not infer this rate from the Unity CSV or serial baud rate.
8. Check synchronization at multiple points across the session. Pair matching TTL events with external sample indices and estimate offset/drift. PC wall clocks alone do not synchronize independent devices; gaze needs its own validated clock mapping as well.

Set protocol-specific acceptance limits before participant recordings. A correct mean rate can conceal long gaps or bursts; retain timing diagnostics with the session.

### Improvements needed for stronger timing assurance (not implemented here)

- Record native device timestamps and sequence numbers, a monotonic host receive timestamp, and explicit session/run/trial IDs for every stream.
- Replace the one-line-per-sleep gaze reader with a cancellable continuous reader; preserve complete records, track queue depth, and drain/finalize each block before clearing buffers or starting another.
- Use one explicit start/stop/save coordinator instead of relying on cross-object disable callback order. Validate all references and output paths before acquisition.
- Acquire each glove hardware sample through the SDK's supported buffered/callback mechanism if available, independently of rendering. Retain the native samples before any resampling.
- Move blocking serial waits and expensive disk work away from presentation-critical code while retaining ordered, timestamped markers. Measure electrical pulse timing and physical visual onset.
- Write a session manifest containing actual fixed timestep, device rates, clock mappings, software revision, condition order, monitor settings and dropped-sample diagnostics.

## 5. Operator checklist

Before recording: verify the participant's stored condition order; create the output directory; assign a unique prefix; check scene references to the manager, glove, ball, gaze, output manager and score component; verify drivers, calibration and live signals; confirm fixed timestep; select the trigger port; and start the external recorder before presentation.

During recording: use keypad 6 through instructions and between runs; allow trials to advance automatically; monitor connection errors and output growth at completed blocks. Avoid Backspace during participant acquisition unless aborting and documenting the interruption.

After recording: allow the last block and summary saves to finish, stop external recording, preserve the native device files, verify all expected trials and marker sequences, and run the sampling/timing checks above before accepting the session.

## Source map

All links refer to the inspected project's `main` branch, which may change after this README was written.

- [Manager01.cs](https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt/blob/main/Assets/scripts/Manager01.cs): page graph, durations, condition order, keyboard controls, TTL and summaries.
- [GloveHandInteraction.cs](https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt/blob/main/Assets/scripts/GloveHandInteraction.cs): USB glove polling, sensor mapping, delayed animation and hand buffer.
- [DotController.cs](https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt/blob/main/Assets/scripts/DotController.cs): ball waveform and fixed-update logging.
- [GazeManager.cs](https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt/blob/main/Assets/scripts/GazeManager.cs): Gazepoint connection, queue, timestamps and fields.
- [DataOutputManager.cs](https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt/blob/main/Assets/scripts/DataOutputManager.cs): filenames, schemas and save callbacks.
- [ScoreCaculator2.cs](https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt/blob/main/Assets/scripts/ScoreCaculator2.cs): trial MSE and sample trimming.
- [CheckFPS.cs](https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt/blob/main/Assets/scripts/CheckFPS.cs): render FPS diagnostic.
- [TriggerBoxUnitySpace.cs](https://github.com/pwanggreifswald/EntfVMC_GazeOutputV5_opt/blob/main/Assets/scripts/TriggerBoxUnitySpace.cs): manual Space-key marker test.

