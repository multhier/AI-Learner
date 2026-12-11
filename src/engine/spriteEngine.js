// Tarayıcıda çalışan sprite motoru.
// Kaynak görseli (karakter / eşya) alır, arka planı temizler, kırpar ve
// seçilen animasyon için her karede vücudu deforme ederek sprite sheet üretir.

import { ANIMATIONS, DIRECTIONS } from './promptParser.js';

const TAU = Math.PI * 2;
const clamp = (v, a, b) => Math.min(b, Math.max(a, v));
const lerp = (a, b, t) => a + (b - a) * t;
const easeOut = (t) => 1 - Math.pow(1 - t, 3);
const easeIn = (t) => t * t * t;
const easeInOut = (t) => (t < 0.5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2);

export function makeCanvas(w, h) {
  const c = document.createElement('canvas');
  c.width = Math.max(1, Math.round(w));
  c.height = Math.max(1, Math.round(h));
  return c;
}

export function loadImage(src) {
  return new Promise((resolve, reject) => {
    const img = new Image();
    img.onload = () => resolve(img);
    img.onerror = reject;
    img.src = src;
  });
}

/**
 * Köşelerden flood-fill ile düz arka planı kaldırır, sonra şeffaf kenarları kırpar.
 * Zaten şeffaf PNG'lerde sadece kırpma yapılır.
 */
