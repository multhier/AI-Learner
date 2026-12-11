import { Download, FileBraces, Film } from 'lucide-react';
import { setPromptParam, setPromptDirection, ANIMATIONS, DIRECTIONS } from '../engine/promptParser.js';
import { DirectionPad } from './DirectionPicker.jsx';

const SIZE_PRESETS = [32, 64, 128, 256];

function toggleWord(prompt, re, word, on) {
  const cleaned = prompt.replace(re, ' ').replace(/\s{2,}/g, ' ').trim();
  return on ? `${cleaned} ${word}`.trim() : cleaned;
}

export default function Inspector({ prompt, setPrompt, settings, tolerance, setTolerance, result, onExport, hasView, center }) {
  const firstAnim = settings.animations[0];
  const frames = settings.frames || ANIMATIONS[firstAnim]?.frames || 8;
  const fps = settings.fps || ANIMATIONS[firstAnim]?.fps || 12;
  const set = (key, v) => setPrompt(setPromptParam(prompt, key, v));

  return (
    <aside className="inspector" aria-label="Ayarlar">
      <h2>Ayarlar</h2>
      <p className="hint">Buradaki her değişiklik prompta yazılır; prompt her zaman son sözü söyler.</p>

      <div className="field">
        <label htmlFor="f-frames">Kare sayısı</label>
        <div className="stepper">
          <button onClick={() => set('frames', Math.max(1, frames - 1))} aria-label="Azalt">−</button>
          <input id="f-frames" type="number" min={1} max={64} value={frames}
                 onChange={(e) => set('frames', Math.min(64, Math.max(1, +e.target.value || 1)))} />
          <button onClick={() => set('frames', Math.min(64, frames + 1))} aria-label="Artır">+</button>
        </div>
      </div>

      <div className="field">
        <span className="label">Kare boyutu (px)</span>
        <div className="wh">
          <input type="number" aria-label="Genişlik" value={settings.frameWidth} min={8} max={1024}
                 onChange={(e) => set('size', { w: +e.target.value || 8, h: settings.frameHeight })} />
          <span>×</span>
          <input type="number" aria-label="Yükseklik" value={settings.frameHeight} min={8} max={1024}
                 onChange={(e) => set('size', { w: settings.frameWidth, h: +e.target.value || 8 })} />
        </div>
        <div className="presets">
          {SIZE_PRESETS.map((p) => (
            <button key={p} className={settings.frameWidth === p && settings.frameHeight === p ? 'on' : ''}
                    onClick={() => set('size', { w: p, h: p })}>{p}</button>
          ))}
        </div>
      </div>

      <div className="field">
        <label htmlFor="f-quality">Kalite <output>%{settings.quality}</output></label>
        <input id="f-quality" type="range" min={10} max={100} step={5} value={settings.quality}
               onChange={(e) => set('quality', +e.target.value)} />
        <small className="muted">%85 ve üstü 2× süper-örnekleme ile çizer; WebP dışa aktarımda sıkıştırmayı belirler.</small>
      </div>

      <div className="field">
        <label htmlFor="f-fps">Hız <output>{fps} fps</output></label>
        <input id="f-fps" type="range" min={2} max={30} value={fps} onChange={(e) => set('fps', +e.target.value)} />
      </div>

      <div className="field">
        <span className="label">Ölçek</span>
        <div className="presets">
          {[0.5, 1, 2, 3, 4].map((s) => (
            <button key={s} className={settings.scale === s ? 'on' : ''} onClick={() => set('scale', s)}>{s}×</button>
          ))}
        </div>
      </div>

      <div className="field">
        <span className="label">Yön <output>{settings.direction ? `${DIRECTIONS[settings.direction].arrow} ${DIRECTIONS[settings.direction].tr}` : 'Yerinde'}</output></span>
        <DirectionPad compact value={settings.direction} hasView={hasView} center={center}
                      onChange={(d) => setPrompt(setPromptDirection(prompt, d))} />
      </div>

      <div className="field switches">
        <label className="switch">
          <input type="checkbox" checked={settings.pixelArt}
                 onChange={(e) => setPrompt(toggleWord(prompt, /(pixel|piksel)(\s*\d{1,2})?|8-?bit|16-?bit|retro/giu, 'pixel 2', e.target.checked))} />
          Pixel art
        </label>
        <label className="switch">
          <input type="checkbox" checked={settings.shadow}
                 onChange={(e) => setPrompt(toggleWord(prompt, /no shadow|gölgesiz|gölge yok|shadow off/giu, 'no shadow', !e.target.checked))} />
          Zemin gölgesi
        </label>

      </div>

      <div className="field">
        <label htmlFor="f-tol">Arka plan temizleme <output>{tolerance === 0 ? 'kapalı' : tolerance}</output></label>
        <input id="f-tol" type="range" min={0} max={120} step={5} value={tolerance} onChange={(e) => setTolerance(+e.target.value)} />
        <small className="muted">Düz renkli arka planı köşelerden siler. Karakter kenarları da gidiyorsa düşür.</small>
      </div>

      <div className="export">
        <h2>Dışa aktar</h2>
        <button className="btn primary" disabled={!result} onClick={() => onExport('png')}><Download size={16} /> PNG sprite sheet</button>
        <div className="export-row">
          <button className="btn" disabled={!result} onClick={() => onExport('webp')}><Download size={15} /> WebP</button>
          <button className="btn" disabled={!result} onClick={() => onExport('gif')}><Film size={15} /> GIF</button>
          <button className="btn" disabled={!result} onClick={() => onExport('json')}><FileBraces size={15} /> JSON</button>
        </div>
        <small className="muted">JSON, Phaser, PixiJS ve Unity içe aktarıcılarının okuduğu TexturePacker biçimindedir.</small>
      </div>
    </aside>
  );
}
