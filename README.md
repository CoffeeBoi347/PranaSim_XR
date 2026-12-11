# PranaSim XR — Multiplayer VR & Haptic Panchakarma Simulator

A high-framerate (**72–90 FPS**) multiplayer Virtual Reality and haptic clinical training simulator built in **Unity (C#)** for Ayurvedic medical colleges. Trainees practice structured Panchakarma procedures—such as *Abhyanga*, *Shirodhara*, and *Marma* stimulation—with real-time tactile feedback, spatial zone validation, and live instructor supervision.

## Core Capabilities
- **Tactile & Haptic Simulation:** Real-time surface contact, stroke cadence, and pressure-gradient modeling mapped to haptic feedback.
- **Clinical Protocol Engine:** DAG-driven step validation, *Marma* & anatomical zone tracking, and priority-ranked safety alerts.
- **Multiplayer Classroom Mode:** Low-latency local haptic prediction for trainees paired with live instructor observation, intervention, and session debrief heatmaps.
- **90 FPS Frame-Budget Architecture:** Zero-allocation ring buffers, spatial hash grids, object pooling, and contiguous data layouts engineered for smooth VR performance.

## Current Milestone
- [x] Core data structures & ring-buffer telemetry
- [ ] Desktop / flatscreen clinical protocol prototype
- [ ] OpenXR & haptic controller integration
- [ ] Multiplayer trainee–instructor sync & assessment reporting