export function prepareSource(img, { removeBg = true, tolerance = 40, maxSide = 768 } = {}) {
  const ratio = Math.min(1, maxSide / Math.max(img.width, img.height));
  const w = Math.max(1, Math.round(img.width * ratio));
  const h = Math.max(1, Math.round(img.height * ratio));
  const c = makeCanvas(w, h);
  const ctx = c.getContext('2d', { willReadFrequently: true });
  ctx.drawImage(img, 0, 0, w, h);
  const data = ctx.getImageData(0, 0, w, h);
  const px = data.data;

  if (removeBg) {
    const corners = [0, w - 1, (h - 1) * w, h * w - 1];
    const opaqueCorners = corners.filter((i) => px[i * 4 + 3] > 200);
    if (opaqueCorners.length >= 3) {
      // Köşe renklerinin ortalaması arka plan rengi kabul edilir.
      const bg = [0, 0, 0];
      for (const i of opaqueCorners) for (let k = 0; k < 3; k++) bg[k] += px[i * 4 + k] / opaqueCorners.length;
      let tol2 = tolerance * tolerance * 3;
      // Parıltı / gradyan arka planlar için: komşusuna çok yakın renkteki pikseller,
      // köşe renginden daha uzak olsalar bile (gevşek sınır içinde) arka plan sayılır.
      // Kenar piksellerinin köşe renginden en uzak olanı: arka plan ne kadar değişiyor?
      // Düz arka planda (≤ tolerans) gradyan takibi kapalı; parıltılı arka planda
      // takip, kenarlarda görülen renk aralığıyla sınırlı.
      let borderMax2 = 0;
      const bd = (i) => {
        const o = i * 4;
        if (px[o + 3] < 10) return;
        const v = (px[o] - bg[0]) ** 2 + (px[o + 1] - bg[1]) ** 2 + (px[o + 2] - bg[2]) ** 2;
        if (v > borderMax2) borderMax2 = v;
      };
      for (let x = 0; x < w; x++) { bd(x); bd((h - 1) * w + x); }
      for (let y = 0; y < h; y++) { bd(y * w); bd(y * w + w - 1); }
      const gradientBg = borderMax2 > tol2;
      // Çok düzgün (stüdyo grisi, düz beyaz) arka planda toleransı daralt: arka plana
      // yakın tonlu kumaş, sakal, kürk silinmesin. Sınır: kenar sapmasının 3 katı.
      if (!gradientBg) tol2 = Math.min(tol2, Math.max(12 * 12 * 3, borderMax2 * 9));
      const loose2 = gradientBg ? Math.min(borderMax2 * 1.2, tol2 * 9) : 0;
      const step = Math.max(4, tolerance * 0.15);
      const step2 = step * step * 3;
      const seen = new Uint8Array(w * h);
      const bgMask = new Uint8Array(w * h);
      const stack = [];
      for (let x = 0; x < w; x++) stack.push(x, -1, (h - 1) * w + x, -1);
      for (let y = 0; y < h; y++) stack.push(y * w, -1, y * w + w - 1, -1);
      // Pürüzsüzlük: parıltı/gradyan arka plan dokusuzdur, kumaş-deri-saç dokuludur.
      // Gradyan takibi yalnızca 5×5 komşuluğu çok az değişen piksellerde yapılır.
      const luma = new Float32Array(w * h);
      for (let k = 0; k < w * h; k++) luma[k] = px[k * 4] * 0.299 + px[k * 4 + 1] * 0.587 + px[k * 4 + 2] * 0.114;
      const isSmooth = (i) => {
        const x = i % w, y = (i / w) | 0, c = luma[i];
        for (let dy = -2; dy <= 2; dy++) {
          const yy = y + dy;
          if (yy < 0 || yy >= h) continue;
          for (let dx = -2; dx <= 2; dx++) {
            const xx = x + dx;
            if (xx < 0 || xx >= w) continue;
            if (Math.abs(luma[yy * w + xx] - c) > 5) return false;
          }
        }
        return true;
      };
      const dist = (o, r, g, b) => (px[o] - r) ** 2 + (px[o + 1] - g) ** 2 + (px[o + 2] - b) ** 2;
      while (stack.length) {
        const from = stack.pop();
        const i = stack.pop();
        if (seen[i]) continue;
        const o = i * 4;
        const d = dist(o, bg[0], bg[1], bg[2]);
        let ok = px[o + 3] < 10 || d <= tol2;
        if (!ok && gradientBg && from >= 0 && d <= loose2 && isSmooth(i)) {
          const f = from * 4;
          ok = dist(o, px[f], px[f + 1], px[f + 2]) <= step2;
        }
        if (!ok) continue;
        seen[i] = 1;
        bgMask[i] = 1;
        const x = i % w, y = (i / w) | 0;
        if (x > 0) stack.push(i - 1, i);
        if (x < w - 1) stack.push(i + 1, i);
        if (y > 0) stack.push(i - w, i);
        if (y < h - 1) stack.push(i + w, i);
      }
      for (let i = 0; i < w * h; i++) if (bgMask[i]) px[i * 4 + 3] = 0;
      // Kenar yumuşatma: arka plana komşu ilk piksel halkasını yarı saydam yap (hale kalmasın).
      for (let y = 1; y < h - 1; y++) {
        for (let x = 1; x < w - 1; x++) {
          const i = y * w + x;
          if (bgMask[i]) continue;
          if (bgMask[i - 1] || bgMask[i + 1] || bgMask[i - w] || bgMask[i + w]) px[i * 4 + 3] = Math.round(px[i * 4 + 3] * 0.55);
        }
      }
      ctx.putImageData(data, 0, 0);
    }
  }

  // Şeffaf kenarları kırp.
  let minX = w, minY = h, maxX = -1, maxY = -1;
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      if (px[(y * w + x) * 4 + 3] > 12) {
        if (x < minX) minX = x;
        if (x > maxX) maxX = x;
        if (y < minY) minY = y;
        if (y > maxY) maxY = y;
      }
    }
  }
  if (maxX < 0) return c;
  const out = makeCanvas(maxX - minX + 1, maxY - minY + 1);
  out.getContext('2d').drawImage(c, minX, minY, out.width, out.height, 0, 0, out.width, out.height);
  return out;
}

/**
 * Bir animasyonun t anındaki pozu. t ∈ [0,1).
 * Değerler hücre boyutuna göre normalize: dx/dy karakter yüksekliği oranında.
 */
