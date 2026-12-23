# The Heist

*A third-person heist game, made in Unity, where you rob banks with guns and grenades across three escalating difficulty levels.*

![Unity](https://img.shields.io/badge/Unity-2022.3.38f1-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-green)

[![The Heist trailer](https://img.youtube.com/vi/4j9AYHGlWDE/hqdefault.jpg)](https://www.youtube.com/watch?v=4j9AYHGlWDE)

**[Trailer](https://www.youtube.com/watch?v=4j9AYHGlWDE)** · **[Gameplay](https://www.youtube.com/watch?v=68lUg47X0nE)**

## 🔎 overview/

**The Heist** is a third-person action game built in **Unity 2022.3.38f1**. You play a bank robber pulling off heists while fending off waves of police with guns and grenades, across three escalating difficulty levels.

- **Why:** It was a one-month exam project for the second year of the Video Game Programming course at AIV (Accademia Italiana dei Videogiochi). Five programmers worked under a hard deadline, much like in a game jam. The goal was to ship something playable under real constraints, and polish came second.
- **My role:** I built the player character and all of its controls. I also supported the combat system, the shoot system, the Global Event Manager integration and scene transitions.
- **What I learned:**
  - Working in a small team of programmers on a shared codebase, with all the coordination that implies.
  - Splitting responsibilities and keeping version control sane when everyone is touching gameplay code at once.
  - Taking a real project from an empty scene to a finished, playable build within a tight deadline.
- **Status:** Complete. Delivered and playable within its one-month scope.

## 🕹️ functional/

### Quick start

1. Clone the repo:
   ```
   git clone https://github.com/Manu2402/AIV_TheHeist.git
   ```
2. Open the `The Heist` folder with Unity 2022.3.38f1 (or the closest compatible Editor version you have installed).
3. Load the main scene and hit Play.

If you just want to run the game, the repo includes a ready-to-run build in the `The Heist - Build` folder.

### Usage

The controls cover the basics of a bank robber with a gun: movement, running, jumping, aiming, shooting, weapon switching, grenade throwing, and interacting with the environment (doors, loot, the weapon shop). The exact key bindings live in the in-game input map (`Inputs` asset), since they are rebindable through Unity's Input System and not hardcoded.

### Configuration

Most of the game's balancing is data-driven, through ScriptableObjects that keep the values out of the scripts:

- `WeaponData` / `FirstWeaponData` / `SecondWeaponData`: stats per weapon
- `ThrowableData`: grenade types and their behavior
- `ConsumableData` / `ItemData`: pickups and inventory items
- `WaveData`: enemy wave composition per difficulty level

A designer can tune difficulty, weapon damage or wave pacing by editing an asset, with no recompiling.

### Tech stack

- **Engine:** Unity 2022.3.38f1
- **Language:** C#
- **Camera:** Cinemachine (third-person follow camera)
- **Input:** Unity's Input System package (action-based bindings via a generated `Inputs` class)
- **Shaders/VFX:** ShaderLab + HLSL for custom effects

## ⚙️ technical/

### Architecture

The codebase is split into clearly separated systems, with no monolithic player or enemy class:

- **Player:** `PlayerController` owns the shared state (grounded status, movement direction, current weapon, health) and holds an array of `PlayerAbilityBase` components, one per capability (`PlayerMovement`, `PlayerJump`, `PlayerAim`, `PlayerShoot`, `PlayerChangeWeapon`, `PlayerCollision`, `PlayerInteract`, `PlayerCurrency`). Each ability is a self-contained `MonoBehaviour` that implements `OnInputDisabled` / `OnInputEnabled` / `StopAbility`. It is initialized with a reference back to the controller and listens directly to the new Input System's action callbacks. This is composition over a fat player script: a new capability means a new ability component, and the controller stays untouched.
- **Enemy AI:** Enemies are driven by a hand-written **Behavior Tree** (`Node`, `Selector`, `PrioritySelector`, `RandomSelector`, `Sequence`, `Inverter`, `UntilFail`), with a concrete tree per enemy archetype (`BehaviourTreePoliceOfficer`, `BehaviourTreeSniper`). Conditions (`CanFollowThePlayer`, `CanShootTheTarget`) and actions (`FollowTarget`, `MoveToTarget`, `ShootTheTarget`, `Crouch`, `Stunned`, `StayInIdle`) are swappable strategies. Different enemy types come from wiring the same nodes together in different combinations, without a bespoke state machine for each one.
- **Combat system:** It's based on interfaces and not on inheritance. Anything that can take damage implements `IDamageble`, and anything that deals damage implements `IDamager`. The HP bookkeeping lives in `HealthModule`, a plain serializable class (not a `MonoBehaviour`) that any object can own and delegate to. Damage is passed around as a `DamageContainer` struct.
- **Object pooling:** A singleton `Pooler` keeps a `Dictionary<string, GameObject[]>` keyed by pool name, with scene-load/unload hooks to tear pools down cleanly between levels. Requests go through an `IPoolRequester` / `PoolerRequest` abstraction. Concrete request types (`EnemyBulletRequest`, `EnemyDropRequest`) describe *what* to spawn, so the caller doesn't need to know the pooling internals.
- **Global Event Manager:** A static, enum-indexed event bus (`GlobalEventManager` + `GlobalEventIndex` + `GlobalEvent : UnityEvent<GlobalEventArgs>`). Event payloads are passed as an array of `ExtendedVariable`, a typed, name-tagged value wrapper, so there is no need for a fixed struct per event. Custom `PropertyDrawer` classes (`ExtendedVariableDrawer`, `GlobalEventToCastDrawer`) let designers wire up typed event arguments from the Inspector without writing code. This is the piece I integrated across systems, so that gameplay code (health, currency, waves) could talk to UI and audio without direct references.
- **Data-driven design:** Weapons, throwables, consumables and wave composition are all ScriptableObject assets with no hardcoded values, so tuning difficulty and balance doesn't require touching code.

### Design decisions

**Controller plus abilities for the player**

- **Options:** One large player script, or a controller-plus-abilities composition with one `MonoBehaviour` per capability, coordinated by a thin `PlayerController`.
- **Choice:** The player character and its full control surface were my main responsibility, and I went for the composition.
- **Outcome:** It was easier to hand off specific abilities to teammates. Each ability could also plug into the new Input System's action callbacks on its own, without funneling every input through one place.

Beyond that, I supported the integration of the combat and shoot systems, making sure `PlayerShoot` correctly implemented `IShooter` alongside the enemy-side shooter. I wired the player into the Global Event Manager for cross-system communication, and handled scene transitions (`ChangeScene`) so that player state persisted correctly across scene loads.

### Known limitations

Five people built this in one month while learning as they went, and it shows in a few places:

- The project was explicitly scoped as a game-jam-style exercise. Some systems favor "get it working" over "get it right," and occasional bugs were an accepted trade-off for hitting the deadline.
- We did no formal profiling or performance benchmarking. With five programmers and a month, a playable, feature-complete build took priority over optimization passes.

## License & credits

Released under the [MIT License](LICENSE).
