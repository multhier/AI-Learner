// Prompt kutusundaki serbest metni sprite ayarlarına çevirir.
// Türkçe ve İngilizce anahtar kelimeleri destekler:
//   "run 8 frames 64x64 quality 90 fps 12 pixel"
//   "koş 6 kare 128x128 kalite yüksek gölge sola"

export const ANIMATIONS = {
  idle:   { label: 'Idle',   tr: 'Bekle',  aliases: ['idle', 'bekle', 'bekleme', 'nefes', 'breathe', 'stand'], frames: 6,  fps: 8,  loop: true },
  walk:   { label: 'Walk',   tr: 'Yürü',   aliases: ['walk', 'yürü', 'yuru', 'yürüme', 'yürüyüş'], frames: 8,  fps: 10, loop: true },
  run:    { label: 'Run',    tr: 'Koş',    aliases: ['run', 'koş', 'koşu', 'kos', 'sprint', 'running'], frames: 8,  fps: 14, loop: true },
  jump:   { label: 'Jump',   tr: 'Zıpla',  aliases: ['jump', 'zıpla', 'zipla', 'atla', 'zıplama'], frames: 10, fps: 14, loop: false },
  attack: { label: 'Attack', tr: 'Saldır', aliases: ['attack', 'saldır', 'saldir', 'saldırı', 'slash', 'vur'], frames: 8, fps: 16, loop: false },
  hurt:   { label: 'Hurt',   tr: 'Hasar',  aliases: ['hurt', 'hasar', 'damage', 'yaralan'], frames: 6,  fps: 12, loop: false },
  death:  { label: 'Death',  tr: 'Ölüm',   aliases: ['death', 'die', 'ölüm', 'öl', 'olum'], frames: 10, fps: 12, loop: false },
  spin:   { label: 'Spin',   tr: 'Dön',    aliases: ['spin', 'dön', 'döndür', 'rotate', 'turntable'], frames: 12, fps: 12, loop: true },
  float:  { label: 'Float',  tr: 'Süzül',  aliases: ['float', 'hover', 'süzül', 'suzul', 'bob', 'uç'], frames: 8,  fps: 8,  loop: true },
  pulse:  { label: 'Pulse',  tr: 'Parla',  aliases: ['pulse', 'glow', 'parla', 'parlama', 'nabız'], frames: 8,  fps: 10, loop: true },
};

export const QUALITY_WORDS = {
  low: 40, düşük: 40, dusuk: 40,
  medium: 70, orta: 70, normal: 70,
  high: 90, yüksek: 90, yuksek: 90,
  ultra: 100, max: 100, maksimum: 100,
};

export const DEFAULTS = {
  animations: ['run'],
  frames: null,          // null => animasyonun varsayılanı
  frameWidth: 128,
  frameHeight: 128,
  scale: 1,
  quality: 90,           // 1-100
  fps: null,             // null => animasyonun varsayılanı
  columns: null,         // null => kare sayısı (her animasyon bir satır)
  padding: 0,
  pixelArt: false,
  pixelSize: 2,
  shadow: true,
  direction: null,       // null => belirtilmedi (koş/yürü için yön sorulur)
  intensity: 100,        // %
  removeBg: true,
  format: 'png',
};

const lower = (s) => s.toLocaleLowerCase('tr');
const clamp = (v, a, b) => Math.min(b, Math.max(a, v));

function tokenize(text) {
  return lower(text).split(/[^\p{L}\p{N}]+/u).filter(Boolean);
}

export function findAnimations(text) {
  const tokens = tokenize(text);
  const found = [];
  for (const tok of tokens) {
    for (const [key, a] of Object.entries(ANIMATIONS)) {
      // Kısa kelimelerde tam eşleşme, uzunlarda Türkçe ekleri için ön ek eşleşmesi.
      const hit = a.aliases.some((al) => tok === al || (al.length >= 4 && tok.startsWith(al)));
      if (hit && !found.includes(key)) found.push(key);
    }
  }
  return found;
}

/**
 * @returns {{ settings: object, tags: Array<{key:string,label:string}> }}
 */