export function getPose(anim, t, intensity = 1, kind = 'side') {
  const a = intensity;
  const p = { dx: 0, dy: 0, rot: 0, sx: 1, sy: 1, alpha: 1, legs: 0, legH: 1, legV: 1, lean: 0, tint: 0, shadow: 1, glow: 0, slash: 0 };
  const s = Math.sin(t * TAU);
  const c2 = Math.cos(t * TAU * 2);

  switch (anim) {
    case 'idle':
      p.sy = 1 + 0.025 * a * Math.sin(t * TAU);
      p.sx = 1 - 0.012 * a * Math.sin(t * TAU);
      p.lean = 0.01 * a * Math.sin(t * TAU);
      break;
    case 'walk':
      p.legs = 0.55 * a * s;
      p.dy = -Math.abs(Math.sin(t * TAU)) * 0.025 * a;
      p.rot = 0.03 * a;
      p.lean = -0.04 * a * s;
      p.shadow = 1 - Math.abs(s) * 0.08;
      break;
    case 'run':
      p.legs = 1.0 * a * s;
      p.dy = -Math.abs(Math.sin(t * TAU)) * 0.075 * a;
      p.rot = 0.12 * a;
      p.sx = 1 + 0.035 * a * c2;
      p.sy = 1 - 0.035 * a * c2;
      p.lean = -0.06 * a * s;
      p.shadow = 1 - Math.abs(s) * 0.2;
      break;
    case 'jump': {
      // Hazırlık (çömelme) → sağa doğru eğilerek yüksel → havada süzül → yere in.
      const H = 0.32 * a;
      if (t < 0.15) { const k = easeOut(t / 0.15); p.sy = 1 - 0.16 * a * k; p.sx = 1 + 0.12 * a * k; p.rot = 0.06 * a * k; }
      else if (t < 0.5) { const k = easeOut((t - 0.15) / 0.35); p.dy = -H * k; p.sy = lerp(1.12, 1, k); p.sx = lerp(0.92, 1, k); p.legs = 0.45 * a * (1 - k) + 0.25 * a * k; p.rot = lerp(0.06, 0.16, k) * a; }
      else if (t < 0.85) { const k = easeIn((t - 0.5) / 0.35); p.dy = -H * (1 - k); p.sy = lerp(1, 1.06, k); p.sx = lerp(1, 0.96, k); p.legs = lerp(0.25, -0.3, k) * a; p.rot = lerp(0.16, 0.04, k) * a; }
      else { const k = (t - 0.85) / 0.15; const sq = Math.sin(k * Math.PI); p.sy = 1 - 0.14 * a * sq; p.sx = 1 + 0.1 * a * sq; p.rot = 0.04 * a * (1 - k); }
      p.dx = 0.05 * a * Math.sin(t * Math.PI); // ileri (sağa) doğru küçük hamle
      p.lean = 0.05 * a * Math.sin(t * Math.PI);
      p.shadow = 1 + p.dy * 1.6;
      break;
    }
    case 'attack': {
      if (t < 0.35) { const k = easeOut(t / 0.35); p.rot = -0.18 * a * k; p.dx = -0.08 * a * k; p.sy = 1 - 0.05 * k; p.lean = 0.08 * a * k; }
      else if (t < 0.55) { const k = easeOut((t - 0.35) / 0.2); p.rot = lerp(-0.18, 0.24, k) * a; p.dx = lerp(-0.08, 0.2, k) * a; p.sx = 1 + 0.08 * k; p.lean = lerp(0.08, -0.12, k) * a; p.legs = 0.5 * a * k; p.slash = Math.sin(k * Math.PI) + (k > 0.5 ? 0.3 : 0); }
      else { const k = easeInOut((t - 0.55) / 0.45); p.rot = 0.24 * a * (1 - k); p.dx = 0.2 * a * (1 - k); p.sx = 1 + 0.08 * (1 - k); p.lean = -0.12 * a * (1 - k); p.legs = 0.5 * a * (1 - k); p.slash = Math.max(0, 0.6 - k * 2); }
      break;
    }
    case 'hurt': {
      const k = 1 - t;
      p.dx = Math.sin(t * Math.PI * 7) * 0.05 * a * k - 0.04 * a * Math.sin(t * Math.PI);
      p.rot = -0.12 * a * Math.sin(t * Math.PI);
      p.tint = 0.7 * k;
      p.sx = 1 - 0.05 * k * a;
      break;
    }
    case 'death': {
      const k = easeIn(clamp(t / 0.7, 0, 1));
      p.rot = -Math.PI / 2 * k;
      p.dy = -0.08 * Math.sin(clamp(t / 0.4, 0, 1) * Math.PI) * a;
      p.tint = t < 0.2 ? 0.6 * (1 - t / 0.2) : 0;
      p.alpha = t > 0.7 ? 1 - (t - 0.7) / 0.3 * 0.85 : 1;
      p.shadow = 1 + 0.4 * k;
      break;
    }
    case 'spin':
      p.sx = Math.cos(t * TAU);
      if (Math.abs(p.sx) < 0.06) p.sx = 0.06 * Math.sign(p.sx || 1);
      p.dy = -0.03 * a * Math.abs(Math.sin(t * TAU));
      p.shadow = 0.6 + 0.4 * Math.abs(p.sx);
      break;
    case 'float':
      p.dy = -0.06 * a - 0.05 * a * s;
      p.rot = 0.04 * a * Math.cos(t * TAU);
      p.shadow = 0.8 + 0.2 * s;
      break;
    case 'pulse':
      p.sx = p.sy = 1 + 0.07 * a * (0.5 + 0.5 * s);
      p.glow = 0.5 + 0.5 * s;
      break;
    default:
      break;
  }
  // Bakış açısına göre yürüme/koşma: yandan bacaklar öne-arkaya, önden/arkadan
  // sırayla kalkar, çaprazda ikisinin karışımı. Öne eğilme yalnızca yandan görünür.
  if (anim === 'run' || anim === 'walk') {
    if (kind === 'front') {
      p.legH = 0; p.legV = 3.2; p.rot = 0; p.lean = 0;
      p.dx = 0.018 * a * s;
    } else if (kind === 'diag') {
      p.legH = 0.55; p.legV = 2; p.rot *= 0.5; p.lean *= 0.5;
    }
  }
  return p;
}

