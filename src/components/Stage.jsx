import { useEffect, useRef, useState } from 'react';
import { Play, Pause, Layers, Grid3x3, ZoomIn, ZoomOut, ImagePlus } from 'lucide-react';
import { ANIMATIONS } from '../engine/promptParser.js';

const BACKDROPS = [
  { id: 'check', label: 'Damalı' },
  { id: 'night', label: 'Koyu' },
  { id: 'paper', label: 'Açık' },
  { id: 'green', label: 'Yeşil ekran' },
];

export default function Stage({ result, busy, onPick }) {
  const canvasRef = useRef(null);
  const [animKey, setAnimKey] = useState(null);
  const [playing, setPlaying] = useState(true);
  const [onion, setOnion] = useState(true);
  const [grid, setGrid] = useState(true);
  const [zoom, setZoom] = useState(1);
  const [backdrop, setBackdrop] = useState('check');
  const [frameIdx, setFrameIdx] = useState(0);
  const [sheetUrl, setSheetUrl] = useState(null);

  const anim = result?.animations.find((a) => a.key === animKey) || result?.animations[0];

  useEffect(() => {
    if (!result) return;
    setAnimKey(result.animations[0].key);
    setFrameIdx(0);
    setSheetUrl(result.canvas.toDataURL('image/png'));
  }, [result]);

  // Oynatma döngüsü
  useEffect(() => {
    if (!anim || !playing) return;
    const id = setInterval(() => setFrameIdx((i) => (i + 1) % anim.frames.length), 1000 / anim.fps);
    return () => clearInterval(id);
  }, [anim, playing]);

  // Kareyi + onion-skin gölgelerini çiz
  useEffect(() => {
    const c = canvasRef.current;
    if (!c || !anim) return;
    const f0 = anim.frames[0].canvas;
    c.width = f0.width;
    c.height = f0.height;
    const ctx = c.getContext('2d');
    ctx.imageSmoothingEnabled = false;
    ctx.clearRect(0, 0, c.width, c.height);
    const n = anim.frames.length;
    const i = frameIdx % n;
    if (onion && n > 2) {
      [[2, 0.12, '#7fb2ff'], [1, 0.25, '#ffb547']].forEach(([back, alpha, color]) => {
        const f = anim.frames[(i - back + n) % n].canvas;
        const tmp = document.createElement('canvas');
        tmp.width = f.width; tmp.height = f.height;
        const t = tmp.getContext('2d');
        t.drawImage(f, 0, 0);
        t.globalCompositeOperation = 'source-atop';
        t.fillStyle = color;
        t.fillRect(0, 0, f.width, f.height);
        ctx.globalAlpha = alpha;
        ctx.drawImage(tmp, 0, 0);
      });
      ctx.globalAlpha = 1;
    }
    ctx.drawImage(anim.frames[i].canvas, 0, 0);
  }, [anim, frameIdx, onion]);

  if (!result) {
    return (
      <section className="stage empty-stage">
        <div className="lightbox-empty">
          <div className="peg-bar" aria-hidden="true"><i /><i /><i /></div>
          <h2>Bir görsel bırak, sonra Run'a bas</h2>
          <p>Karakter ya da eşya PNG/JPG yükle. Düz arka plan otomatik temizlenir, her kare tek görselden çizilir.</p>
          <div className="empty-actions">
            <button className="btn primary" onClick={onPick}><ImagePlus size={16} /> Görsel seç</button>
          </div>
          {busy && <p className="muted">Kareler çiziliyor…</p>}
        </div>
      </section>
    );
  }

  const display = Math.min(420, Math.max(200, result.meta.frameHeight * 2)) * zoom;
  const f = anim.frames[frameIdx % anim.frames.length];

  return (
    <section className="stage">
      <div className="anim-tabs" role="tablist" aria-label="Animasyon">
        {result.animations.map((a) => (
          <button key={a.key} role="tab" aria-selected={a.key === anim.key}
                  className={a.key === anim.key ? 'on' : ''}
                  onClick={() => { setAnimKey(a.key); setFrameIdx(0); }}>
            {ANIMATIONS[a.key]?.label} <small>{a.frames.length}f · {a.fps}fps</small>
          </button>
        ))}
      </div>

      <div className={`lightbox bd-${backdrop}`}>
        <div className="peg-bar" aria-hidden="true"><i /><i /><i /></div>
        <canvas ref={canvasRef} style={{ width: display * (f.w / f.h), height: display }} className="preview-canvas" />
        <div className="frame-counter">{String((frameIdx % anim.frames.length) + 1).padStart(2, '0')} / {String(anim.frames.length).padStart(2, '0')}</div>
      </div>

      <div className="stage-controls">
        <button className="icon-btn" onClick={() => setPlaying((p) => !p)} aria-label={playing ? 'Durdur' : 'Oynat'}>
          {playing ? <Pause size={17} /> : <Play size={17} />}
        </button>
        <input type="range" min={0} max={anim.frames.length - 1} value={frameIdx % anim.frames.length}
               onChange={(e) => { setPlaying(false); setFrameIdx(+e.target.value); }} aria-label="Kare" className="scrub" />
        <button className={`chip-toggle ${onion ? 'on' : ''}`} onClick={() => setOnion((o) => !o)} title="Önceki kareleri gölge olarak göster">
          <Layers size={15} /> Onion skin
        </button>
        <select value={backdrop} onChange={(e) => setBackdrop(e.target.value)} aria-label="Arka plan">
          {BACKDROPS.map((b) => <option key={b.id} value={b.id}>{b.label}</option>)}
        </select>
        <button className="icon-btn" onClick={() => setZoom((z) => Math.max(0.5, z - 0.25))} aria-label="Uzaklaş"><ZoomOut size={16} /></button>
        <button className="icon-btn" onClick={() => setZoom((z) => Math.min(2, z + 0.25))} aria-label="Yakınlaş"><ZoomIn size={16} /></button>
      </div>

      <div className="sheet-wrap">
        <div className="sheet-head">
          <h3>Sprite sheet</h3>
          <span className="muted">{result.meta.width}×{result.meta.height}px, {result.frames.length} kare, kare {result.meta.frameWidth}×{result.meta.frameHeight}px</span>
          <button className={`chip-toggle ${grid ? 'on' : ''}`} onClick={() => setGrid((g) => !g)}><Grid3x3 size={15} /> Izgara</button>
        </div>
        <div className="sheet-scroll bd-check">
          <div className="sheet-inner" style={{ width: result.meta.width, height: result.meta.height }}>
            {sheetUrl && <img src={sheetUrl} alt="Oluşturulan sprite sheet" width={result.meta.width} height={result.meta.height} />}
            {grid && result.frames.map((fr) => (
              <button key={fr.name} className={`cell ${fr === f ? 'cur' : ''}`}
                      style={{ left: fr.x, top: fr.y, width: fr.w, height: fr.h }}
                      title={fr.name}
                      onClick={() => { setAnimKey(fr.anim); setPlaying(false); setFrameIdx(fr.index); }} />
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}
