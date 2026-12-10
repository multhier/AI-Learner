// Gök Kılıcı — özgün piksel canavarlar ve biyom arka planları.
// Her canavar ASCII satırları + palet olarak tanımlı; pixelfx Painter.sprite ile çizilir.

const pad = (rows) => {
  const w = Math.max(...rows.map((r) => r.length));
  return rows.map((r) => r.padEnd(w, "."));
};

// ---------- canavarlar (yerel uzayda: ayaklar 0, gövde merkezi pivot) ----------
export const MONSTERS = {
  slime: {
    name: "Balçık",
    rows: pad([
      "......kkkkkk......",
      "....kkhhhhhhkk....",
      "...khhwwhhhhhhk...",
      "..khhwwhhhhhhhhk..",
      "..khhhhhhhhhhhhk..",
      ".khhhhkhhhhkhhhhk.",
      ".khhhheyhhheyhhhk.",
      ".khhhhhhhhhhhhhhk.",
      "khhhhhhkkkkhhhhhhk",
      "khmhhhhhhhhhhhhmhk",
      "kmmhhhhhhhhhhhhmmk",
      "kmmmmhhhhhhhhmmmmk",
      ".kmmmmmmmmmmmmmmk.",
      "..kkkkkkkkkkkkkk..",
    ]),
    pals: [
      { k: "#0d1a12", h: "#5fd16b", w: "#d8ffd0", m: "#2f8a4a", e: "#0d1a12", y: "#ffffff" },
      { k: "#160d22", h: "#b06be0", w: "#f2d8ff", m: "#6a3598", e: "#160d22", y: "#ffffff" },
      { k: "#1f0d0d", h: "#ff7a4a", w: "#ffe0c8", m: "#b8402a", e: "#1f0d0d", y: "#ffffff" },
      { k: "#0b1424", h: "#5aaaf0", w: "#dff2ff", m: "#2c5fa8", e: "#0b1424", y: "#ffffff" },
    ],
  },
  shroom: {
    name: "Mantar Cini",
    rows: pad([
      ".....kkkkkkkk.....",
      "...kkrrrrrrrrkk...",
      "..krrwwrrrrrrrrk..",
      ".krrwwwrrrrwwrrrk.",
      ".krrrwrrrrrwwwrrk.",
      "krrrrrrrrrrrwrrrrk",
      "krwwrrrrrrrrrrrrrk",
      "kddrrrrrrwwrrrrddk",
      ".kddddddddddddddk.",
      "..kkkkkkkkkkkkkk..",
      "....kssssssssk....",
      "....kskeskeskk....",
      "....ksseyssyesk...",
      "....kssssssssk....",
      "...kssskkkksssk...",
      "...ksSssssssSsk...",
      "....kSSssssSSk....",
      "...kkkSSkkSSkkk...",
      "..kSSSk....kSSSk..",
      "..kkkkk....kkkkk..",
    ]),
    pals: [
      { k: "#1a0c0c", r: "#d8343a", w: "#fff0e0", d: "#8a1c28", s: "#f0dcc0", S: "#b89a80", e: "#1a0c0c", y: "#ffe060" },
      { k: "#0c121a", r: "#3a7ad8", w: "#e0f4ff", d: "#1c3a8a", s: "#e8e0d0", S: "#a89a88", e: "#0c121a", y: "#80ffd0" },
      { k: "#141008", r: "#d8a030", w: "#fff8d8", d: "#8a5c18", s: "#e8dcc8", S: "#a89478", e: "#141008", y: "#ff6040" },
    ],
  },
  golem: {
    name: "Rün Golemi",
    boss: true,
    rows: pad([
      "........kkkkkkkk........",
      "......kkaaaaaabbkk......",
      ".....kaaaAAaaabbbbk.....",
      ".....kaakkaaaakkbbk.....",
      ".....kaakgkaakgkbbk.....",
      ".....kaaaaaaaaabbbk.....",
      "......kbaaggggabbk......",
      "..kkkkkkbbbbbbbbkkkkkk..",
      ".kaaaakaaaaAAaaaakbbbbk.",
      "kaaAaakaaaaaaaaaakbbbbbk",
      "kaaaabkaagaaaagaakbbbbbk",
      "kaaabbkaaaggggaaakbbbbbk",
      "kbaabbkaaaaggaaaakbbbbbk",
      "kbbbbbkbaaaggaaabkbbbbbk",
      ".kbbbkkbbaaaaaabbkkbbbk.",
      ".kgggk.kbbbbbbbbk.kgggk.",
      ".kgggk.kkkkkkkkkk.kgggk.",
      "..kkk..kaaabkaaabk.kkk..",
      ".......kaabbkaabbk......",
      ".......kabbbkabbbk......",
      "......kaabbbkaabbbk.....",
      "......kkkkkkkkkkkkk.....",
    ]),
    pals: [
      { k: "#0c0e14", a: "#8a8fa0", A: "#c8ccd8", b: "#555a6a", g: "#4af0ff" },
      { k: "#120c08", a: "#a0805a", A: "#dcc49a", b: "#6a4e34", g: "#ff9a2a" },
      { k: "#0a1008", a: "#6a8a5a", A: "#b8d8a0", b: "#3e5a34", g: "#c8ff4a" },
    ],
  },
  demon: {
    name: "Boynuzlu İblis",
    boss: true,
    rows: pad([
      "..kk................kk..",
      ".khhk..............khhk.",
      ".khhk..............khhk.",
      "..khhk....kkkk....khhk..",
      "...khhkkkkrrrrkkkkhhk...",
      "....kkrrrrrrrrrrrrkk....",
      "....krrRRrrrrrrrrrrk....",
      "...krrRkkrrrrrrkkrrrk...",
      "...krrkyykrrrrkyykrrk...",
      "...krrrkkrrrrrrkkrrrk...",
      "...kdrrrrrrrrrrrrrrdk...",
      "....kdrrkwkwkwkwkrdk....",
      ".....kddrrrrrrrrddk.....",
      "..kkkkkkddddddddkkkkkk..",
      ".krrrrrkrrrrRRrrkrrrrrk.",
      "krrRrrkrrrrrrrrrrkrrrrdk",
      "krrrrdkrrrrjjrrrrkdrrrdk",
      "kdrrddkrrrjjjjrrrkddrddk",
      ".kddk.kdrrrjjrrrdk.kddk.",
      ".kwwk.kddrrrrrrddk.kwwk.",
      "..kk...kdddkkdddk...kk..",
      ".......kdddk.kdddk......",
      "......kddddk.kddddk.....",
      "......kkkkkk.kkkkkk.....",
    ]),
    pals: [
      { k: "#120608", r: "#c8283a", R: "#ff6a6a", d: "#7a1424", h: "#e8d8b8", y: "#ffe040", w: "#ffffff", j: "#ffb020" },
      { k: "#08060f", r: "#5a3ab8", R: "#9a7aff", d: "#2c1a6a", h: "#d0d8f0", y: "#40ffb0", w: "#ffffff", j: "#ff40d0" },
      { k: "#0a0a0a", r: "#3a3a44", R: "#70707e", d: "#1c1c24", h: "#f0c040", y: "#ff3030", w: "#ffffff", j: "#ff5020" },
    ],
  },
};

