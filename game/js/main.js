// Gök Kılıcı — özgün bir idle/clicker RPG. Görsel efektler: pixelfx (MIT).
import { createFrame, clearFrame, createFx, composite, createAct, painterFor, HERO, DUMMY_PAL } from "../pixelfx/core/index.js";
import { MONSTERS, CRITTERS, BIOMES, makeBackdrop, COMPANION_PALS } from "./sprites.js";

// ============================================================ efekt modülleri
const IDS = [
  "melee/sword-slash", "melee/double-slash", "melee/spin-slash", "impacts/hit-spark", "impacts/crit-hit",
  "ui/damage-number", "ui/crit-number", "ui/combo-counter", "ui/achievement", "ui/level-up", "ui/confetti",
  "spawn/poof", "spawn/coin-drop", "pickups/chest-open", "shadow/dark-explosion", "shadow/shadow-flames",
  "critters/flying-skull", "critters/ghost", "critters/eyeball", "critters/bat", "lightning/lightning-strike",
  "status/haste", "status/rage", "holy/blessing", "holy/halo", "projectiles/arrow", "projectiles/plasma-shot",
  "projectiles/energy-disc", "projectiles/laser-bolt", "transitions/diamond-wipe", "arcane/magic-circle-cast",
  ...BIOMES.map((b) => b.weather),
];
const FX = {};
await Promise.all([...new Set(IDS)].map(async (id) => (FX[id] = await import(`../pixelfx/fx/${id}.js`))));

// ============================================================ sabitler
const W = 320, H = 180, GY = 150, HX = 116, EX = 232;
const SAVE_KEY = "gok-kilici-save-v1";
const KILLS_PER_STAGE = 10;

const PAL = {
  gold: ["#2a1405", "#5c3008", "#9a5a0e", "#d48e18", "#f5b92c", "#ffde5e", "#fff4bc", "#ffffff"],
  white: ["#1a1a2a", "#2e3050", "#4a5080", "#7a88c0", "#a8c0f0", "#d0e4ff", "#f0f8ff", "#ffffff"],
  fire: ["#2a0806", "#6a1408", "#b02a0a", "#e85a10", "#ff9a20", "#ffd040", "#fff0a0", "#ffffff"],
  arcane: ["#12062a", "#2a0e5c", "#4c1c9a", "#7a3ad8", "#a86cff", "#d0a8ff", "#f0e0ff", "#ffffff"],
  volt: ["#061026", "#0c2860", "#1450b0", "#2a8cf0", "#5cc0ff", "#a0e4ff", "#e0f8ff", "#ffffff"],
  toxic: ["#0a1a06", "#1a3a0c", "#2e6a14", "#4aa020", "#7ad83a", "#b8ff70", "#eaffc8", "#ffffff"],
};

const COMPANIONS = [
  { name: "Okçu Lena", role: "Ok yağmuru", cost: 50, dps: 5, shot: "projectiles/arrow", opts: {} },
  { name: "Büyücü Orin", role: "Gizem küreleri", cost: 450, dps: 38, shot: "projectiles/plasma-shot", opts: { palette: PAL.arcane, size: 5 } },
  { name: "Bekçi Taran", role: "Kalkan diski", cost: 4200, dps: 290, shot: "projectiles/energy-disc", opts: { size: 7 } },
  { name: "Ateş Cadısı Mira", role: "Kor topları", cost: 4.2e4, dps: 2300, shot: "projectiles/plasma-shot", opts: { palette: PAL.fire, size: 6 } },
  { name: "Şimşek Rahibi Ezra", role: "Yıldırım oku", cost: 5e5, dps: 2.1e4, shot: "projectiles/laser-bolt", opts: { palette: PAL.volt, length: 34 } },
  { name: "Taş Dev Borr", role: "Zehirli taş", cost: 7e6, dps: 2.2e5, shot: "projectiles/plasma-shot", opts: { palette: PAL.toxic, size: 7 } },
  { name: "Ay Avcısı Selin", role: "Gümüş ok", cost: 1.1e8, dps: 2.6e6, shot: "projectiles/arrow", opts: { palette: PAL.white } },
  { name: "Ejder Lordu Kaan", role: "Ejder ateşi", cost: 2e9, dps: 3.4e7, shot: "projectiles/energy-disc", opts: { palette: PAL.fire, size: 9 } },
];

const SKILLS = [
  { key: "bolt", name: "Yıldırım Hükmü", icon: "⚡", unlock: 2, dur: 0, cd: 22, desc: "Düşmana dev bir yıldırım indirir (40× vuruş hasarı)." },
  { key: "clone", name: "Ruh Fırtınası", icon: "🌀", unlock: 5, dur: 15, cd: 70, desc: "15 sn boyunca saniyede 12 otomatik vuruş." },
  { key: "rage", name: "Savaş Narası", icon: "🔥", unlock: 9, dur: 20, cd: 60, desc: "20 sn boyunca yoldaş hasarı ×3." },
  { key: "greed", name: "Altın Bereketi", icon: "💰", unlock: 14, dur: 25, cd: 90, desc: "25 sn boyunca kazanılan altın ×3." },
  { key: "fate", name: "Kader Gözü", icon: "👁", unlock: 20, dur: 20, cd: 80, desc: "20 sn boyunca kritik şansı +%35." },
];

const ARTIFACTS = [
  { name: "Ejder Pençesi", icon: "🗡", max: 999, desc: (l) => `Vuruş hasarı +%${l * 25}` },
  { name: "Kadim Sancak", icon: "🚩", max: 999, desc: (l) => `Yoldaş hasarı +%${l * 25}` },
  { name: "Kral Kesesi", icon: "👛", max: 999, desc: (l) => `Altın +%${l * 20}` },
  { name: "Kader Zarı", icon: "🎲", max: 30, desc: (l) => `Kritik şansı +%${l}, kritik hasarı +${(l * 0.5).toFixed(1)}×` },
  { name: "Kum Saati", icon: "⏳", max: 15, desc: (l) => `Boss süresi +${l * 2} sn` },
  { name: "Rüzgâr Tüyü", icon: "🪶", max: 10, desc: (l) => `Yetenek bekleme süresi -%${l * 5}` },
];

