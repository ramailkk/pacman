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

## The Web Branch

This branch is only the browser version: the same C#, compiled to WebAssembly. Every push to it deploys to GitHub Pages. The desktop game lives on `main`.

Play with the arrow keys or WASD. On a touchscreen, swipe anywhere to turn.

Run it locally (`wasm-tools` is a one-time install):

```
dotnet workload install wasm-tools
dotnet run
```

Bring in the latest changes from `main` and deploy them:

```
git switch web
git merge main
git push
```

Sounds are OGG here and WAV on `main`, so a new or changed sound needs converting: `ffmpeg -i new.wav -c:a libvorbis -q:a 5 assets/sounds/new.ogg`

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
