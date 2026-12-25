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

// Browsers only allow sound after a tap, click or key press, so the game waits for one.
// Listening from the start means a press during loading counts too.
const pressed = new Promise(resolve => {
  addEventListener('keydown', resolve, { once: true });
  addEventListener('click', resolve, { once: true });
  addEventListener('pointerup', resolve, { once: true }); // a swipe is not a click
});

// Stop the arrow keys from scrolling the page the game is embedded in
addEventListener('keydown', e => { if (e.key.startsWith('Arrow')) e.preventDefault(); });

const { getAssemblyExports, getConfig, runMain } = await dotnet
  .withModuleConfig({ canvas })
  .create();
await runMain();
const game = (await getAssemblyExports(getConfig().mainAssemblyName)).PacManGame.Program;

start.textContent = matchMedia('(pointer: coarse)').matches ? 'TAP TO START\n\nSWIPE TO MOVE' : 'PRESS ANY KEY';
await pressed;
start.remove();
game.Start(Number(localStorage.getItem(KEY)) || 0);

// Touch: swipe anywhere to turn. It counts as soon as the finger has moved far enough, and then
// measures again from there, so one long drag can steer through several corners.
const SWIPE = 24; // CSS pixels
let finger = null;
addEventListener('pointerdown', e => {
  if (e.pointerType !== 'mouse') finger = { id: e.pointerId, x: e.clientX, y: e.clientY };
});
addEventListener('pointermove', e => {
  if (e.pointerId !== finger?.id) return;
  const dx = e.clientX - finger.x, dy = e.clientY - finger.y;
  if (Math.max(Math.abs(dx), Math.abs(dy)) < SWIPE) return;
  if (Math.abs(dx) > Math.abs(dy)) game.Steer(Math.sign(dx), 0);
  else game.Steer(0, Math.sign(dy));
  finger.x = e.clientX;
  finger.y = e.clientY;
});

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