export function parsePrompt(text, base = DEFAULTS) {
  const s = { ...base };
  const tags = [];
  const t = lower(text || '');
  let m;

  const anims = findAnimations(t);
  if (anims.length) {
    s.animations = anims;
    tags.push({ key: 'anim', label: anims.map((a) => ANIMATIONS[a].label).join(' + ') });
  }

  // Boyut: 64x64, 128×96
  let rest = t;
  if ((m = t.match(/(\d{1,4})\s*[x×*]\s*(\d{1,4})/))) {
    s.frameWidth = clamp(+m[1], 8, 1024);
    s.frameHeight = clamp(+m[2], 8, 1024);
    tags.push({ key: 'size', label: `${s.frameWidth}×${s.frameHeight}px` });
    rest = t.replace(m[0], ' ');
  } else if ((m = t.match(/(?:size|boyut|büyüklük|buyukluk)\s*[:=]?\s*(\d{1,4})/))) {
    s.frameWidth = s.frameHeight = clamp(+m[1], 8, 1024);
    tags.push({ key: 'size', label: `${s.frameWidth}×${s.frameHeight}px` });
  }
  if ((m = t.match(/(?:width|genişlik|genislik)\s*[:=]?\s*(\d{1,4})/))) {
    s.frameWidth = clamp(+m[1], 8, 1024);
    tags.push({ key: 'width', label: `W ${s.frameWidth}px` });
  }
  if ((m = t.match(/(?:height|yükseklik|yukseklik|boy)\s*[:=]?\s*(\d{1,4})/))) {
    s.frameHeight = clamp(+m[1], 8, 1024);
    tags.push({ key: 'height', label: `H ${s.frameHeight}px` });
  }

  // Kare sayısı: "8 frames", "8 kare", "frames: 8", "kare 8"
  if ((m = t.match(/(\d{1,3})\s*(?:frames?|kare|karelik|fr)\b/u)) ||
      (m = t.match(/(?:frames?|kare)\s*[:=]?\s*(\d{1,3})/u))) {
    s.frames = clamp(+m[1], 1, 64);
    tags.push({ key: 'frames', label: `${s.frames} kare` });
  }

  if ((m = t.match(/(\d{1,3})\s*fps/)) || (m = t.match(/fps\s*[:=]?\s*(\d{1,3})/)) ||
      (m = t.match(/(?:hız|hiz|speed)\s*[:=]?\s*(\d{1,3})/u))) {
    s.fps = clamp(+m[1], 1, 60);
    tags.push({ key: 'fps', label: `${s.fps} fps` });
  }

  // Kalite: "quality 85", "kalite %90", "%80", "kalite yüksek", "high quality"
  if ((m = t.match(/(?:quality|kalite|q)\s*[:=]?\s*%?\s*(\d{1,3})\s*%?/u)) || (m = t.match(/%\s*(\d{1,3})/))) {
    s.quality = clamp(+m[1], 1, 100);
    tags.push({ key: 'quality', label: `Kalite %${s.quality}` });
  } else {
    for (const [w, q] of Object.entries(QUALITY_WORDS)) {
      if (new RegExp(`(^|[^\\p{L}])${w}([^\\p{L}]|$)`, 'u').test(t)) {
        s.quality = q;
        tags.push({ key: 'quality', label: `Kalite %${q}` });
        break;
      }
    }
  }

  // Ölçek: "2x", "scale 3", "ölçek 2" (boyut ifadesi çıkarıldıktan sonra)
  if ((m = rest.match(/(?:^|\s)(\d(?:\.\d)?)\s*x(?:\s|$)/)) || (m = t.match(/(?:scale|ölçek|olcek)\s*[:=]?\s*(\d(?:\.\d)?)/u))) {
    s.scale = clamp(+m[1], 0.25, 8);
    tags.push({ key: 'scale', label: `${s.scale}× ölçek` });
  }

  if ((m = t.match(/(?:cols?|columns?|sütun|sutun)\s*[:=]?\s*(\d{1,3})/u))) {
    s.columns = clamp(+m[1], 1, 64);
    tags.push({ key: 'columns', label: `${s.columns} sütun` });
  } else if (/\b(strip|şerit|serit|tek satır|single row)\b/u.test(t)) {
    s.columns = 999;
    tags.push({ key: 'columns', label: 'Tek şerit' });
  }

  if ((m = t.match(/(?:padding|pad|boşluk|bosluk)\s*[:=]?\s*(\d{1,3})/u))) {
    s.padding = clamp(+m[1], 0, 64);
    tags.push({ key: 'padding', label: `Boşluk ${s.padding}px` });
  }

  if (/(pixel|piksel|8-?bit|16-?bit|retro)/u.test(t)) {
    s.pixelArt = true;
    if ((m = t.match(/(?:pixel|piksel)\s*[:=]?\s*(\d{1,2})/u))) s.pixelSize = clamp(+m[1], 1, 16);
    tags.push({ key: 'pixel', label: `Pixel art ${s.pixelSize}px` });
  }

  if (/(no shadow|gölgesiz|golgesiz|shadow off|gölge yok)/u.test(t)) {
    s.shadow = false;
    tags.push({ key: 'shadow', label: 'Gölge yok' });
  } else if (/(shadow|gölge|golge)/u.test(t)) {
    s.shadow = true;
    tags.push({ key: 'shadow', label: 'Gölge' });
  }

  const dir = findDirection(t);
  if (dir) {
    s.direction = dir;
    tags.push({ key: 'direction', label: `${DIRECTIONS[dir].arrow} ${DIRECTIONS[dir].tr}` });
  }

  if ((m = t.match(/(?:intensity|şiddet|siddet|güç|guc|amplitude)\s*[:=]?\s*(\d{1,3})/u))) {
    s.intensity = clamp(+m[1], 10, 200);
    tags.push({ key: 'intensity', label: `Şiddet %${s.intensity}` });
  } else if (/(subtle|hafif|yumuşak|yumusak)/u.test(t)) {
    s.intensity = 60;
    tags.push({ key: 'intensity', label: 'Hafif' });
  } else if (/(strong|güçlü|guclu|sert|abartılı|abartili|exaggerated)/u.test(t)) {
    s.intensity = 150;
    tags.push({ key: 'intensity', label: 'Güçlü' });
  }

  if (/(keep bg|keep background|arka planı koru|arkaplanı koru|bg koru)/u.test(t)) {
    s.removeBg = false;
    tags.push({ key: 'bg', label: 'Arka plan korunur' });
  }

  if ((m = t.match(/\b(png|webp|gif)\b/))) {
    s.format = m[1];
    tags.push({ key: 'format', label: m[1].toUpperCase() });
  }

  return { settings: s, tags };
}