/** Kaynak görseli bir hücreye pozla birlikte çizer. */
export function drawPose(ctx, src, pose, cell, opts) {
  const { w: cw, h: ch } = cell;
  // Zıplama gibi dikey hareketlerde karakter hücreden taşmasın diye pay bırak.
  const headroom = opts.headroom || 0;
  const fit = Math.min((cw * 0.82) / src.width, (ch * 0.78) / (1 + headroom) / src.height);
  const dw = src.width * fit;
  const dh = src.height * fit;
  const groundY = ch * 0.92;
  const cx = cw / 2 + pose.dx * dh;
  const footY = groundY + pose.dy * dh;

  // Gölge
  if (opts.shadow) {
    ctx.save();
    ctx.globalAlpha = 0.28 * pose.alpha * clamp(pose.shadow, 0.2, 1.6);
    ctx.fillStyle = '#000';
    ctx.beginPath();
    const sw = dw * 0.42 * clamp(pose.shadow, 0.3, 1.5);
    ctx.ellipse(cw / 2 + pose.dx * dh, groundY, sw, Math.max(1, sw * 0.18), 0, 0, TAU);
    ctx.fill();
    ctx.restore();
  }

  // Tint (hasar) için kaynağın kırmızı kopyası
  let img = src;
  if (pose.tint > 0) {
    const tc = makeCanvas(src.width, src.height);
    const tctx = tc.getContext('2d');
    tctx.drawImage(src, 0, 0);
    tctx.globalCompositeOperation = 'source-atop';
    tctx.globalAlpha = pose.tint;
    tctx.fillStyle = '#ff2a2a';
    tctx.fillRect(0, 0, tc.width, tc.height);
    img = tc;
  }

  ctx.save();
  ctx.globalAlpha = pose.alpha;
  ctx.translate(cx, footY);
  ctx.rotate(pose.rot);
  ctx.scale(pose.sx, pose.sy);
  if (pose.glow > 0) {
    ctx.shadowColor = opts.glowColor || 'rgba(255,181,71,0.9)';
    ctx.shadowBlur = 6 + 18 * pose.glow;
  }

  // Yatay bantlar halinde çiz: bacak bölgesi iki yarıya ayrılıp zıt yönde salınır,
  // gövde hafifçe eğilir. Böylece tek bir görselden yürüme/koşma hissi oluşur.
  const hip = 0.6;
  const band = Math.max(1, Math.round(src.height / 120));
  const needsBands = pose.legs !== 0 || pose.lean !== 0;
  if (!needsBands) {
    ctx.drawImage(img, -dw / 2, -dh, dw, dh);
  } else {
    const halfW = src.width / 2;
    for (let y = 0; y < src.height; y += band) {
      const bh = Math.min(band, src.height - y);
      const yn = (y + bh / 2) / src.height;
      const ty = -dh + y * fit;
      const th = bh * fit + 0.6; // bantlar arası çizgi kalmasın
      // Gövde eğilmesi: üstte maksimum, kalçada sıfır
      const leanOff = yn < hip ? pose.lean * dw * (1 - yn / hip) : 0;
      if (yn > hip && pose.legs !== 0) {
        const k = (yn - hip) / (1 - hip);
        const off = pose.legs * pose.legH * dw * 0.16 * k;
        const lift = Math.max(0, pose.legs) * pose.legV * dh * 0.03 * k;
        const lift2 = Math.max(0, -pose.legs) * pose.legV * dh * 0.03 * k;
        ctx.drawImage(img, 0, y, halfW, bh, -dw / 2 + off, ty - lift, dw / 2, th);
        ctx.drawImage(img, halfW, y, halfW, bh, 0 - off, ty - lift2, dw / 2, th);
      } else {
        ctx.drawImage(img, 0, y, src.width, bh, -dw / 2 + leanOff, ty, dw, th);
      }
    }
  }
  ctx.restore();

  // Saldırı efekti: kılıç izi yayı
  if (pose.slash > 0.02) {
    ctx.save();
    ctx.globalAlpha = clamp(pose.slash, 0, 1) * 0.85;
    ctx.strokeStyle = opts.slashColor || '#ffffff';
    ctx.lineCap = 'round';
    ctx.lineWidth = Math.max(2, dh * 0.05);
    ctx.beginPath();
    ctx.arc(cx + dw * 0.15, footY - dh * 0.55, dh * 0.42, -Math.PI * 0.55, Math.PI * 0.25);
    ctx.stroke();
    ctx.restore();
  }
}