const ACHIEVEMENTS = [
  { id: "boss1", name: "İlk Boss", title: "BASARIM", text: "ILK BOSS", test: () => S.bossKills >= 1, reward: 2 },
  { id: "st10", name: "Aşama 10", title: "BASARIM", text: "ASAMA 10", test: () => S.maxStage >= 10, reward: 3 },
  { id: "taps500", name: "500 Vuruş", title: "BASARIM", text: "500 VURUS", test: () => S.taps >= 500, reward: 3 },
  { id: "st25", name: "Aşama 25", title: "BASARIM", text: "ASAMA 25", test: () => S.maxStage >= 25, reward: 5 },
  { id: "comp8", name: "Tam Ekip", title: "BASARIM", text: "TAM EKIP", test: () => S.comps.every((l) => l > 0), reward: 5 },
  { id: "pres1", name: "İlk Yükseliş", title: "BASARIM", text: "YUKSELIS", test: () => S.prestiges >= 1, reward: 8 },
  { id: "st50", name: "Aşama 50", title: "BASARIM", text: "ASAMA 50", test: () => S.maxStage >= 50, reward: 10 },
  { id: "combo100", name: "100 Kombo", title: "BASARIM", text: "100 KOMBO", test: () => S.bestCombo >= 100, reward: 6 },
  { id: "st100", name: "Aşama 100", title: "BASARIM", text: "ASAMA 100", test: () => S.maxStage >= 100, reward: 20 },
];

// ============================================================ durum
const fresh = () => ({
  gold: 0, stage: 1, kill: 0, maxStage: 1, farming: false, sword: 1, comps: COMPANIONS.map(() => 0),
  stones: 0, stonesTotal: 0, arts: ARTIFACTS.map(() => 0), prestiges: 0, taps: 0, bossKills: 0, kills: 0,
  bestCombo: 0, runMax: 1, ach: {}, cds: SKILLS.map(() => 0), last: Date.now(), muted: false,
});
let S = fresh();
try {
  const raw = localStorage.getItem(SAVE_KEY);
  if (raw) S = { ...fresh(), ...JSON.parse(raw) };
} catch {}
let resetting = false;
const save = () => {
  if (resetting) return;
  S.last = Date.now();
  try { localStorage.setItem(SAVE_KEY, JSON.stringify(S)); } catch {}
};

// ============================================================ ekonomi
const enemyHp = (st) => 10 * Math.pow(1.5, st - 1) * (st > 60 ? Math.pow(1.02, st - 60) : 1);
const bossMul = 7;
const goldMul = () => (1 + S.arts[2] * 0.2) * (active("greed") ? 3 : 1);
const goldFor = (st, boss) => Math.ceil(enemyHp(st) * 0.02 * (boss ? 5 : 1) * goldMul());
const allMul = () => 1 + S.stonesTotal * 0.1;
const milestone = (l) => (l >= 10 ? 2 : 1) * (l >= 25 ? 2 : 1) * (l >= 50 ? 2 : 1) * Math.pow(2, Math.floor(l / 100)) * Math.pow(1.5, Math.max(0, Math.floor((l - 100) / 50)));
const compDps = (i, l = S.comps[i]) => (l ? COMPANIONS[i].dps * l * milestone(l) : 0);
const totalDps = () => COMPANIONS.reduce((a, _, i) => a + compDps(i), 0) * (1 + S.arts[1] * 0.25) * allMul() * (active("rage") ? 3 : 1);
const swordBase = (l = S.sword) => l * Math.pow(1.05, l) * milestone(l);
const tapDmg = () => (swordBase() + totalDps() * 0.01) * (1 + S.arts[0] * 0.25) * allMul();
const swordCost = (l = S.sword) => Math.ceil(5 * Math.pow(1.074, l));
const compCost = (i, l = S.comps[i]) => Math.ceil(COMPANIONS[i].cost * Math.pow(1.075, l));
const critChance = () => Math.min(0.9, 0.03 + S.arts[3] * 0.01 + (active("fate") ? 0.35 : 0));
const critMul = () => 4 + S.arts[3] * 0.5;
const bossTime = () => 30 + S.arts[4] * 2;
const skillCd = (i) => SKILLS[i].cd * (1 - S.arts[5] * 0.05);
const artCost = (i) => 1 + S.arts[i];
const PRESTIGE_AT = 25;
const stonesForPrestige = () => (S.runMax < PRESTIGE_AT ? 0 : Math.floor(Math.pow((S.runMax - PRESTIGE_AT + 5) / 5, 1.6)) + 1);

// çoklu satın alma toplam maliyeti
function bulk(costFn, lvl, n, money) {
  let total = 0, k = 0;
  const cap = n === "max" ? 10000 : n;
  while (k < cap) {
    const c = costFn(lvl + k);
    if (n === "max" && total + c > money) break;
    total += c;
    k++;
  }
  return { n: k, cost: total };
}

