# PixelartHra

A pixel-art RPG about a family house with something under it. Explore the rooms, poke at everything, and get into side-view fights with their own combat system.

![Dad opens a portal in the basement](docs/media/portal.webp)

**Unity 2021.1.7f1 · C# · Yarn Spinner · February to September 2021** · [Download for Windows](../../releases/tag/windows-build)

## About

The game started in February 2021 as a character walking between rooms. Over seven months it grew a dialogue system, saves, an inventory with equipment and stats, shops, rebindable keys and a complete fighting system. In summer the work turned to the story: a hand-drawn house, a dad in a lab coat and a hole in the basement floor.

It was never finished. The name of the last backup says why: *"Probably the last backup, I'm quitting the game, story-driven games aren't for me."*

| | |
|---|---|
| ![Exploring the house](docs/media/house.webp) | ![A fight in the arena](docs/media/fight.webp) |
| Much of the house can be inspected | Fights switch to a side view with attacks, blocks and critical hits |
| ![Outside the house](docs/media/house-exterior.png) | ![Bathroom mirror](docs/media/bathroom-mirror.png) |
| The exterior, with day, dusk and night versions | The mirror reflects where you stand and face |
| ![Name entry](docs/media/name-entry.png) | ![Fridge](docs/media/fridge-line.png) |
| You name yourself by walking around a keyboard | A note left for a dialogue that was cut |

## Controls

| Key | Action |
|---|---|
| <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> | Move |
| <kbd>E</kbd> / <kbd>X</kbd> | Interact and confirm / cancel |
| <kbd>Tab</kbd> | Items, stats and controls |
| <kbd>J</kbd> <kbd>K</kbd> <kbd>L</kbd> | Fight moves |
| <kbd>1</kbd> | Start a test fight |

## Videos

GitHub can't play larger videos in the browser. Open one and choose **View raw** to download it.

| Video | Length | What it shows |
|---|---|---|
| [Waking up](docs/videos/01-waking-up.mp4) | 1:04 | Menu, name entry and the bedroom |
| [The house](docs/videos/02-the-house.mp4) | 2:54 | Every room, with the taps, mirror and basement |
| [Dad and the portal](docs/videos/03-dad-and-the-portal.mp4) | 0:56 | The unfinished story scene, re-enabled in the editor for the recording |
| [First fight](docs/videos/04-the-blue-fighter.mp4) | 0:58 | A full fight, started with the test key |
| [Second enemy](docs/videos/05-koroks.mp4) | 0:27 | Another opponent, swapped in through the editor |
| [Unity editor tour](docs/videos/06-unity-editor.mp4) | 6:26 | House map, prefabs, animations, shop and concept art |
| [Code tour](docs/videos/07-code-tour.mp4) | 2:59 | Rooms, dialogue, fights, inventory and saves |

## Concept art

| | | |
|---|---|---|
| ![House sketch](docs/media/concepts/dom.png) | ![House by day](docs/media/concepts/DayDom.png) | ![House by night](docs/media/concepts/NightDom.png) |
| First sketch of the house | Final day version | Final night version |
| ![Fight mockup](docs/media/concepts/Sketch1.png) | ![Fight mockup](docs/media/concepts/Sketch2.png) | ![Fight mockup](docs/media/concepts/Sketch3.png) |
| Fight screen, first draft | Second draft | Third draft |
| ![Player concept](docs/media/concepts/playerconcept.png) | ![Dad concept](docs/media/concepts/tatko.png) | ![Crowned character](docs/media/concepts/satelercolorconcept.png) |
| The player began in a blue shirt | Dad, before his sprite sheet | A crowned character who never appeared |

## Inside Unity

| | |
|---|---|
| ![House tilemap](docs/media/editor-house-tilemap.png) | ![Fight animator](docs/media/editor-animator.png) |
| The house lives in one large scene | Animation events decide when a hit lands |

## Code worth a look

- [`Basement.cs`](Project/Assets/Scripts/Events/Basement.cs#L206-L249) and [`Tatko.yarn`](Project/Assets/Dialogues/Tatko.yarn): the portal scene, directed from dialogue and code together.
- [`FightPlayerController.cs`](Project/Assets/Scripts/Fight/FightPlayerController.cs#L483-L507): hit detection and critical hits.
- [`RoomTransition.cs`](Project/Assets/Scripts/Core/RoomTransition.cs#L17-L30): fading and moving between rooms in one scene.
- [`SaveSystem.cs`](Project/Assets/Scripts/Saving/SaveSystem.cs#L23-L54): saves the position, characters, inventory, stats and story flags.

<details>
<summary><b>How it fits together</b></summary>

```mermaid
flowchart TB
    Menu[["Menu scene"]]
    Over[["GameOver scene"]]
    Keys[/"InputManager and key bindings"/]
    Prefs[("Unity PlayerPrefs")]
    Menu -->|New Game or Continue| GM

    subgraph Level["Level scene"]
        GM["GameManager and shared game state"]
        Save["SaveSystem"]
        Player["Name keyboard and overworld player"]
        Rooms["Room triggers and virtual cameras"]
        Story["Yarn, object descriptions and paths"]
        Gear[("Inventory, equipment and stats")]
        Debug["Shipped DebugSwitch"]
        Spawn["SpawnManager"]
        Fight["Fight player and enemy Animators"]
        Arena[("DefaultScene arena prefab")]
        Sound["AudioManager and mixer"]

        GM -->|loads or resets| Save
        Save -->|position or name entry| Player
        Player -->|walks into| Rooms
        Player -->|interacts with| Story
        Story -->|variable and progress updates| Save
        Save <--> Gear
        Debug -->|top-row 1 or fs| GM
        GM -->|transition invokes| Spawn
        Spawn -->|instantiates enemy| Fight
        Fight -->|Enemy.Awake inserts| Arena
        Gear -->|equipment and stats| Fight
        Fight -->|enemy defeated and rewards| GM
        GM -->|result dismissed| Player
        Rooms -->|water callbacks| Sound
        Story -->|dialogue and event effects| Sound
        Fight -->|hits and blocks| Sound
    end

    Keys -->|movement and interaction| Player
    Keys -->|attack and movement| Fight
    Save <-->|save or load| Prefs
    Fight -->|player death| Over
    Over -->|continue| GM
```

</details>

## How it grew

| 2021 | Milestone, from the original backup names |
|---|---|
| 14 February | First line in the story notes |
| 22 March | Dialogue system rewritten |
| 9 April | Dialogue sounds, scalable UI, sound manager |
| 14 April | Pixel-perfect rendering on 18×18 tiles |
| 17 May | Enemy AI done |
| 31 May | Inventory and its UI done |
| 13 June | Critical hits and tiredness, fight system nearly complete |
| 18 June | "CORE DONE", shops finished |
| 8 July | Story begins: the house and the basement |
| 6 August | House art, interiors and a pool |
| 3 September | Last version |

## Open the project

1. Clone with [Git LFS](https://git-lfs.com) installed.
2. Open the `Project` folder in Unity **2021.1.7f1**.
3. Open `Assets/Scenes/Menu.unity` and press Play.

**Third-party packages:** Text Animator by Febucci, Yarn Spinner, Unity 2D Extras, TextMesh Pro, PlayerPrefs Editor.
**Thanks:** corrox and matija for help with coding. Undertale was the inspiration.

<sub>Restored from 28 dated backups. See [project history](docs/HISTORY.md).</sub>