/** Tek kareyi kendi canvas'ında üretir (kalite, pixel art, yön dahil). */
// Dikey hareket payı: karakter hücreden taşmasın diye bu oranda küçültülür.
export const HEADROOM = { jump: 0.36, float: 0.12, death: 0.1 };

export function renderFrame(src, anim, t, s) {
  const fw = Math.round(s.frameWidth * s.scale);
  const fh = Math.round(s.frameHeight * s.scale);
  const intensity = s.intensity / 100;
  const dir = DIRECTIONS[s.direction];
  const pose = getPose(anim, t, intensity, dir?.kind || 'side');
  const opts = { shadow: s.shadow, headroom: s.headroom ?? HEADROOM[anim] ?? 0 };

  // Kaliteye göre süper-örnekleme (yüksek kalitede 2x çizip küçültür).
  const ss = s.pixelArt ? 1 : s.quality >= 85 ? 2 : s.quality >= 60 ? 1.5 : 1;
  const px = s.pixelArt ? Math.max(1, s.pixelSize * s.scale) : 1;
  const work = makeCanvas((fw / px) * ss, (fh / px) * ss);
  const wctx = work.getContext('2d');
  wctx.imageSmoothingEnabled = true; // küçültürken yumuşak, pixel art büyütmede keskin
  wctx.imageSmoothingQuality = s.quality >= 85 ? 'high' : s.quality >= 60 ? 'medium' : 'low';
  if (dir?.mirror) {
    wctx.translate(work.width, 0);
    wctx.scale(-1, 1);
  }
  drawPose(wctx, src, pose, { w: work.width, h: work.height }, opts);

  if (s.pixelArt) hardenAlpha(work);

  const out = makeCanvas(fw, fh);
  const octx = out.getContext('2d');
  octx.imageSmoothingEnabled = !s.pixelArt;
  octx.imageSmoothingQuality = 'high';
  octx.drawImage(work, 0, 0, fw, fh);
  return out;
}