// pixelfx critters kullanılan düşmanlar (kendi animasyonlarıyla)
export const CRITTERS = {
  "critters/flying-skull": { name: "Alevli Kafatası", pivot: [0, -48], scale: 2 },
  "critters/ghost": { name: "Sis Hayaleti", pivot: [0, -36], scale: 2 },
  "critters/eyeball": { name: "Gözcü", pivot: [0, -52], scale: 2 },
  "critters/bat": { name: "Gece Yarasası", pivot: [0, 0], scale: 2 },
};

// ---------- biyomlar ----------
export const BIOMES = [
  { name: "Ateşböceği Ormanı", weather: "weather/fireflies", sky: ["#070c14", "#0f1c24", "#18302e"], far: "#132428", mid: "#0c1a16", ground: ["#1a2a14", "#24391a", "#0f1a0c"], moon: "#e8f0c8", trees: true },
  { name: "Kızıl Sonbahar", weather: "weather/falling-leaves", sky: ["#140a1c", "#2a1228", "#4a1e26"], far: "#2e1424", mid: "#1e0e18", ground: ["#3a2014", "#523018", "#24120c"], moon: "#ffb070", trees: true },
  { name: "Buzul Geçidi", weather: "weather/snow", sky: ["#0a1020", "#16223a", "#2a3e5c"], far: "#1a2440", mid: "#121a30", ground: ["#9ab0d0", "#d0e0f4", "#5a6e92"], moon: "#e8f4ff", peaks: true },
  { name: "Fırtına Kıyısı", weather: "weather/rain", sky: ["#080c16", "#121a2a", "#1c2a3c"], far: "#101824", mid: "#0a1018", ground: ["#2a3040", "#3a4256", "#181c28"], moon: null, peaks: true },
  { name: "Kuzey Işıkları", weather: "weather/aurora", sky: ["#04080e", "#081420", "#0e2028"], far: "#08121a", mid: "#050c12", ground: ["#2a3a4a", "#4a5e72", "#16202a"], moon: null, peaks: true },
  { name: "Sakura Tapınağı", weather: "weather/cherry-blossoms", sky: ["#140c1e", "#2a1634", "#4a2440"], far: "#2a1830", mid: "#1c1024", ground: ["#3a2434", "#54344a", "#22141e"], moon: "#ffe0f0", trees: true },
  { name: "Yıldız Çölü", weather: "weather/shooting-stars", sky: ["#06060e", "#10102a", "#241a3a"], far: "#2a1e30", mid: "#1c1420", ground: ["#5a4430", "#7a5e3e", "#3a2a1c"], moon: "#fff0d0", dunes: true },
];

