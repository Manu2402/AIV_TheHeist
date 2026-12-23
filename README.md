# The Heist

*A third-person heist game, made in Unity, where you rob banks with guns and grenades across three escalating difficulty levels.*

![Unity](https://img.shields.io/badge/Unity-2022.3.38f1-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-green)

[![The Heist trailer](https://img.youtube.com/vi/4j9AYHGlWDE/hqdefault.jpg)](https://www.youtube.com/watch?v=4j9AYHGlWDE)

**[Trailer](https://www.youtube.com/watch?v=4j9AYHGlWDE)** · **[Gameplay](https://www.youtube.com/watch?v=68lUg47X0nE)**

## 🔎 overview/

**The Heist** is a third-person action game built in **Unity 2022.3.38f1** as a one-month exam project during the second year of the Video Game Programming course at AIV (Accademia Italiana dei Videogiochi). You play a bank robber pulling off heists while fending off waves of police with guns and grenades, across three escalating difficulty levels.

- **Why:** It was made in a team of five programmers under a hard one-month deadline — essentially a game-jam-style exercise, not a polish exercise. The goal was to ship something playable under real constraints, not to produce a flawless product.
- **My role:** the player character and all of its controls, plus support on the combat system, the shoot system, the Global Event Manager integration, and scene transitions.
- **What I learned:**
  - Working inside a small team of programmers on a shared codebase, with all the coordination that implies.
  - Splitting responsibilities and keeping version control sane when everyone is touching gameplay code at once.
  - Taking a real project from an empty scene to a finished, playable build inside a tight deadline.
- **Status:** complete — one-month scope, delivered and playable.

## 🕹️ functional/

### Quick start

1. Clone the repo:
   ```
   git clone https://github.com/Manu2402/AIV_TheHeist.git
   ```
2. Open the `The Heist` folder with Unity 2022.3.38f1 (or the closest compatible Editor version you have installed).
3. Load the main scene and hit Play — or grab the prebuilt executable from the `The Heist - Build` folder in the repo if you just want to run it.

A ready-to-run build is included in the repo under `The Heist - Build`.

### Usage

Bank-robber-with-a-gun basics: movement, running, jumping, aiming, shooting, weapon switching, grenade throwing, and interacting with the environment (doors, loot, the weapon shop). Exact key bindings live in the in-game input map (`Inputs` asset), since they're rebindable through Unity's Input System rather than hardcoded.

### Configuration

Most of the game's balancing is data-driven through ScriptableObjects rather than hardcoded in scripts:
- `WeaponData` / `FirstWeaponData` / `SecondWeaponData` — stats per weapon
- `ThrowableData` — grenade types and their behavior
- `ConsumableData` / `ItemData` — pickups and inventory items
- `WaveData` — enemy wave composition per difficulty level

This means tuning difficulty, weapon damage, or wave pacing is a designer-facing task (edit an asset), not a recompile task.

### Tech stack

- **Engine:** Unity 2022.3.38f1
- **Language:** C#
- **Camera:** Cinemachine (third-person follow camera)
- **Input:** Unity's Input System package (action-based bindings via a generated `Inputs` class)
- **Shaders/VFX:** ShaderLab + HLSL for custom effects

## ⚙️ technical/

### Architecture

The codebase is split into clearly separated systems rather than one monolithic player/enemy blob:

- **Player**: `PlayerController` owns shared state (grounded status, movement direction, current weapon, health) and holds an array of `PlayerAbilityBase` components — one per capability (`PlayerMovement`, `PlayerJump`, `PlayerAim`, `PlayerShoot`, `PlayerChangeWeapon`, `PlayerCollision`, `PlayerInteract`, `PlayerCurrency`). Each ability is a self-contained `MonoBehaviour` that implements `OnInputDisabled` / `OnInputEnabled` / `StopAbility`, gets initialized with a reference back to the controller, and listens directly to the new Input System's action callbacks. This is effectively composition over a fat player script: adding a new capability means adding a new ability component, not touching the controller.
- **Enemy AI**: driven by a hand-rolled **Behavior Tree** (`Node`, `Selector`, `PrioritySelector`, `RandomSelector`, `Sequence`, `Inverter`, `UntilFail`), with concrete trees per enemy archetype (`BehaviourTreePoliceOfficer`, `BehaviourTreeSniper`). Conditions (`CanFollowThePlayer`, `CanShootTheTarget`) and actions (`FollowTarget`, `MoveToTarget`, `ShootTheTarget`, `Crouch`, `Stunned`, `StayInIdle`) are implemented as swappable strategies, so different enemy types are built by wiring together different combinations of the same nodes rather than writing bespoke state machines per enemy.
- **Combat system**: interface-driven rather than inheritance-driven — anything that can take damage implements `IDamageble`, anything that deals damage implements `IDamager`, and the actual HP bookkeeping lives in a plain serializable `HealthModule` class (not a `MonoBehaviour`) that any object can own and delegate to. Damage itself is passed around as a `DamageContainer` struct.
- **Object pooling**: a singleton `Pooler` keeps a `Dictionary<string, GameObject[]>` keyed by pool name, with scene-load/unload hooks to tear pools down cleanly between levels. Requests go through an `IPoolRequester` / `PoolerRequest` abstraction, with concrete request types (`EnemyBulletRequest`, `EnemyDropRequest`) describing *what* to spawn without the caller needing to know pooling internals.
- **Global Event Manager**: a static, enum-indexed event bus (`GlobalEventManager` + `GlobalEventIndex` + `GlobalEvent : UnityEvent<GlobalEventArgs>`), where event payloads are passed as an array of `ExtendedVariable` (a typed, name-tagged value wrapper) rather than a fixed struct per event. It ships with custom `PropertyDrawer` (`ExtendedVariableDrawer`, `GlobalEventToCastDrawer`) so designers can wire up typed event arguments from the Inspector instead of code. This is the piece I integrated across systems so that gameplay code (health, currency, waves) could talk to UI and audio without direct references.
- **Data-driven design**: weapons, throwables, consumables, and wave composition are all ScriptableObject assets rather than hardcoded values, so difficulty/balance tuning doesn't require touching code.

### Design decisions

**Controller plus abilities for the player**

- **Choice:** My main ownership was the player character and its full control surface — deciding to build it as a controller-plus-abilities composition (one `MonoBehaviour` per capability, coordinated by a thin `PlayerController`) instead of one large player script.
- **Outcome:** That made it easier to hand off specific abilities to teammates and to plug into the new Input System's action callbacks per-ability instead of funneling every input through one place.

Beyond that, I supported the combat system and shoot system integration (making sure `PlayerShoot` correctly implemented `IShooter` alongside the enemy-side shooter), wired the player into the Global Event Manager for cross-system communication, and handled scene transitions (`ChangeScene`) so player state persisted correctly across scene loads.

### Known limitations

This was built in one month by five people learning as they went, and it shows in a few places:
- As the original README notes, the project was explicitly scoped as a game-jam-style exercise: some systems favor "get it working" over "get it right," and occasional bugs were an accepted trade-off for hitting the deadline.
- No formal profiling or performance benchmarking was done — with five programmers and a month, the priority was a playable, feature-complete build over optimization passes.

## License & credits

Released under the [MIT License](LICENSE).