// Pixel art için yarı saydam pikselleri ikiye ayır (keskin kenar).
function hardenAlpha(c) {
  const ctx = c.getContext('2d');
  const d = ctx.getImageData(0, 0, c.width, c.height);
  for (let i = 3; i < d.data.length; i += 4) d.data[i] = d.data[i] > 110 ? 255 : 0;
  ctx.putImageData(d, 0, 0);
}

export function framesFor(anim, s) {
  return s.frames || ANIMATIONS[anim]?.frames || 8;
}

/**
 * Tüm sprite sheet'i oluşturur. Her animasyon kendi satır bloğunda.
 * @returns {{ canvas, frames: Array, animations: Array, meta: object }}
 */
export function buildSpriteSheet(src, s) {
  const fw = Math.round(s.frameWidth * s.scale);
  const fh = Math.round(s.frameHeight * s.scale);
  const pad = Math.round(s.padding * s.scale);
  const plans = s.animations.map((anim) => {
    const count = framesFor(anim, s);
    const cols = Math.min(count, s.columns || count);
    const rows = Math.ceil(count / cols);
    return { anim, count, cols, rows };
  });
  const sheetHeadroom = Math.max(0, ...plans.map((p) => HEADROOM[p.anim] || 0));
  const totalCols = Math.max(...plans.map((p) => p.cols));
  const totalRows = plans.reduce((n, p) => n + p.rows, 0);
  const W = totalCols * fw + (totalCols + 1) * pad;
  const H = totalRows * fh + (totalRows + 1) * pad;
  const sheet = makeCanvas(W, H);
  const ctx = sheet.getContext('2d');
  ctx.imageSmoothingEnabled = false;

  const frames = [];
  const animations = [];
  let rowBase = 0;
  for (const plan of plans) {
    const list = [];
    const loop = ANIMATIONS[plan.anim]?.loop !== false;
    for (let i = 0; i < plan.count; i++) {
      const t = loop ? i / plan.count : plan.count > 1 ? i / (plan.count - 1) : 0;
      const col = i % plan.cols;
      const row = rowBase + Math.floor(i / plan.cols);
      const x = pad + col * (fw + pad);
      const y = pad + row * (fh + pad);
      // Aynı sheet'teki tüm animasyonlar aynı ölçekte olsun (oyunda karakter boyu sabit kalsın).
      const f = renderFrame(src, plan.anim, Math.min(t, 0.999), { ...s, headroom: sheetHeadroom });
      ctx.drawImage(f, x, y);
      const entry = { name: `${plan.anim}_${String(i).padStart(2, '0')}`, anim: plan.anim, index: i, x, y, w: fw, h: fh, canvas: f };
      frames.push(entry);
      list.push(entry);
    }
    animations.push({ key: plan.anim, fps: s.fps || ANIMATIONS[plan.anim]?.fps || 12, loop, frames: list });
    rowBase += plan.rows;
  }

  return {
    canvas: sheet,
    frames,
    animations,
    meta: { width: W, height: H, frameWidth: fw, frameHeight: fh, padding: pad, settings: { ...s } },
  };
}

/** Phaser / Pixi / Unity içe aktarımına uygun JSON (TexturePacker "hash" biçimi). */
export function sheetToJSON(result, imageName = 'spritesheet.png') {
  const frames = {};
  for (const f of result.frames) {
    frames[f.name] = {
      frame: { x: f.x, y: f.y, w: f.w, h: f.h },
      rotated: false,
      trimmed: false,
      spriteSourceSize: { x: 0, y: 0, w: f.w, h: f.h },
      sourceSize: { w: f.w, h: f.h },
      duration: Math.round(1000 / (result.animations.find((a) => a.key === f.anim)?.fps || 12)),
    };
  }
  const animations = {};
  for (const a of result.animations) animations[a.key] = a.frames.map((f) => f.name);
  return {
    frames,
    animations,
    meta: {
      app: 'SpriteLab',
      version: '1.0',
      image: imageName,
      format: 'RGBA8888',
      size: { w: result.meta.width, h: result.meta.height },
      scale: '1',
    },
  };
}