// ============================================================ biçimlendirme
const SUF = ["", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"];
function fmt(n) {
  if (!isFinite(n)) return "∞";
  if (n < 1000) return String(Math.floor(n));
  const e = Math.floor(Math.log10(n) / 3);
  let suf;
  if (e < SUF.length) suf = SUF[e];
  else { const k = e - SUF.length; suf = String.fromCharCode(97 + Math.floor(k / 26) % 26) + String.fromCharCode(97 + (k % 26)); }
  const v = n / Math.pow(10, e * 3);
  return (v < 10 ? v.toFixed(2) : v < 100 ? v.toFixed(1) : Math.floor(v)) + suf;
}
const fmtPx = (n) => fmt(n).toUpperCase();

// ============================================================ ses (WebAudio, sentez)
let AC = null;
function audio() {
  if (!AC) try { AC = new (window.AudioContext || window.webkitAudioContext)(); } catch {}
  if (AC?.state === "suspended") AC.resume();
  return AC;
}
function tone(freq, dur, type = "square", vol = 0.06, slide = 0, delay = 0) {
  if (S.muted) return;
  const a = audio(); if (!a) return;
  const t = a.currentTime + delay, o = a.createOscillator(), g = a.createGain();
  o.type = type; o.frequency.setValueAtTime(freq, t);
  if (slide) o.frequency.exponentialRampToValueAtTime(Math.max(20, freq + slide), t + dur);
  g.gain.setValueAtTime(vol, t); g.gain.exponentialRampToValueAtTime(0.0001, t + dur);
  o.connect(g).connect(a.destination); o.start(t); o.stop(t + dur + 0.02);
}
function noise(dur, vol = 0.08, hp = 800, delay = 0) {
  if (S.muted) return;
  const a = audio(); if (!a) return;
  const n = Math.floor(a.sampleRate * dur), b = a.createBuffer(1, n, a.sampleRate), d = b.getChannelData(0);
  for (let i = 0; i < n; i++) d[i] = (Math.random() * 2 - 1) * (1 - i / n) ** 2;
  const s = a.createBufferSource(), f = a.createBiquadFilter(), g = a.createGain();
  f.type = "highpass"; f.frequency.value = hp; g.gain.value = vol; s.buffer = b;
  s.connect(f).connect(g).connect(a.destination); s.start(a.currentTime + delay);
}
const SFX = {
  hit: () => { noise(0.07, 0.05, 1800); tone(220 + Math.random() * 60, 0.06, "square", 0.025, -120); },
  crit: () => { noise(0.14, 0.09, 900); tone(660, 0.12, "sawtooth", 0.04, -400); },
  coin: () => { tone(988, 0.07, "square", 0.03); tone(1319, 0.12, "square", 0.03, 0, 0.06); },
  boss: () => { noise(0.6, 0.12, 120); tone(110, 0.5, "sawtooth", 0.06, -70); },
  skill: () => { tone(330, 0.25, "triangle", 0.06, 500); noise(0.2, 0.04, 2500); },
  buy: () => { tone(523, 0.06, "square", 0.03); tone(784, 0.09, "square", 0.03, 0, 0.05); },
  level: () => [523, 659, 784, 1047].forEach((f, i) => tone(f, 0.14, "square", 0.035, 0, i * 0.07)),
  fail: () => tone(200, 0.5, "triangle", 0.06, -120),
};

// ============================================================ sahne
const canvas = document.getElementById("view");
const ctx = canvas.getContext("2d");
const F = createFrame(W, H);
const img = new ImageData(W, H);
let biomeIdx = -1, backdrop = null, weather = null;
const biomeOf = (st) => Math.floor((st - 1) / 5) % BIOMES.length;
function setBiome(i) {
  biomeIdx = i;
  backdrop = makeBackdrop(BIOMES[i], W, H, GY, i + 3);
  const wm = FX[BIOMES[i].weather].meta;
  weather = createFx(FX[BIOMES[i].weather], { x: wm.origin[0], y: GY + (wm.origin[1] - 170), light: 0.8 });
  weather.update(3);
}
setBiome(biomeOf(S.stage));

const effects = []; // { fx, layer: 'world'|'screen', kind }
const clean = (o) => Object.fromEntries(Object.entries(o).filter(([, v]) => v !== undefined));
function spawn(id, o = {}, kind = "misc") {
  const fx = createFx(FX[id], clean(o));
  effects.push({ fx, kind, upd: o.update });
  return fx;
}
const countKind = (k) => effects.reduce((a, e) => a + (e.kind === k), 0);
function trimKind(k, max) {
  let n = countKind(k);
  for (let i = 0; n > max && i < effects.length; i++) if (effects[i].kind === k) { effects.splice(i--, 1); n--; }
}

// ---------- kahraman
const SLASHES = ["melee/sword-slash", "melee/double-slash", "melee/spin-slash"];
let heroAct = null, slashN = 0;
function heroIdle() {
  heroAct = createAct(FX["melee/sword-slash"], { x: HX, y: GY });
  heroAct.update(3);
}
heroIdle();
function heroSwing(crit) {
  const a = heroAct, firstHit = a?.act?.hits?.[0]?.t ?? 0;
  if (a && a.t < firstHit && a.t > -0.4) return; // vuruş zaten yolda
  const id = crit ? "melee/spin-slash" : SLASHES[slashN++ % 2];
  heroAct = createAct(FX[id], clean({ x: HX, y: GY, palette: crit ? PAL.gold : undefined, seed: slashN }));
  const skip = -heroAct.t - 0.04;
  if (skip > 0) heroAct.update(skip);
}
// gri manken -> gök şövalyesi renkleri
const KNIGHT = { A: "#e8f0ff", B: "#a8bce8", C: "#6f86c4", D: "#485a98", E: "#5868a8", F: "#3c4884", G: "#2a3264", J: "#1c2048", m: "#ffcc3a" };
const hx = (h) => { const v = parseInt(h.slice(1), 16); return ((255 << 24) | ((v & 255) << 16) | (((v >> 8) & 255) << 8) | ((v >> 16) & 255)) >>> 0; };
const RECOLOR = new Map(Object.entries(KNIGHT).map(([k, v]) => [hx(DUMMY_PAL[k]), hx(v)]));
function recolorHero() {
  const x0 = Math.max(0, HX - 40), x1 = Math.min(W, HX + 40), y0 = Math.max(0, GY - 64);
  for (let y = y0; y <= GY; y++)
    for (let x = x0; x < x1; x++) {
      const i = y * W + x, c = F.color[i] >>> 0, r = RECOLOR.get(c);
      if (r) F.color[i] = r;
    }
}

// ---------- yoldaşlar
const compState = COMPANIONS.map((_, i) => ({ t: Math.random() * 2, hop: 0, x: 14 + i * 11, y: GY - (i % 2) * 4 }));
function compFire(i) {
  const c = COMPANIONS[i], st = compState[i];
  if (!enemy || enemy.dying || countKind("shot") > 14) return;
  st.hop = 0.18;
  const x0 = st.x + 8, y0 = st.y - 12, [tx, ty] = enemyCenter();
  const ang = Math.atan2(ty - y0, tx - x0), dist = Math.hypot(tx - x0, ty - y0), speed = 280;
  let travelled = 0;
  const fx = spawn(c.shot, { ...c.opts, x: x0, y: y0, angle: ang, seed: (Math.random() * 999) | 0 }, "shot");
  const e = effects[effects.length - 1];
  e.upd = (dt) => {
    travelled += speed * dt;
    fx.options.x = x0 + Math.cos(ang) * travelled;
    fx.options.y = y0 + Math.sin(ang) * travelled;
    if (travelled >= dist) {
      e.dead = true;
      if (countKind("spark") < 6) spawn("impacts/hit-spark", { x: tx - 6, y: ty + 18, height: 18, palette: c.opts.palette ? fitSpark(c.opts.palette) : undefined, seed: (Math.random() * 99) | 0, light: 0.6 }, "spark");
      if (enemy && !enemy.dying) enemy.flash = Math.max(enemy.flash, 0.04);
    }
  };
}
const fitSpark = (p) => p.slice(1);

// ---------- düşman
let enemy = null, nextSpawn = 0, bossT = 0;
const E = { frame: null };
function pick(arr) { return arr[Math.floor(Math.random() * arr.length)]; }
function makeEnemy() {
  const boss = !S.farming && S.kill >= KILLS_PER_STAGE;
  const hp = enemyHp(S.stage) * (boss ? bossMul : 1);
  let e;
  if (boss) {
    const kind = pick(["golem", "demon", "golem", "demon", "eyeball"]);
    if (kind === "eyeball") e = critterEnemy("critters/eyeball", 3);
    else e = spriteEnemy(kind, 4);
    e.name = "👑 " + e.name;
  } else {
    const kind = pick(["slime", "shroom", "critters/flying-skull", "critters/ghost", "critters/eyeball", "critters/bat", "slime"]);
    e = kind.startsWith("critters/") ? critterEnemy(kind, 2) : spriteEnemy(kind, 3);
  }
  Object.assign(e, { hp, maxHp: hp, boss, flash: 0, knock: 0, born: 0, dying: false, t: Math.random() * 5 });
  enemy = e;
  if (boss) { bossT = bossTime(); SFX.boss(); }
  ui.enemyChanged();
}
function critterEnemy(id, scale) {
  const mod = FX[id], [w, h] = mod.meta.size, [ox, oy] = mod.meta.origin, info = CRITTERS[id];
  return { type: "critter", name: info.name, mod, fx: createFx(mod, { x: ox, y: oy, seed: (Math.random() * 99) | 0 }), w, h, ax: ox + info.pivot[0], ay: oy + info.pivot[1], scale, fly: true };
}
function spriteEnemy(kind, scale) {
  const m = MONSTERS[kind], pal = pick(m.pals), w = m.rows[0].length + 2, h = m.rows.length + 2;
  return { type: "sprite", name: m.name, rows: m.rows, pal, w, h, ax: w / 2, ay: h - 1, scale, fly: false };
}
function enemyCenter() {
  if (!enemy) return [EX, GY - 40];
  if (enemy.fly) return [EX, flyY()];
  return [EX, GY - (enemy.h * enemy.scale) / 2];
}
const flyY = () => (enemy.scale >= 3 ? 82 : 92);

const BAY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5].map((v) => (v + 0.5) / 16);
function drawEnemy(dt) {
  const e = enemy;
  if (!e) return;
  if (!E.frame || E.frame.w !== e.w || E.frame.h !== e.h) E.frame = createFrame(e.w, e.h);
  const ef = E.frame;
  clearFrame(ef);
  if (e.type === "critter") e.fx.draw(ef);
  else {
    const p = painterFor(ef);
    p.place(0, 0);
    p.sprite(e.rows, e.pal, 1, 1);
  }
  const s = e.scale;
  let dx, dy;
  const bob = Math.round(Math.sin(e.t * 3) * (e.fly ? 0 : 1)) * (e.boss ? 1 : 0);
  if (e.fly) { dx = EX; dy = flyY(); }
  else {
    dx = EX; dy = GY;
    // ezilme-esneme: zıplayan balçık
    const sq = Math.sin(e.t * 4);
    if (!e.boss) dy = GY;
    e.sq = sq;
  }
  dx += Math.round(e.knock);
  dy += bob;
  const appear = Math.min(1, e.born / 0.35), fade = e.dying ? Math.max(0, 1 - e.dieT / 0.25) : 1, alpha = appear * fade;
  const flash = e.flash > 0 ? 0.85 : 0, C = ef.color, L = ef.light, FW = F.w, FC = F.color, FL = F.light;
  const sy = !e.fly && !e.boss ? 1 + (e.sq ?? 0) * 0.06 : 1, sx = !e.fly && !e.boss ? 1 - (e.sq ?? 0) * 0.05 : 1;
  for (let y = 0; y < ef.h; y++)
    for (let x = 0; x < ef.w; x++) {
      const i = y * ef.w + x, c = C[i], l = L[i] & 0xffffff;
      if (!c && !l) continue;
      if (alpha < 1 && alpha <= BAY[((y & 3) << 2) | (x & 3)]) continue;
      let cc = c;
      if (c && flash) {
        const k = flash, ch = (n) => Math.round(((c >>> n) & 255) * (1 - k) + 255 * k);
        cc = (c & 0xff000000) | (ch(16) << 16) | (ch(8) << 8) | ch(0);
      }
      const X0 = Math.round(dx + (x - e.ax) * s * sx), Y0 = Math.round(dy + (y - e.ay) * s * sy);
      const X1 = Math.round(dx + (x + 1 - e.ax) * s * sx), Y1 = Math.round(dy + (y + 1 - e.ay) * s * sy);
      for (let Y = Y0; Y < Y1; Y++) {
        if (Y < 0 || Y >= H) continue;
        for (let X = X0; X < X1; X++) {
          if (X < 0 || X >= FW) continue;
          const j = Y * FW + X;
          if (c) {
            const a = cc >>> 24;
            if (a === 255 || !FC[j]) FC[j] = cc;
            else {
              const k = a / 255, d = FC[j], ch = (n) => Math.round(((cc >>> n) & 255) * k + ((d >>> n) & 255) * (1 - k));
              FC[j] = (Math.max(a, d >>> 24) << 24) | (ch(16) << 16) | (ch(8) << 8) | ch(0);
            }
          }
          if (l) {
            const d = FL[j];
            FL[j] = (255 << 24) | (Math.min(255, ((d >>> 16) & 255) + ((l >>> 16) & 255)) << 16) | (Math.min(255, ((d >>> 8) & 255) + ((l >>> 8) & 255)) << 8) | Math.min(255, (d & 255) + (l & 255));
          }
        }
      }
    }
  // zemin gölgesi
  if (!e.fly || true) {
    const hw = Math.round((e.w * s) / 3) * (e.fly ? 0.6 : 1);
    for (let x = -hw; x <= hw; x++)
      for (let y = 0; y < 2; y++) {
        const j = (GY + y) * W + EX + x;
        if ((x + y) & 1 && Math.abs(x) > hw - 3) continue;
        FC[j] = (FC[j] & 0xffffff) | (Math.max(FC[j] >>> 24, 90) << 24);
      }
  }
}
let bossAura = null;

