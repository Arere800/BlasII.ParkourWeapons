# Parkour Weapons (Blasphemous 2)

Improves movement with the weapons: more pogos, cancelable plunges and a whip that grapples to enemies.

| Weapon | What it does | Button |
|---|---|---|
| Sarmiento & Centella | Unlimited pogos in the air, always with the same bounce force. Each pogo that hits refreshes the double jump and air dash | Down attack in the air (as usual) |
| Sarmiento & Centella | Silver Cross no longer gives an upward impulse or counts as a pogo | — |
| Ruego al Alba | Cancel the plunging attack in mid-air (refreshes the double jump and air dash) | Flask (heal) |
| Ruego al Alba | Steer the plunge left or right while falling | Move left / right |
| Embrujo | Grapple to distant enemies: pulls you next to them with invulnerability and no contact damage | Whip grapple (as usual) |

## Requirements

- **Blasphemous 2** (version 3.0.0)
- **MelonLoader** and **[Modding API](https://github.com/BrandenEK/BlasII.ModdingAPI) 2.1.0** or newer

## Installation

**With the Blasphemous Mod Installer (recommended):** search for **Parkour Weapons** and click install.

**Manually:** download `ParkourWeapons.zip` from the [latest release](../../releases/latest) and extract it into the game's `Modding` folder (it contains `plugins/ParkourWeapons.dll`).

## FPS counter

The mod includes an optional performance counter in the top-left corner of the screen:

- **FPS**, colored green / yellow / red.
- Average frame time and the **worst frame** of the last half second (useful to spot stutters).
- **Time used by Parkour Weapons** in each frame, so you can check that the mod doesn't affect performance.

Press **F10** to show or hide it, or set `showFps` to `true` in the config file.

## Configuration

Options are in `Modding/config/Parkour Weapons.cfg` (created on first launch). Restart the game after changing them.

| Option | Default | Meaning |
|---|---|---|
| `rapierExtraPogos` | true | Allow more pogos in a row |
| `rapierMaxPogos` | 999 | Maximum pogos in a row (the game allows 2) |
| `rapierPogoRefreshesMovement` | true | Each pogo that hits refreshes the double jump and air dash |
| `rapierConstantPogoForce` | true | The bounce always has the maximum force |
| `rapierAirCrossNoImpulse` | true | Silver Cross gives no upward impulse |
| `bladePlungeCancel` | true | Allow canceling the plunging attack |
| `bladePlungeCancelButton` | `Flask` | Button to cancel: `Flask`, `Jump`, `Dash`, `Attack`, `Prayer`, `WeaponArt`... |
| `bladePlungeFastFallSpeed` | 20 | Fall speed from which the long plunge can be canceled |
| `bladePlungeCancelRefreshesMovement` | true | Canceling refreshes the double jump and air dash |
| `bladePlungeSteer` | true | Allow steering the plunge |
| `bladePlungeSteerSpeed` | 6 | Sideways speed while steering |
| `whipEnemyGrapple` | true | Embrujo can grapple to distant enemies |
| `whipAttackRange` | 6 | Up to this distance the original grab attack is used |
| `whipGrappleRange` | 9 | Maximum grapple distance |
| `whipStopDistance` | 1.5 | Distance from the enemy where the pull stops |
| `whipStuckAnimTime` | 0.1 | Seconds before forcing the fall animation if it gets stuck |
| `whipContactProtectionExtra` | 0.23 | Extra seconds of protection after the pull |
| `showFps` | false | Show the FPS counter |
| `fpsToggleKey` | `F10` | Key to show/hide the FPS counter (empty = no key) |
| `debugLog` | false | Write what the mod is doing to the MelonLoader log |

## Credits

- Mod by **Arere800**
- [Modding API](https://github.com/BrandenEK/BlasII.ModdingAPI) by BrandenEK