// 8 yön. view: hangi karakter görünümü kullanılır, mirror: sağdaki görünüm aynalanır.
const W = (re) => new RegExp(`(?:^|[^\\p{L}])(?:${re})(?=$|[^\\p{L}])`, 'u');
const UP = 'up|yukarı|yukari|yukarıya|yukariya|üst|ust|kuzey';
const DOWN = 'down|aşağı|asagi|aşağıya|asagiya|alt|güney|guney';
const RIGHT = 'right|sağa|saga|sağ|sag|doğu|dogu';
const LEFT = 'left|sola|sol|batı|bati';
export const DIRECTIONS = {
  'up-left':    { arrow: '↖', tr: 'Sol yukarı', en: 'up-left',    view: 'back34',  mirror: true,  kind: 'diag',  re: W(`(?:${UP})[\\s-]*(?:${LEFT})|(?:${LEFT})[\\s-]*(?:${UP})`) },
  'up':         { arrow: '↑', tr: 'Yukarı',     en: 'up',         view: 'back',    mirror: false, kind: 'front', re: W(`${UP}|arkadan|uzağa|uzaga`) },
  'up-right':   { arrow: '↗', tr: 'Sağ yukarı', en: 'up-right',   view: 'back34',  mirror: false, kind: 'diag',  re: W(`(?:${UP})[\\s-]*(?:${RIGHT})|(?:${RIGHT})[\\s-]*(?:${UP})`) },
  'left':       { arrow: '←', tr: 'Sola',       en: 'left',       view: 'side',    mirror: true,  kind: 'side',  re: W(`${LEFT}|flip|ters`) },
  'right':      { arrow: '→', tr: 'Sağa',       en: 'right',      view: 'side',    mirror: false, kind: 'side',  re: W(RIGHT) },
  'down-left':  { arrow: '↙', tr: 'Sol aşağı',  en: 'down-left',  view: 'front34', mirror: true,  kind: 'diag',  re: W(`(?:${DOWN})[\\s-]*(?:${LEFT})|(?:${LEFT})[\\s-]*(?:${DOWN})`) },
  'down':       { arrow: '↓', tr: 'Aşağı',      en: 'down',       view: 'front',   mirror: false, kind: 'front', re: W(`${DOWN}|önden|onden|kameraya|front`) },
  'down-right': { arrow: '↘', tr: 'Sağ aşağı',  en: 'down-right', view: 'front34', mirror: false, kind: 'diag',  re: W(`(?:${DOWN})[\\s-]*(?:${RIGHT})|(?:${RIGHT})[\\s-]*(?:${DOWN})`) },
};
// Çaprazlar önce denenir ki "sağ yukarı" tek başına "sağ" sayılmasın.
const DIR_ORDER = ['up-left', 'up-right', 'down-left', 'down-right', 'up', 'down', 'left', 'right'];
export const LOCOMOTION = ['run', 'walk'];