// ============================================================ savaş
let combo = 0, comboT = 0, shakeT = 0, shakeAmp = 0, hitStop = 0;
function damage(amount, { crit = false, src = "tap" } = {}) {
  if (!enemy || enemy.dying || enemy.born < 0.2) return;
  enemy.hp -= amount;
  enemy.flash = Math.max(enemy.flash, src === "tap" ? 0.06 : 0.1);
  enemy.knock = Math.min(6, enemy.knock + (crit ? 5 : 2));
  const [cx, cy] = enemyCenter();
  if (src === "tap" || src === "bolt") {
    const rx = cx + (Math.random() * 30 - 15), ry = cy + (Math.random() * 24 - 12);
    if (crit) {
      trimKind("crit", 2);
      spawn("ui/crit-number", { x: rx, y: ry - 20, text: fmtPx(amount) + "!", label: "KRITIK", seed: (Math.random() * 99) | 0 }, "crit");
      spawn("impacts/crit-hit", { x: cx - 10, y: cy + 30, seed: (Math.random() * 99) | 0, light: 0.8 }, "fx");
      shake(0.18, 3);
      hitStop = 0.06;
      SFX.crit();
    } else {
      trimKind("num", 7);
      spawn("ui/damage-number", { x: rx, y: ry, text: fmtPx(amount), palette: PAL.white, seed: (Math.random() * 99) | 0 }, "num");
      trimKind("spark", 5);
      spawn("impacts/hit-spark", { x: rx - 14, y: ry + 20, height: 20, aim: Math.random() * 0.6 - 0.3, seed: (Math.random() * 99) | 0, light: 0.7 }, "spark");
      SFX.hit();
    }
  }
  if (enemy.hp <= 0) killEnemy();
  ui.hp();
}
function shake(t, amp) { shakeT = Math.max(shakeT, t); shakeAmp = Math.max(shakeAmp, amp); }