const hexN = (h) => {
  const v = parseInt(h.slice(1), 16);
  return (255 << 24) | ((v & 255) << 16) | (((v >> 8) & 255) << 8) | ((v >> 16) & 255);
};
const BAY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5].map((v) => (v + 0.5) / 16);

function rng(seed) {
  let s = seed >>> 0 || 1;
  return () => ((s = (s * 1664525 + 1013904223) >>> 0) / 4294967296);
}
function ridge(W, base, amp, seed, oct = 3) {
  const R = rng(seed), out = new Float32Array(W);
  const layers = [];
  for (let o = 0; o < oct; o++) {
    const n = 4 << o, pts = Array.from({ length: n + 2 }, () => R());
    layers.push({ n, pts, a: amp / (1 << o) });
  }
  for (let x = 0; x < W; x++) {
    let y = base;
    for (const L of layers) {
      const f = (x / W) * L.n, i = Math.floor(f), u = f - i, s = u * u * (3 - 2 * u);
      y -= (L.pts[i] * (1 - s) + L.pts[i + 1] * s) * L.a;
    }
    out[x] = y;
  }
  return out;
}
const mix = (a, b, t) => {
  const ch = (s) => Math.round(((a >>> s) & 255) * (1 - t) + ((b >>> s) & 255) * t);
  return (255 << 24) | (ch(16) << 16) | (ch(8) << 8) | ch(0);
};

/** Biyomun arka planını Uint32Array olarak üretir (W x H, zemin GY). */
export function makeBackdrop(biome, W, H, GY, seed) {
  const out = new Uint32Array(W * H);
  const sky = biome.sky.map(hexN), far = hexN(biome.far), mid = hexN(biome.mid);
  const [g0, g1, g2] = biome.ground.map(hexN);
  const R = rng(seed * 977 + 13);
  // gökyüzü: bantlı, Bayer ile geçişli
  for (let y = 0; y < GY; y++) {
    const t = (y / GY) * (sky.length - 1), i = Math.min(sky.length - 2, Math.floor(t)), u = t - i;
    for (let x = 0; x < W; x++) out[y * W + x] = u > BAY[((y & 3) << 2) | (x & 3)] ? sky[i + 1] : sky[i];
  }
  // yıldızlar
  for (let k = 0; k < 70; k++) {
    const x = Math.floor(R() * W), y = Math.floor(R() * GY * 0.6);
    out[y * W + x] = mix(sky[0], 0xffffffff, 0.35 + R() * 0.5);
  }
  // ay
  if (biome.moon) {
    const mc = hexN(biome.moon), cx = 60 + Math.floor(R() * 200), cy = 30 + Math.floor(R() * 14), r = 11;
    for (let y = -r - 6; y <= r + 6; y++)
      for (let x = -r - 6; x <= r + 6; x++) {
        const d = Math.hypot(x, y), px = cx + x, py = cy + y;
        if (px < 0 || py < 0 || px >= W || py >= GY) continue;
        const i = py * W + px;
        if (d <= r) {
          const shade = (x + y) / (2 * r) > 0.35 ? 0.8 : 1;
          const crater = (x - 3) ** 2 + (y + 2) ** 2 < 6 || (x + 4) ** 2 + (y - 4) ** 2 < 4;
          out[i] = mix(sky[0], mc, crater ? 0.78 * shade : shade);
        } else if (d <= r + 6 && (r + 6 - d) / 6 * 0.5 > BAY[((py & 3) << 2) | (px & 3)]) out[i] = mix(out[i], mc, 0.18);
      }
  }
  // uzak sıradağlar
  const farR = ridge(W, GY - 18, biome.peaks ? 70 : 40, seed + 1, 4);
  const midR = ridge(W, GY - 4, biome.dunes ? 22 : 30, seed + 2, 3);
  for (let x = 0; x < W; x++) {
    for (let y = Math.max(0, Math.floor(farR[x])); y < GY; y++) {
      const i = y * W + x;
      // atmosferik derinlik: dağın tepesi gökyüzüne yakın, eteği koyu
      const k = Math.min(1, (y - farR[x]) / 40);
      out[i] = k * 4 > 1 + BAY[((y & 3) << 2) | (x & 3)] * 3 ? far : mix(far, sky[2], 0.3);
    }
    for (let y = Math.max(0, Math.floor(midR[x])); y < GY; y++) out[y * W + x] = y - midR[x] < 1 ? mix(mid, far, 0.6) : mid;
  }
  // ağaç siluetleri
  if (biome.trees) {
    for (let k = 0; k < 16; k++) {
      const tx = Math.floor(R() * W), th = 14 + Math.floor(R() * 22), base = Math.floor(midR[Math.min(W - 1, tx)]) + 3;
      for (let y = 0; y < th; y++) {
        const half = Math.floor((y / th) * 7) + 1;
        for (let x = -half; x <= half; x++) {
          const px = tx + x, py = base - th + y;
          if (px >= 0 && px < W && py >= 0 && py < GY) out[py * W + px] = mix(mid, 0xff000000, 0.25);
        }
      }
      for (let y = base; y < Math.min(GY, base + 4); y++) if (tx >= 0 && tx < W) out[y * W + tx] = mix(mid, 0xff000000, 0.35);
    }
  }
  // zemin: üst çizgi, taş/çim dokusu, koyulaşan derinlik
  for (let y = GY; y < H; y++)
    for (let x = 0; x < W; x++) {
      const i = y * W + x, d = y - GY;
      let c = d === 0 ? g1 : d < 3 ? g0 : mix(g0, g2, Math.min(1, (d - 3) / 22));
      if (d > 4 && ((x * 7 + y * 13 + (x >> 3) * 5) % 23 === 0)) c = mix(c, g1, 0.5);
      if (d > 2 && (Math.floor(x / 16) + Math.floor((y - GY) / 6)) % 2 === 0 && (y - GY) % 6 === 0) c = mix(c, g2, 0.4);
      out[i] = c;
    }
  // çim / taş tutamları
  for (let k = 0; k < 90; k++) {
    const x = Math.floor(R() * W), h = 1 + Math.floor(R() * 3);
    for (let j = 1; j <= h; j++) if (GY - j >= 0) out[(GY - j) * W + x] = j === h ? g1 : g0;
  }
  return out;
}

