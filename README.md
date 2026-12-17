# Beachhead 2026

Hold Outpost 07 against five waves from every direction. You start with a pistol. By the last wave, you have an antimatter gun and 60 seconds to stop 100 soldiers.

**[Download for Windows](https://github.com/bondcreator/Beachhead-2026/raw/refs/heads/main/Windows/Beachhead2026.exe)** · [All downloads](https://github.com/bondcreator/Beachhead-2026/tree/main/Windows)

Save **Beachhead2026.exe** and double-click it on a 64-bit Windows PC. Choose **Start Game**. The game runs offline in its own window, with all models and sounds inside the EXE. No installer or Blender required. The executable is unsigned, so Windows may show a warning.

![The final wave at Outpost 07 with a helicopter dropping troops in front of the mountains](Outpost.png)

## Playing

Move the mouse to turn through 360°. Red arrows on the edges of the screen point to enemies outside your view. An arrow at the bottom means someone is behind you.

| Input | Action |
| --- | --- |
| Mouse | Turn and aim |
| Left click or hold | Fire. The weapon reloads automatically. |
| Middle click or Esc | Pause or resume |

Watch the tracers. A shot takes time to reach its target, so you can turn toward the next group while rounds are still in flight.

## Five waves

| Wave | Weapon | Soldiers |
| --- | --- | ---: |
| 1 | Pistol | 10 |
| 2 | Twin Gold pistols | 25 |
| 3 | P900 | 35 |
| 4 | Rocket launcher | 50 |
| 5 | Antimatter gun | 100 |

Only soldiers count toward the objective. Tanks, drones, helicopters and planes can still damage your shield. In the final wave, hit a group with an orb to pull nearby enemies into a black hole. Every 25 kills fully restores your shield.

Open **Developer Console** from the home or pause menu to try any wave, lock a weapon or enable invincibility.

## Building from source

Run `.\Build.ps1` from PowerShell on 64-bit Windows with the .NET Framework 4.x C# compiler. The build embeds the models and sound effects from `data.gz` in a single executable. Run `.\Beachhead2026.exe --verify` to simulate the campaign at 60, 144 and 400 updates per second. The results appear in `simulation.txt`.

## Credits

**The Mind** · Satya Karthik Bhadrachalam  
**Development, art and sound** · Clankers
