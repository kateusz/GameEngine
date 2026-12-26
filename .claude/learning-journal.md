# Codebase Learning Journal

> This journal tracks your understanding of the codebase. Claude updates it 
> during learning sessions to maintain continuity across conversations.

setup_done: true

## Focus & Goals

<!-- Updated during Interest Discovery -->
- **Primary goal**: Contributing features
- **Interested in**: 3D rendering — first slice: one frame (camera → pipeline → GPU)
- **Background**: Comfortable navigating this repo
- **Learning style**: [pending] — likely tracing real draw/update flow given feature-contribution goal

## Concept Mastery Map

### 🟢 Confident
<!-- Concepts you can explain to others and apply in new situations -->
<!-- Format: - Concept name (date achieved) -->

### 🟡 Learning  
<!-- Partial understanding, making connections, have active questions -->
<!-- Format: - Concept name - brief note on what's unclear -->
- 3D render path - can name camera + transform prerequisites; has not yet traced SceneRenderSystem.OnUpdate / RenderCubes

### 🔴 Need to Explore
<!-- Cannot explain or apply yet, need guided exploration -->
<!-- Format: - Concept name -->
- 3D render path (Graphics3D, SceneRenderPipeline, ModelRendererComponent)

## Open Questions

<!-- Questions that surfaced during learning, to be resolved -->
<!-- Format: - [ ] Question text -->
<!--         - [x] Resolved question - **Answer**: brief resolution -->
- [x] What must run each frame before SceneRenderSystem.OnUpdate? - **Answer**: PrimaryCameraSystem fills the camera; TransformHierarchySystem writes world transforms. No separate model-render system.

## Spaced Review Queue

<!-- Concepts scheduled for review based on spaced repetition -->
<!-- Format: - [ ] Concept (review by: YYYY-MM-DD) - Nth review -->
<!--         - [x] Concept (completed N reviews) - moved to Confident -->
- [ ] Per-frame render prerequisites: camera + world transforms (review by: 2026-12-27) - 1st review

## Aha Moments

<!-- Insights captured in your own words—these cement understanding -->
<!-- Format: ### YYYY-MM-DD: Brief title -->
<!--         Insight description in your own words -->

## Session Log

### 2026-12-23
- **Explored**: Interest discovery
- **Learned**: Goal is contributing features; comfortable in repo; wants 3D rendering
- **Struggled with**: —
- **Next**: Predict one 3D frame

### 2026-12-26
- **Explored**: First prediction for SceneRenderSystem.OnUpdate
- **Learned**: Learner named shader compile and scene init
- **Struggled with**: Mixed startup with per-frame draw needs (hint 1); second guess named camera + a non-existent model-render system (hint 2)
- **Learned**: Per-frame prerequisites are PrimaryCameraSystem and TransformHierarchySystem; cubes do not need a mesh file
- **Next**: Open SceneRenderSystem.OnUpdate and predict the two steps

---

## Quick Reference

### Mastery Levels

| Level | Meaning | Indicator |
|-------|---------|-----------|
| 🔴 Confused | Cannot explain or apply | Need exploration |
| 🟡 Learning | Partial understanding | Making connections |
| 🟢 Confident | Can explain & apply | Ready to teach others |

### Review Schedule (Spaced Repetition)

| Review # | Wait Time | After Success |
|----------|-----------|---------------|
| 1st | 1 day | Schedule 2nd |
| 2nd | 3 days | Schedule 3rd |
| 3rd | 1 week | Schedule 4th |
| 4th | 2 weeks | Schedule 5th |
| 5th+ | Consider 🟢 Confident | Long-term memory |

### How to Use This Journal

1. **Start sessions** by reviewing Focus & Goals and Open Questions
2. **During learning** let Claude update mastery levels and add questions
3. **Capture insights** in Aha Moments using your own words
4. **Check review queue** at session start for spaced repetition
5. **Keep it honest** — 🟡 is fine! Moving to 🟢 too fast defeats the purpose