function tap() {
  audio();
  if (!enemy || enemy.dying) { heroSwing(false); return; }
  S.taps++;
  const crit = Math.random() < critChance();
  combo++; comboT = 0.6;
  if (combo > S.bestCombo) S.bestCombo = combo;
  if (combo % 25 === 0) {
    trimKind("combo", 1);
    spawn("ui/combo-counter", { x: 160, y: 40, count: combo, label: "KOMBO", palette: PAL.gold }, "combo");
  }
  const comboBonus = 1 + Math.min(1, Math.floor(combo / 10) * 0.05);
  heroSwing(crit);
  damage(tapDmg() * comboBonus * (crit ? critMul() : 1), { crit });
  ui.hideHint();
}

function killEnemy() {
  const e = enemy, [cx, cy] = enemyCenter();
  e.dying = true; e.dieT = 0;
  const g = goldFor(S.stage, e.boss);
  S.gold += g; S.kills++;
  ui.goldPop(g);
  if (e.boss) {
    S.bossKills++;
    spawn("shadow/dark-explosion", { x: cx, y: cy + 40, seed: (Math.random() * 99) | 0, light: 0.8 }, "fx");
    spawn("pickups/chest-open", { x: EX - 64, y: GY }, "fx");
    shake(0.5, 4);
    SFX.boss();
    setTimeout(() => SFX.coin(), 900);
    S.stage++;
    S.kill = 0;
    if (S.stage > S.maxStage) S.maxStage = S.stage;
    if (S.stage > S.runMax) S.runMax = S.stage;
    bossT = 0;
    const nb = biomeOf(S.stage);
    if (nb !== biomeIdx) transition(() => setBiome(nb));
    if (S.stage % 10 === 0) spawn("ui/confetti", { x: 160, y: 120 }, "fx");
  } else {
    trimKind("coins", 3);
    spawn("spawn/coin-drop", { x: EX, y: GY, seed: (Math.random() * 99) | 0 }, "coins");
    SFX.coin();
    if (!S.farming) S.kill = Math.min(KILLS_PER_STAGE, S.kill + 1);
  }
  nextSpawn = e.boss ? 1.1 : 0.45;
  checkAch();
  ui.stage();
  ui.refresh();
}
function bossFail() {
  if (!enemy?.boss) return;
  enemy.dying = true; enemy.dieT = 0;
  S.farming = true; S.kill = KILLS_PER_STAGE - 1;
  bossT = 0;
  SFX.fail();
  ui.toast("Boss kaçtı! Güçlen ve yeniden meydan oku.");
  nextSpawn = 0.6;
  ui.stage();
}
function challengeBoss() {
  if (!S.farming) return;
  S.farming = false; S.kill = KILLS_PER_STAGE;
  if (enemy && !enemy.dying) { enemy.dying = true; enemy.dieT = 0; }
  nextSpawn = 0.3;
  ui.stage();
}

// ---------- geçiş
let trans = null;
function transition(mid) {
  trans = { fx: createFx(FX["transitions/diamond-wipe"], { x: 0, y: 0, palette: PAL.arcane }), mid, done: false };
}

// ---------- yetenekler
const skillEnd = SKILLS.map(() => 0);
let clock = 0;
function active(key) { const i = SKILLS.findIndex((s) => s.key === key); return i >= 0 && skillEnd[i] > clock; }
let heroStatus = {}; // key -> fx
function useSkill(i) {
  const sk = SKILLS[i];
  if (S.maxStage < sk.unlock || S.cds[i] > 0) return;
  audio();
  S.cds[i] = skillCd(i);
  SFX.skill();
  if (sk.key === "bolt") {
    const [cx] = enemyCenter();
    spawn("lightning/lightning-strike", { x: cx, y: GY, seed: (Math.random() * 99) | 0, light: 0.9 }, "fx");
    setTimeout(() => { shake(0.4, 4); damage(tapDmg() * 40 + totalDps() * 2, { crit: true, src: "bolt" }); }, 950);
  } else {
    skillEnd[i] = clock + sk.dur;
    const fxId = { clone: "status/haste", rage: "status/rage", greed: "holy/blessing", fate: "holy/halo" }[sk.key];
    heroStatus[sk.key]?.stop();
    heroStatus[sk.key] = createFx(FX[fxId], { x: HX, y: GY, light: 0.8 });
    if (sk.key === "fate") spawn("arcane/magic-circle-cast", { x: HX, y: GY, palette: PAL.gold, light: 0.7 }, "fx");
  }
  ui.refresh();
}
let cloneAcc = 0;

// ============================================================ satın almalar
let buyN = 1;
function buySword() {
  const b = bulk(swordCost, S.sword, buyN, S.gold);
  if (!b.n || b.cost > S.gold) return;
  const before = milestone(S.sword);
  S.gold -= b.cost; S.sword += b.n;
  SFX.buy();
  if (milestone(S.sword) > before) levelFx(HX, "KILIC x2!");
  ui.refresh();
}
function buyComp(i) {
  const b = bulk((l) => compCost(i, l), S.comps[i], buyN, S.gold);
  if (!b.n || b.cost > S.gold) return;
  const was = S.comps[i], before = milestone(was);
  S.gold -= b.cost; S.comps[i] += b.n;
  SFX.buy();
  if (!was) { spawn("spawn/poof", { x: compState[i].x + 6, y: compState[i].y, light: 0.6 }, "fx"); ui.toast(`${COMPANIONS[i].name} ekibe katıldı!`); }
  else if (milestone(S.comps[i]) > before) levelFx(compState[i].x + 6, "GUC x2!");
  checkAch();
  ui.refresh();
}
function levelFx(x, text) {
  trimKind("lvl", 1);
  spawn("ui/level-up", { x: Math.max(70, x), y: GY, text, light: 0.8 }, "lvl");
  SFX.level();
}
function buyArt(i) {
  const a = ARTIFACTS[i];
  if (S.arts[i] >= a.max || S.stones < artCost(i)) return;
  S.stones -= artCost(i); S.arts[i]++;
  SFX.level();
  ui.refresh();
}
// sayfa içi onay penceresi (gömülü görünümde confirm() engelli)
function ask(title, msg, ok) {
  return new Promise((res) => {
    const m = document.getElementById("modal");
    m.querySelector("h3").textContent = title;
    m.querySelector("p").textContent = msg;
    m.querySelector(".ok").textContent = ok;
    m.hidden = false;
    const done = (v) => { m.hidden = true; m.onclick = null; res(v); };
    m.onclick = (ev) => { if (ev.target.closest(".ok")) done(true); else if (ev.target.closest(".no") || ev.target === m) done(false); };
  });
}
async function prestige() {
  const st = stonesForPrestige();
  if (!st) return;
  if (!(await ask("✨ Yükseliş", `Altın, kılıç ve yoldaşların sıfırlanacak; karşılığında ${st} kalıcı Ruh Taşı kazanacaksın.`, "Yüksel"))) return;
  spawn("arcane/magic-circle-cast", { x: HX, y: GY, palette: PAL.arcane, light: 1 }, "fx");
  SFX.level();
  setTimeout(() => transition(() => {
    const keep = { stones: S.stones + st, stonesTotal: S.stonesTotal + st, arts: S.arts, prestiges: S.prestiges + 1, taps: S.taps, bossKills: S.bossKills, kills: S.kills, bestCombo: S.bestCombo, ach: S.ach, maxStage: S.maxStage, muted: S.muted };
    S = { ...fresh(), ...keep };
    enemy = null; nextSpawn = 0.5;
    effects.length = 0;
    setBiome(biomeOf(1));
    checkAch();
    ui.stage(); ui.refresh(); ui.enemyChanged();
    save();
  }), 1200);
}

