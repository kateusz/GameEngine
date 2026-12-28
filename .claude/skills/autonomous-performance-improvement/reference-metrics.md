# Performance metrics available in benchmarks

## Frame timing (all scenarios)

Collected in `Benchmark/Cli` during the **measure** window only (after warm-up).

| Field | Unit | Source | Better |
|-------|------|--------|--------|
| `frameCount` | frames | counted ticks | higher (more samples in fixed wall time) |
| `measuredWallSeconds` | s | wall clock in measure phase | — |
| `avgFps` | FPS | `1000 / mean(frameTimeMs)` | higher |
| `avgFrameTimeMs` | ms | mean CPU frame time (update+render) | lower |
| `medianFrameTimeMs` | ms | p50 of frame times | lower |
| `p95FrameTimeMs` | ms | 95th percentile | lower |
| `p99FrameTimeMs` | ms | 99th percentile | lower |
| `minFps` / `maxFps` | FPS | min/max frame time in measure window | higher max / lower min frame time |
| `minFrameTimeMs` / `maxFrameTimeMs` | ms | per-repetition extrema | — |

Process metrics (approximate, not GPU-isolated):

| Field | Unit | Source | Better |
|-------|------|--------|--------|
| `avgCpuUsagePct` | % | `Process.TotalProcessorTime` delta | lower |
| `maxCpuUsagePct` / `minCpuUsagePct` | % | samples during measure | lower max |
| `avgMemoryUsageMb` | MiB | `Process.WorkingSet64` | context-dependent |
| `maxMemoryUsageMb` / `minMemoryUsageMb` | MiB | samples during measure | — |

Raw per-frame samples: `*.frames.csv` (`frame_index,frame_time_ms`).

## 2D renderer (`rendererMode: "2d"`)

| Custom metric | Maps from `Graphics2DStats` | Better |
|---------------|----------------------------|--------|
| Avg Quad Draw Calls | `DrawCalls` | lower |
| Avg Line Draw Calls | `LineDrawCalls` | lower |
| Avg Quads | `QuadCount` | informational |
| Avg Batch Count | `BatchCount` | lower |
| Avg Texture Binds | `TextureBinds` | lower |
| Avg Program Switches | `ProgramSwitches` | lower |
| Avg Upload KB | `UploadBytes` | lower |
| Avg BatchFill Ms | `BatchFillMs` CPU | lower |
| Avg Flush Ms | `FlushMs` CPU | lower |
| Max Flush Ms | max flush | lower |
| Avg GPU Quad Ms | `GpuQuadPassMs` (prev frame, DEBUG builds) | lower |
| Avg GPU Line Ms | `GpuLinePassMs` (DEBUG only) | lower |

Release CLI runs typically show `0` for GPU quad/line ms — document as N/A unless building Benchmark `-c Debug`.

## Primary metric selection

| Optimization area | Primary | Guards |
|-------------------|---------|--------|
| Opaque / instancing / sort | `avgFps` or `Avg Color CPU Ms` | `p99FrameTimeMs`, draw calls |
| 2D batching | `avgFps` | `Avg Flush Ms`, `Avg Texture Binds` |
| Shadows | `avgFps` or `Avg Shadow CPU Ms` | `Avg Total Draw Calls`, `p99` |

## Reporting rule

Any human or agent **report.md** / A/B summary must include the full metric set from each `result.json` (top-level numerics + all `customMetrics` keys). Helpers: `tools/performance/perf_report.py`, `analyze_ab.py --report`.

## Acceptance policy (default)

- Primary improvement ≥ **3%** FPS (or equivalent CPU ms drop).
- Effect greater than ~half of FPS stdev across repetitions.
- p99 frame time regression ≤ **+2%**.
- Required tests pass.
- Else **INCONCLUSIVE** → revert optimization paths only.
