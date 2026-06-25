# Better Interactions in Unity - Hold to Interact

![Better Interactions in Unity - Hold to Interact](Assets/Images/thubmnail_generated.png)

A small Unity project showing how to build a clean **hold-to-interact** UI using the Unity Input System.

This repository was created as the companion project for my YouTube video:

> Better Interactions in Unity (Hold to Interact)

<!-- Replace this search link with the final direct YouTube URL when available. -->
[Watch the video on YouTube](https://www.youtube.com/results?search_query=Better+Interactions+in+Unity+Hold+to+Interact+Ponderado)

## Project Description

Many games need interactions that should not trigger instantly: opening a chest, reviving a teammate, collecting an item, hacking a terminal, or confirming an action. A hold interaction gives players a clear sense of intention and progress.

This project demonstrates a minimal version of that pattern:

- A button action configured with a `Hold` interaction
- A radial/fill UI that shows the hold progress
- Completion and cancellation callbacks
- A simple script that reads the Input System timeout percentage and drives the UI fill amount

## What You'll Learn

- How to configure a hold interaction with Unity's Input System
- How to read hold progress with `GetTimeoutCompletionPercentage()`
- How to update a UI `Image.fillAmount` from input progress
- How to respond when the interaction is performed or canceled
- How to keep the interaction logic small, readable, and easy to adapt

## How It Works

The demo uses a single `InputAction` bound to the `F` key with:

```text
Hold(duration=1)
```

While the action is in the `Started` phase, the UI fill amount is updated with:

```csharp
_interactionBar.fillAmount = _inputAction.GetTimeoutCompletionPercentage();
```

When the hold completes, the interaction is performed. When the player releases the button early, the interaction is canceled and the progress resets.

## Project Structure

```text
Assets/
  Images/                         UI masks and thumbnail
  Input/                          Input System action asset
  Scenes/
    Hold to Interact.unity        Main demo scene
  Scripts/
    UIInteraction.cs              Hold interaction logic
```

## Getting Started

1. Clone or download this repository.
2. Open the project in Unity `6000.3.11f1` or newer.
3. Open the scene:

```text
Assets/Scenes/Hold to Interact.unity
```

4. Enter Play Mode.
5. Hold `F` to fill the interaction UI.
6. Release early to cancel the interaction.

## Requirements

- Unity `6000.3.11f1` or newer
- Unity Input System package
- Unity UI package
- TextMesh Pro

## Main Script

The core implementation lives in:

```text
Assets/Scripts/UIInteraction.cs
```

It enables the input action, listens for `performed` and `canceled`, and updates the UI progress while the hold interaction is active.

## Video

If you want the full breakdown, watch the video:

[Better Interactions in Unity (Hold to Interact)](https://www.youtube.com/results?search_query=Better+Interactions+in+Unity+Hold+to+Interact+Ponderado)

## About

Made by Ponderado as a practical Unity example for building better player interactions.
