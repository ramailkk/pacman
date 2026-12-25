import { dotnet } from './_framework/dotnet.js';

const STEP = 1000 / 60;          // the game logic runs at a fixed 60 FPS
const KEY = 'pacman.highscore';
const canvas = document.getElementById('canvas');
const start = document.getElementById('start');

// Scale to the largest whole multiple of the 224x288 arcade screen that fits, so pixels stay
// square. It has to be a transform: raylib resizes its buffer to match any CSS width/height.
function fit() {
  const n = Math.floor(Math.min(innerWidth / 224, innerHeight / 288) * devicePixelRatio);
  canvas.style.transform = `scale(${Math.max(n, 1) * 224 / devicePixelRatio / canvas.width})`;
}
addEventListener('resize', fit);
fit();

// Browsers only allow sound after a click or key press, so the game waits for one.
// Listening from the start means a press during loading counts too.
const pressed = new Promise(resolve => {
  addEventListener('keydown', resolve, { once: true });
  addEventListener('click', resolve, { once: true });
});

// Stop the arrow keys from scrolling the page the game is embedded in
addEventListener('keydown', e => { if (e.key.startsWith('Arrow')) e.preventDefault(); });

const { getAssemblyExports, getConfig, runMain } = await dotnet
  .withModuleConfig({ canvas })
  .create();
await runMain();
const game = (await getAssemblyExports(getConfig().mainAssemblyName)).PacManGame.Program;

start.textContent = 'PRESS ANY KEY';
await pressed;
start.remove();
game.Start(Number(localStorage.getItem(KEY)) || 0);

addEventListener('visibilitychange', () => {
  // Frames stop in a hidden tab, so silence the audio with them
  for (const d of window.miniaudio?.devices ?? [])
    document.hidden ? d?.webaudio.suspend() : d?.webaudio.resume();
  if (document.hidden) localStorage.setItem(KEY, game.GetHighScore());
});

let last = performance.now(), owed = 0;
requestAnimationFrame(function tick(now) {
  requestAnimationFrame(tick);
  owed += Math.min(now - last, 100);   // don't fast-forward after a long stall
  last = now;
  // 1 ms of slack so a 60 Hz display runs exactly one step per refresh despite timer jitter
  while (owed >= STEP - 1) {
    game.Frame();
    owed -= STEP;
  }
});