// ---------- başarımlar
function checkAch() {
  for (const a of ACHIEVEMENTS) {
    if (S.ach[a.id] || !a.test()) continue;
    S.ach[a.id] = true;
    S.gold += goldFor(S.stage, true) * a.reward;
    trimKind("ach", 0);
    spawn("ui/achievement", { x: 160, y: 64, title: a.title, text: a.text }, "ach");
    SFX.level();
    ui.toast(`🏆 Başarım: ${a.name} — ödül altın!`);
  }
}

// ============================================================ döngü
let lastT = performance.now(), saveAcc = 0;
function frame(now) {
  let dt = Math.min(0.05, (now - lastT) / 1000);
  lastT = now;
  clock += dt;
  step(dt);
  render();
  requestAnimationFrame(frame);
}
function step(dt) {
  // yetenek bekleme süreleri
  for (let i = 0; i < SKILLS.length; i++) if (S.cds[i] > 0) S.cds[i] = Math.max(0, S.cds[i] - dt);
  for (const [k, fx] of Object.entries(heroStatus)) {
    if (!active(k) && fx) { fx.stop(); }
    fx.update(dt);
    if (fx.done()) delete heroStatus[k];
  }
  if (comboT > 0 && (comboT -= dt) <= 0) combo = 0;
  if (shakeT > 0) shakeT -= dt; else shakeAmp = 0;
  weather?.update(dt);

  const frozen = hitStop > 0;
  if (frozen) hitStop -= dt;
  const wdt = frozen ? 0 : dt;

  heroAct.update(dt);
  // otomatik vuruş (Ruh Fırtınası)
  if (active("clone")) {
    cloneAcc += dt * 12;
    while (cloneAcc >= 1) { cloneAcc--; tap(); }
  }
  // yoldaşlar
  const dps = totalDps();
  if (enemy && !enemy.dying && enemy.born > 0.2 && dps > 0) {
    enemy.hp -= dps * wdt;
    if (enemy.hp <= 0) killEnemy();
  }
  const rate = active("rage") ? 0.5 : 1;
  for (let i = 0; i < COMPANIONS.length; i++) {
    const st = compState[i];
    if (st.hop > 0) st.hop -= dt;
    if (!S.comps[i]) continue;
    st.t -= dt;
    if (st.t <= 0) { st.t = (1.4 + i * 0.12 + Math.random() * 0.5) * rate; compFire(i); }
  }
  // düşman
  if (enemy) {
    enemy.t += wdt; enemy.born += wdt;
    if (enemy.type === "critter") enemy.fx.update(wdt);
    enemy.flash -= dt;
    enemy.knock *= Math.pow(0.0005, dt);
    if (enemy.dying) { enemy.dieT += dt; if (enemy.dieT > 0.25) enemy = null; }
    else if (enemy.boss) {
      bossT -= dt;
      if (bossT <= 0) bossFail();
    }
  } else if ((nextSpawn -= dt) <= 0) makeEnemy();
  if (enemy?.boss && !enemy.dying) {
    if (!bossAura) bossAura = createFx(FX["shadow/shadow-flames"], { x: EX, y: GY + 2, light: 0.7 });
  } else if (bossAura) { bossAura.stop(); }
  if (bossAura) { bossAura.update(dt); if (bossAura.done()) bossAura = null; }
  // efektler
  for (const e of effects) {
    if (e.dead) continue;
    e.fx.update(e.kind === "num" || e.kind === "crit" ? dt : wdt);
    e.upd?.(wdt);
    if (e.fx.done()) e.dead = true;
  }
  for (let i = effects.length - 1; i >= 0; i--) if (effects[i].dead) effects.splice(i, 1);
  if (trans) {
    trans.fx.update(dt);
    if (!trans.done && trans.fx.t >= 0.95) { trans.done = true; trans.mid?.(); }
    if (trans.fx.done()) trans = null;
  }
  saveAcc += dt;
  if (saveAcc > 8) { saveAcc = 0; save(); }
  ui.tick(dt);
}

function render() {
  clearFrame(F);
  weather?.draw(F);
  bossAura?.draw(F);
  // yoldaşlar
  const p = painterFor(F);
  p.place(0, 0);
  for (let i = 0; i < COMPANIONS.length; i++) {
    if (!S.comps[i]) continue;
    const st = compState[i], hop = st.hop > 0 ? -2 : Math.round(Math.sin(clock * 2 + i) * 0.5 - 0.5) ;
    for (let x = 1; x < 11; x++) { const j = (st.y) * W + st.x + x; F.color[j] = (F.color[j] & 0xffffff) | (Math.max(F.color[j] >>> 24, 100) << 24); }
    p.sprite(HERO, COMPANION_PALS[i], st.x, st.y - 19 + hop);
  }
  for (const fx of Object.values(heroStatus)) fx.draw(F, "back");
  heroAct.draw(F, { target: false });
  recolorHero();
  for (const fx of Object.values(heroStatus)) fx.draw(F, "front");
  drawEnemy();
  for (const e of effects) e.fx.draw(F);
  trans?.fx.draw(F);
  composite(F, img.data, backdrop);
  let sx = 0, sy = 0;
  const hs = heroAct.shake;
  if (shakeT > 0) { sx = Math.round((Math.random() * 2 - 1) * shakeAmp); sy = Math.round((Math.random() * 2 - 1) * shakeAmp * 0.6); }
  sx += hs[0]; sy += hs[1];
  if (sx || sy) { ctx.fillStyle = "#05060a"; ctx.fillRect(0, 0, W, H); }
  ctx.putImageData(img, sx, sy);
}

