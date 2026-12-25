# Pac-Man

Always loved this game, so I wanted to build one from scratch and get it as close to the real arcade version as I could - sprites, sounds, timing, all of it. Not some reskinned clone, really trying to nail the original feel here.

Got most of the groundwork from [The Pac-Man Dossier by Jamey Pittman](https://pacman.holenet.info/) and stuck pretty close to what it lays out. Used minimal AI on this one, wanted to think most of it through myself.

## Screenshots

<table>
  <tr>
    <td><img src="screenshots/gameplay1.png" width="300"/></td>
    <td><img src="screenshots/gameplay2.png" width="300"/></td>
    <td><img src="screenshots/gameplay3.png" width="300"/></td>
  </tr>
</table>

## Running It

Desktop: `dotnet run`

Web: the same C# compiled to WebAssembly, in `web/`. Needs the .NET WebAssembly tools once: `dotnet workload install wasm-tools`

```
cd web
dotnet run                  # play locally
dotnet publish -c Release   # static site in bin/Release/net10.0/publish/wwwroot
```

## What's Left

- Intricate ghost house logic (global/local dot counters, mentioned in dossier still needs finishing)
- Small bug fixes, mostly around sound and collision edge cases
- Cleaning up and categorizing the code so it reads better
- Optimization by cutting out redundant rendering and calculations
- More accurate timers and timer settings across levels

## Future Work

- Bring in Ms. Pac-Man since most of the groundwork is already there

## Reference / Assets

- Dossier: https://pacman.holenet.info
- Sprites: https://www.spriters-resource.com/arcade/pacman
- Sounds: https://sounds.spriters-resource.com/arcade/pacman

## Built With
- RayLib (C#)
