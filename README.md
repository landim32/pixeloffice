# PixelOffice

[![Latest release](https://img.shields.io/github/v/release/landim32/pixeloffice)](https://github.com/landim32/pixeloffice/releases/latest)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

See what your [Claude Code](https://claude.com/claude-code), [Qwen Code](https://github.com/QwenLM/qwen-code) and
[GitHub Copilot CLI](https://github.com/github/copilot-cli) agents are doing, as a pixel art office. PixelOffice
runs on Windows as a **screen saver** or in a **window**. Each session or subagent gets a desk and a character,
and you can tell at a glance who is editing, who hit an error and who is waiting for you.

![The office, with each agent at a desk and a label showing its current action](docs/screenshot.png)

## Features

- **Live status**: each desk shows the project, the session or subagent name, and the current action.
- **Hard to miss when you are needed**: agents waiting for a permission or an answer get a "!" balloon.
- **An office that grows**: it starts with 9 desks and expands as more agents show up.
- **13 characters**: each has three color variations. They are drawn at random, or you can choose one per agent.
- **An office cat**: it wanders over the desks, naps, gets petted by idle agents and runs away from errors.
- **Four scenarios**: a regular office, a Christmas one, a New Year one, with fireworks whenever an agent leaves, and a Carnival one, with a confetti shower instead.
- **Automatic scenario**: optionally, the office decorates itself for the whole week, Sunday to Saturday, of Carnival, Christmas and New Year.
- **Windows that follow the clock**: in every scenario, they show your local time of day, with sunrise at 6 am and sunset at 6 pm.
- **Desks with personality**: in every scenario, about half of them hold a small object, such as a rubber duck, a cactus or a picture frame, drawn at random each time you open the program and fixed while it runs.
- **Two languages**: English and Brazilian Portuguese.
- **Test Mode**: a simulation with up to 25 agents, so you can try it without running any.

### What the labels mean

| Label | The agent is |
|---|---|
| Editing | writing or changing files |
| Reading | reading files or searching, including on the web |
| Planning | planning its next steps or starting subagents |
| Running | running commands |
| Working | busy with anything else |
| Error | dealing with a tool that failed |
| Needs permission / Needs an answer | waiting for you |
| Idle | done for now |
| Sleeping | inactive for 10 minutes or more |

## Getting started

You need Windows 11 (x64) and at least one of the three tools installed. You don't need to install .NET.

1. Download the `.zip` from the [latest release](https://github.com/landim32/pixeloffice/releases/latest).
2. Extract all the files to a permanent folder.
3. Choose how to use it:
   - **Window**: open `PixelOffice.exe` and click **Open office in a window**.
   - **Screen saver**: right-click `PixelOffice.scr` and choose **Install**. Keep the file in the same place
     afterwards.

The program is not digitally signed, so Windows may show a SmartScreen warning the first time.

### Command line

| Command | Result |
|---|---|
| `PixelOffice.exe` or `PixelOffice.exe /c` | Opens the settings |
| `PixelOffice.exe /w` | Opens the office in a window |
| `PixelOffice.exe /w /top` | Same, always on top of other windows |
| `PixelOffice.exe /s` | Runs as a full-screen screen saver |

### Settings

Use the **Settings** menu in the window (move the mouse to the top of the window or press **Alt** to show it), or the **Settings** button in the Windows screen saver dialog. You can
change the language and the scenario, turn the monitoring of each tool on or off, turn off the quick entry and exit of subagents (they then walk in and out like main sessions), choose each agent's character, and delete agents from the list. The list also shows the AI model
of each agent's latest run, and the program version is at the bottom. The version is also in
the window title.

To have the scenario follow the calendar, choose **Automatic** in the scenario list. It uses the scenario of each
holiday (Carnival, Christmas and New Year) during the whole week of that day, from Sunday to Saturday, and the
regular office for the rest of the year. Any other choice stays the same all year.

## Privacy

- **It only watches.** PixelOffice never controls agents, answers permission requests or writes to the tools'
  folder.
- **It stays on your computer.** PixelOffice makes no network calls and has no telemetry.
- **It never shows or stores your content.** Prompts, responses, commands and code are neither displayed nor saved.
- **Project and session names are visible on screen**, including in the screen saver. A session name may hint at
  what the conversation is about.
- **It saves very little.** Your language, your scenario, the tools you turned off and the list of agents seen (name, type, character,
  AI model and dates) are stored in `%APPDATA%\PixelOffice`.

## How it works

PixelOffice is a single local process, with no service or server:

| Tool | Open sessions | What each agent is doing |
|---|---|---|
| Claude Code | `claude agents --json` | transcripts in `~/.claude/projects` (or `CLAUDE_CONFIG_DIR`) |
| Qwen Code | `~/.qwen/sessions` (or `QWEN_HOME`) | transcripts in `~/.qwen/projects` |
| Copilot CLI | `~/.copilot/session-state` (or `COPILOT_HOME`) | events of each session, in the same folder |

A session appears after its first message. Tools you turn off are not read. Two limits to know about:

- Qwen Code does not record permission requests, so the character shows the action that is waiting for approval.
- Copilot Chat in VS Code is not monitored, only the `copilot` command.

These formats are not guaranteed to be stable, so an update of a tool may affect the details shown.
PixelOffice skips anything it doesn't recognize.

## Development

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download). The scene is rendered with
[MonoGame](https://monogame.net), and all the art is drawn in code, with no image files.

```powershell
git clone https://github.com/landim32/pixeloffice.git
cd pixeloffice
dotnet test
dotnet run --project src/PixelOffice -- /w
```

To build a self-contained executable:

```powershell
dotnet publish src/PixelOffice -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

To use it as a screen saver, make a copy of `PixelOffice.exe` named `PixelOffice.scr`.

```text
src/PixelOffice.Core/      agent monitoring, desk assignment and saved data (no UI)
src/PixelOffice/           window, scene, art, settings and translations
tests/PixelOffice.Tests/   xUnit tests
specs/                     specification of each feature
docs/design/               approved artwork
```

The project's rules are in its [constitution](.specify/memory/constitution.md). The specifications, the
constitution and the code comments are written in Portuguese.

Every push to `main` creates a version with [GitVersion](https://gitversion.net) and publishes a release. Commits
use the `fix:` prefix by default.

## License

[MIT](LICENSE)

PixelOffice is an independent project, not affiliated with or endorsed by Anthropic.