// ============================================================ arayüz
const $ = (s) => document.querySelector(s);
const ui = (() => {
  const el = {
    gold: $("#gold"), stones: $("#stones"), dps: $("#dps"), tap: $("#tapdmg"), stage: $("#stage"), biome: $("#biome"),
    ename: $("#ename"), hpfill: $("#hpfill"), hptext: $("#hptext"), bossbar: $("#bossbar"), bossfill: $("#bossfill"),
    challenge: $("#challenge"), skills: $("#skills"), list: $("#list"), toast: $("#toast"), hint: $("#hint"), pops: $("#pops"),
    progress: $("#progress"),
  };
  let tab = "hero", refreshAcc = 0;
  // yetenek butonları
  el.skills.innerHTML = SKILLS.map((s, i) => `<button class="skill" data-i="${i}" title="${s.desc}"><span class="ic">${s.icon}</span><span class="nm">${s.name}</span><span class="cd"></span><span class="lock">🔒 ${s.unlock}</span></button>`).join("");
  el.skills.addEventListener("click", (ev) => { const b = ev.target.closest(".skill"); if (b) useSkill(+b.dataset.i); });
  document.querySelectorAll(".tab").forEach((b) => b.addEventListener("click", () => {
    tab = b.dataset.tab;
    document.querySelectorAll(".tab").forEach((x) => x.classList.toggle("on", x === b));
    build();
  }));
  document.querySelectorAll(".mult").forEach((b) => b.addEventListener("click", () => {
    buyN = b.dataset.n === "max" ? "max" : +b.dataset.n;
    document.querySelectorAll(".mult").forEach((x) => x.classList.toggle("on", x === b));
    build();
  }));
  el.challenge.addEventListener("click", challengeBoss);
  $("#mute").addEventListener("click", () => { S.muted = !S.muted; $("#mute").textContent = S.muted ? "🔇" : "🔊"; });
  $("#mute").textContent = S.muted ? "🔇" : "🔊";
  $("#reset").addEventListener("click", async () => {
    if (!(await ask("Sıfırla", "Tüm ilerleme kalıcı olarak silinsin mi?", "Sil"))) return;
    resetting = true;
    try { localStorage.removeItem(SAVE_KEY); } catch {}
    location.reload();
  });

  el.list.addEventListener("click", (ev) => {
    const b = ev.target.closest("button[data-act]");
    if (!b || b.disabled) return;
    const [act, i] = b.dataset.act.split(":");
    if (act === "sword") buySword();
    if (act === "comp") buyComp(+i);
    if (act === "art") buyArt(+i);
    if (act === "prestige") prestige();
  });

  function row({ icon, title, lvl, desc, btn, cost, can, act, extra = "" }) {
    return `<div class="row ${extra}"><div class="ico">${icon}</div><div class="info"><div class="t">${title}${lvl !== undefined ? ` <span class="lv">Sv ${lvl}</span>` : ""}</div><div class="d">${desc}</div></div><button data-act="${act}" ${can ? "" : "disabled"}><span>${btn}</span><b>${cost}</b></button></div>`;
  }
  function build() {
    let h = "";
    const nTxt = buyN === "max" ? "MAX" : "×" + buyN;
    if (tab === "hero") {
      const b = bulk(swordCost, S.sword, buyN, S.gold), nextBase = swordBase(S.sword + Math.max(1, b.n)) - swordBase();
      h += row({ icon: "⚔️", title: "Gök Kılıcı", lvl: S.sword, desc: `Vuruş: <b>${fmt(tapDmg())}</b> · +${fmt(nextBase * (1 + S.arts[0] * 0.25) * allMul())} · Kritik %${Math.round(critChance() * 100)} (${critMul().toFixed(1)}×)`, btn: `Geliştir ${buyN === "max" ? "+" + b.n : nTxt}`, cost: "🪙 " + fmt(b.cost || swordCost()), can: b.n > 0 && b.cost <= S.gold, act: "sword" });
      h += `<div class="sub">Yetenekler</div>`;
      SKILLS.forEach((s) => { h += `<div class="row mini ${S.maxStage >= s.unlock ? "" : "locked"}"><div class="ico">${s.icon}</div><div class="info"><div class="t">${s.name}</div><div class="d">${s.desc} · Bekleme ${Math.round(skillCdOf(s))} sn${S.maxStage >= s.unlock ? "" : ` · <b>Aşama ${s.unlock}'te açılır</b>`}</div></div></div>`; });
    } else if (tab === "comp") {
      COMPANIONS.forEach((c, i) => {
        const b = bulk((l) => compCost(i, l), S.comps[i], buyN, S.gold), lvl = S.comps[i];
        const prevLocked = i > 0 && S.comps[i - 1] === 0 && lvl === 0;
        const next = compDps(i, lvl + Math.max(1, b.n)) - compDps(i);
        h += row({ icon: `<canvas class="cpic" data-c="${i}" width="12" height="19"></canvas>`, title: c.name, lvl: lvl || undefined, desc: prevLocked ? "Önceki yoldaşı işe al" : `${c.role} · DPS <b>${fmt(compDps(i) * (1 + S.arts[1] * 0.25) * allMul())}</b> · +${fmt(next * (1 + S.arts[1] * 0.25) * allMul())}${nextMilestone(lvl)}`, btn: lvl ? `Geliştir ${buyN === "max" ? "+" + b.n : nTxt}` : "İşe Al", cost: "🪙 " + fmt(b.cost || compCost(i)), can: !prevLocked && b.n > 0 && b.cost <= S.gold, act: `comp:${i}`, extra: prevLocked ? "locked" : "" });
      });
    } else if (tab === "art") {
      h += `<div class="note">💎 Ruh Taşı: <b>${S.stones}</b> · Toplam kazanılan her taş tüm hasara <b>+%10</b> ekler (şu an +%${S.stonesTotal * 10}).</div>`;
      ARTIFACTS.forEach((a, i) => {
        const maxed = S.arts[i] >= a.max;
        h += row({ icon: a.icon, title: a.name, lvl: S.arts[i], desc: a.desc(S.arts[i]) + (maxed ? " · <b>MAKS</b>" : ` → ${a.desc(S.arts[i] + 1)}`), btn: maxed ? "Maks" : S.arts[i] ? "Güçlendir" : "Uyandır", cost: "💎 " + artCost(i), can: !maxed && S.stones >= artCost(i), act: `art:${i}` });
      });
    } else if (tab === "pres") {
      const st = stonesForPrestige();
      h += `<div class="note big">✨ <b>Yükseliş</b><br>Aşama ${PRESTIGE_AT}'e ulaştıktan sonra yükselerek baştan başla; altın, kılıç ve yoldaşlar sıfırlanır, karşılığında kalıcı <b>Ruh Taşları</b> kazanırsın. Ruh Taşlarıyla <b>Eserler</b> uyandır.</div>`;
      h += row({ icon: "🌟", title: "Yüksel", desc: S.runMax < PRESTIGE_AT ? `Bu koşudaki en yüksek aşama: ${S.runMax} / ${PRESTIGE_AT}` : `Bu koşuda aşama ${S.runMax} → <b>${st}</b> Ruh Taşı`, btn: "Yüksel", cost: "💎 +" + st, can: st > 0, act: "prestige" });
      h += `<div class="sub">Başarımlar</div>`;
      ACHIEVEMENTS.forEach((a) => { h += `<div class="row mini ${S.ach[a.id] ? "done" : "locked"}"><div class="ico">${S.ach[a.id] ? "🏆" : "▫️"}</div><div class="info"><div class="t">${a.name}</div></div></div>`; });
      h += `<div class="stats">Toplam vuruş ${fmt(S.taps)} · Öldürülen ${fmt(S.kills)} · Boss ${fmt(S.bossKills)} · En iyi kombo ${S.bestCombo} · Yükseliş ${S.prestiges}</div>`;
    }
    el.list.innerHTML = h;
    el.list.querySelectorAll("canvas.cpic").forEach((cv) => drawCompIcon(cv, +cv.dataset.c));
  }
  const skillCdOf = (s) => skillCd(SKILLS.indexOf(s));
  const nextMilestone = (l) => { const m = [10, 25, 50, 100].find((x) => x > l) ?? (Math.floor(l / 50) + 1) * 50; return ` · Sv ${m}'de güç ×${m <= 100 && m % 100 ? 2 : m === 100 ? 2 : 1.5}`; };
  function drawCompIcon(cv, i) {
    const c = cv.getContext("2d"), pal = COMPANION_PALS[i];
    HERO.forEach((r, y) => [...r].forEach((ch, x) => { if (ch !== ".") { c.fillStyle = pal[ch] ?? "#000"; c.fillRect(x, y, 1, 1); } }));
  }
  function updateButtons() {
    // satın alınabilirlik
    el.list.querySelectorAll("button[data-act]").forEach((b) => {
      const [act, i] = b.dataset.act.split(":");
      let can = false;
      if (act === "sword") { const x = bulk(swordCost, S.sword, buyN, S.gold); can = x.n > 0 && x.cost <= S.gold; }
      if (act === "comp") { const x = bulk((l) => compCost(+i, l), S.comps[+i], buyN, S.gold); can = x.n > 0 && x.cost <= S.gold && !(+i > 0 && S.comps[+i - 1] === 0 && S.comps[+i] === 0); }
      if (act === "art") can = S.arts[+i] < ARTIFACTS[+i].max && S.stones >= artCost(+i);
      if (act === "prestige") can = stonesForPrestige() > 0;
      b.disabled = !can;
    });
  }
  const api = {
    refresh() { build(); api.header(); },
    header() {
      el.gold.textContent = fmt(S.gold);
      el.stones.textContent = fmt(S.stones);
      el.dps.textContent = fmt(totalDps());
      el.tap.textContent = fmt(tapDmg());
    },
    stage() {
      el.stage.textContent = `Aşama ${S.stage}`;
      el.biome.textContent = BIOMES[biomeOf(S.stage)].name;
      el.progress.innerHTML = Array.from({ length: KILLS_PER_STAGE }, (_, i) => `<i class="${i < S.kill ? "on" : ""}"></i>`).join("") + `<i class="boss ${!S.farming && S.kill >= KILLS_PER_STAGE ? "on" : ""}">👑</i>`;
      el.challenge.hidden = !S.farming;
    },
    enemyChanged() {
      if (!enemy) return;
      el.ename.textContent = enemy.name;
      el.bossbar.hidden = !enemy.boss;
      api.hp();
    },
    hp() {
      if (!enemy) return;
      const f = Math.max(0, enemy.hp / enemy.maxHp);
      el.hpfill.style.width = f * 100 + "%";
      el.hptext.textContent = `${fmt(Math.max(0, enemy.hp))} / ${fmt(enemy.maxHp)}`;
    },
    goldPop(g) {
      const d = document.createElement("div");
      d.className = "pop"; d.textContent = "+" + fmt(g);
      d.style.left = 62 + Math.random() * 16 + "%";
      el.pops.appendChild(d);
      setTimeout(() => d.remove(), 1100);
      el.gold.parentElement.classList.remove("bump"); void el.gold.offsetWidth; el.gold.parentElement.classList.add("bump");
    },
    toast(msg) {
      el.toast.textContent = msg;
      el.toast.classList.remove("show"); void el.toast.offsetWidth; el.toast.classList.add("show");
    },
    hideHint() { if (S.taps > 6) el.hint.hidden = true; },
    tick(dt) {
      refreshAcc += dt;
      if (enemy) api.hp();
      if (enemy?.boss && !enemy.dying) el.bossfill.style.width = Math.max(0, bossT / bossTime()) * 100 + "%";
      // yetenekler
      el.skills.querySelectorAll(".skill").forEach((b, i) => {
        const locked = S.maxStage < SKILLS[i].unlock, cd = S.cds[i], on = skillEnd[i] > clock;
        b.classList.toggle("locked", locked);
        b.classList.toggle("active", on);
        b.classList.toggle("ready", !locked && cd <= 0);
        b.style.setProperty("--p", cd > 0 ? cd / skillCd(i) : 0);
        b.querySelector(".cd").textContent = on ? Math.ceil(skillEnd[i] - clock) + "s" : cd > 0 ? Math.ceil(cd) + "s" : "";
      });
      if (refreshAcc > 0.2) { refreshAcc = 0; api.header(); updateButtons(); }
    },
  };
  el.hint.hidden = S.taps > 6;
  return api;
})();

// ============================================================ giriş
canvas.addEventListener("pointerdown", (ev) => { ev.preventDefault(); tap(); });
$("#stagewrap").addEventListener("pointerdown", (ev) => { if (ev.target.closest("button")) return; if (ev.target !== canvas) { ev.preventDefault(); tap(); } });
window.addEventListener("keydown", (ev) => {
  if (ev.code === "Space" || ev.code === "Enter") { ev.preventDefault(); tap(); }
  const n = parseInt(ev.key, 10);
  if (n >= 1 && n <= SKILLS.length) useSkill(n - 1);
});
document.addEventListener("visibilitychange", () => { if (document.hidden) save(); });
window.addEventListener("beforeunload", save);

// çevrimdışı kazanç
(() => {
  const away = Math.min(8 * 3600, (Date.now() - (S.last || Date.now())) / 1000);
  const dps = totalDps();
  if (away > 60 && dps > 0) {
    const kills = (dps * away) / enemyHp(S.stage), g = Math.floor(kills * goldFor(S.stage, false) * 0.5);
    if (g > 0) {
      S.gold += g;
      setTimeout(() => ui.toast(`💤 Sen yokken yoldaşların ${fmt(g)} altın topladı!`), 600);
    }
  }
})();

ui.stage();
ui.refresh();
nextSpawn = 0.4;
window.__game = { S: () => S, tap, useSkill, buySword, buyComp, FX }; // hata ayıklama
requestAnimationFrame(frame);