export function findDirection(text) {
  const t = lower(text || '');
  for (const d of DIR_ORDER) if (DIRECTIONS[d].re.test(t)) return d;
  return null;
}

/** Prompttaki yön kelimelerini silip yenisini ekler (null => yön kaldırılır). */
export function setPromptDirection(text, dir) {
  let out = text;
  for (const d of DIR_ORDER) {
    const g = new RegExp(DIRECTIONS[d].re.source, 'giu');
    out = out.replace(g, ' ');
  }
  out = out.replace(/\s{2,}/g, ' ').trim();
  return dir ? `${out} ${DIRECTIONS[dir].en}`.trim() : out;
}

/** Prompt içinde bir parametreyi değiştirir ya da ekler (ayar paneli <-> prompt senkronu). */
export function setPromptParam(text, key, value) {
  const patterns = {
    frames: [/(\d{1,3})\s*(frames?|kare|karelik)\b/u, /(frames?|kare)\s*[:=]?\s*\d{1,3}/u],
    size: [/\d{1,4}\s*[x×*]\s*\d{1,4}/],
    quality: [/(quality|kalite|q)\s*[:=]?\s*%?\s*\d{1,3}\s*%?/u, /%\s*\d{1,3}/],
    fps: [/\d{1,3}\s*fps/, /fps\s*[:=]?\s*\d{1,3}/],
    scale: [/(scale|ölçek|olcek)\s*[:=]?\s*\d(\.\d)?/u],
  };
  const render = {
    frames: (v) => `${v} frames`,
    size: (v) => `${v.w}x${v.h}`,
    quality: (v) => `quality ${v}`,
    fps: (v) => `${v} fps`,
    scale: (v) => `scale ${v}`,
  };
  const tok = render[key](value);
  for (const re of patterns[key] || []) {
    if (re.test(text)) return text.replace(re, tok);
  }
  return (text.trim() ? text.trim() + ' ' : '') + tok;
}

/** Animasyon kelimelerini prompttan çıkarıp verilen animasyonu başa koyar. */
export function setPromptAnimation(text, animKey) {
  let out = text;
  for (const a of Object.values(ANIMATIONS)) {
    for (const al of a.aliases) {
      out = out.replace(new RegExp(`(^|[^\\p{L}])${al}\\p{L}*`, 'giu'), '$1');
    }
  }
  out = out.replace(/\s{2,}/g, ' ').trim();
  return `${animKey}${out ? ' ' + out : ''}`;
}