/** Yoldaş (küçük kahraman) sprite'ı için renk paleti — pixelfx HERO kalıbına uyar. */
export const COMPANION_PALS = [
  { k: "#17121f", h: "#3a2a18", s: "#f3c49d", S: "#c98b6c", e: "#17121f", t: "#3a8a4a", T: "#245c30", b: "#6a4a22", p: "#2c3a24", o: "#4a3018" }, // okçu
  { k: "#17121f", h: "#d8d8e8", s: "#f3c49d", S: "#c98b6c", e: "#17121f", t: "#6a3aa8", T: "#4a2478", b: "#d8b040", p: "#2c2040", o: "#3a2a4a" }, // büyücü
  { k: "#17121f", h: "#8a8a98", s: "#e8b890", S: "#b87a5a", e: "#17121f", t: "#8a9ab8", T: "#5a6a88", b: "#3a4258", p: "#2a3040", o: "#4a4a58" }, // kalkan
  { k: "#17121f", h: "#e85a20", s: "#f3c49d", S: "#c98b6c", e: "#17121f", t: "#b8282a", T: "#7a1820", b: "#f0a020", p: "#3a1a1a", o: "#5a2a18" }, // ateş cadısı
  { k: "#17121f", h: "#f0e0a0", s: "#d8a878", S: "#a87050", e: "#17121f", t: "#e8e0c0", T: "#b8a878", b: "#4ab0ff", p: "#3a3a4a", o: "#5a4a38" }, // şimşek rahibi
  { k: "#17121f", h: "#5a4a3a", s: "#b8a088", S: "#8a7060", e: "#17121f", t: "#6a6058", T: "#4a4038", b: "#8ab040", p: "#3a3430", o: "#2a2420" }, // taş dev
  { k: "#17121f", h: "#1a1a2a", s: "#d8c8e8", S: "#a898b8", e: "#17121f", t: "#2a2a4a", T: "#1a1a30", b: "#c0c8ff", p: "#14142a", o: "#24243a" }, // ay avcısı
  { k: "#17121f", h: "#f0c030", s: "#f3c49d", S: "#c98b6c", e: "#17121f", t: "#c8a028", T: "#8a6a18", b: "#ff4040", p: "#5a2020", o: "#3a1a10" }, // ejder lordu
];
