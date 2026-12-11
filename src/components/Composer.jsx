import { useEffect, useMemo, useRef, useState } from 'react';
import {
  Footprints, Rabbit, Sword, HeartCrack, Skull, Rotate3d, Feather, Sparkles, ArrowUpFromLine,
  Hourglass, ImagePlus, X, LoaderCircle, CornerDownLeft,
} from 'lucide-react';
import { ANIMATIONS, LOCOMOTION, parsePrompt, setPromptAnimation, setPromptDirection } from '../engine/promptParser.js';

export const ANIM_ICONS = {
  idle: Hourglass, walk: Footprints, run: Rabbit, jump: ArrowUpFromLine, attack: Sword,
  hurt: HeartCrack, death: Skull, spin: Rotate3d, float: Feather, pulse: Sparkles,
};

// "/" yazınca açılan öneri menüsü
const SNIPPETS = [
  ...Object.entries(ANIMATIONS).map(([k, a]) => ({ id: k, insert: k, title: `${a.label} · ${a.tr}`, hint: `${a.frames} kare, ${a.fps} fps` })),
  { id: 'frames', insert: '8 frames', title: 'Kare sayısı', hint: '8 frames / 12 kare' },
  { id: 'size', insert: '128x128', title: 'Kare boyutu', hint: '64x64, 128x96 …' },
  { id: 'quality', insert: 'quality 90', title: 'Kalite', hint: 'quality 60, kalite yüksek' },
  { id: 'fps', insert: '12 fps', title: 'Oynatma hızı', hint: '6–30 fps' },
  { id: 'scale', insert: 'scale 2', title: 'Ölçek', hint: 'Çıktıyı büyütür' },
  { id: 'pixel', insert: 'pixel 3', title: 'Pixel art', hint: 'Keskin piksel görünümü' },
  { id: 'cols', insert: 'cols 4', title: 'Sütun sayısı', hint: 'Sheet düzeni' },
  { id: 'right', insert: 'right', title: 'Yön: sağa →', hint: 'right, left, up, down, up-right, down-left …' },
  { id: 'downright', insert: 'down-right', title: 'Yön: sağ aşağı ↘', hint: 'Çapraz (3/4) görünüm' },
  { id: 'shadow', insert: 'no shadow', title: 'Gölgeyi kapat', hint: '' },
];

export default function Composer({ prompt, setPrompt, asset, onClearAsset, onFiles, onRun, busy }) {
  const ta = useRef(null);
  const fileRef = useRef(null);
  const [menu, setMenu] = useState(null); // { query, index }
  const { settings, tags } = useMemo(() => parsePrompt(prompt), [prompt]);

  useEffect(() => {
    const el = ta.current;
    if (!el) return;
    el.style.height = 'auto';
    el.style.height = Math.min(180, el.scrollHeight) + 'px';
  }, [prompt]);

  const matches = menu
    ? SNIPPETS.filter((s) => (s.id + ' ' + s.title).toLocaleLowerCase('tr').includes(menu.query)).slice(0, 7)
    : [];

  function updateMenu(value, caret) {
    const before = value.slice(0, caret);
    const m = before.match(/(^|\s)\/([\p{L}\d]*)$/u);
    setMenu(m ? { query: m[2].toLocaleLowerCase('tr'), index: 0, start: caret - m[2].length - 1, end: caret } : null);
  }

  function applySnippet(sn) {
    const next = prompt.slice(0, menu.start) + sn.insert + ' ' + prompt.slice(menu.end);
    setPrompt(next.replace(/\s{2,}/g, ' '));
    setMenu(null);
    requestAnimationFrame(() => ta.current?.focus());
  }

  function onKeyDown(e) {
    if (menu && matches.length) {
      if (e.key === 'ArrowDown') { e.preventDefault(); setMenu({ ...menu, index: (menu.index + 1) % matches.length }); return; }
      if (e.key === 'ArrowUp') { e.preventDefault(); setMenu({ ...menu, index: (menu.index - 1 + matches.length) % matches.length }); return; }
      if (e.key === 'Enter' || e.key === 'Tab') { e.preventDefault(); applySnippet(matches[menu.index]); return; }
      if (e.key === 'Escape') { setMenu(null); return; }
    }
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      onRun();
    }
  }

  function onPaste(e) {
    const files = [...e.clipboardData.files].filter((f) => f.type.startsWith('image/'));
    if (files.length) { e.preventDefault(); onFiles(files); }
  }

  function clickAnim(key) {
    let next = setPromptAnimation(prompt, key);
    // Koş / yürü simgesi her zaman yön sorsun.
    if (LOCOMOTION.includes(key)) next = setPromptDirection(next, null);
    setPrompt(next);
    onRun(next);
  }

  const activeAnims = settings.animations;

  return (
    <div className="composer" onPaste={onPaste}>
      {menu && matches.length > 0 && (
        <ul className="slash-menu" role="listbox" aria-label="Prompt önerileri">
          {matches.map((s, i) => (
            <li key={s.id} role="option" aria-selected={i === menu.index}
                className={i === menu.index ? 'on' : ''}
                onMouseDown={(e) => { e.preventDefault(); applySnippet(s); }}>
              <span className="sn-title">{s.title}</span>
              <code>{s.insert}</code>
              {s.hint && <span className="sn-hint">{s.hint}</span>}
            </li>
          ))}
        </ul>
      )}

      <div className="composer-body">
        {asset ? (
          <div className="attach">
            <img src={asset.thumb} alt="" />
            <span>{asset.name}</span>
            <button className="icon-btn sm" onClick={onClearAsset} aria-label="Görseli kaldır"><X size={14} /></button>
          </div>
        ) : (
          <button className="attach empty" onClick={() => fileRef.current?.click()}>
            <ImagePlus size={16} /> Karakter ya da eşya görseli ekle (sürükle, yapıştır veya seç)
          </button>
        )}

        <textarea
          ref={ta}
          rows={1}
          value={prompt}
          placeholder="Ne yapsın? Örn: run 8 frames 128x128 quality 90 12 fps — komutlar için / yaz"
          onChange={(e) => { setPrompt(e.target.value); updateMenu(e.target.value, e.target.selectionStart); }}
          onKeyDown={onKeyDown}
          onBlur={() => setTimeout(() => setMenu(null), 120)}
          aria-label="Sprite promptu"
        />

        <div className="tags" aria-live="polite">
          {tags.length === 0 && <span className="tag ghost">Varsayılan: Run · 128×128 · %90 kalite</span>}
          {tags.map((t) => <span key={t.key} className={`tag t-${t.key}`}>{t.label}</span>)}
        </div>
      </div>

      <div className="composer-bar">
        <button className="icon-btn" onClick={() => fileRef.current?.click()} aria-label="Görsel yükle" title="Görsel yükle">
          <ImagePlus size={18} />
        </button>
        <input ref={fileRef} type="file" accept="image/*" hidden multiple
               onChange={(e) => { onFiles([...e.target.files]); e.target.value = ''; }} />
        <span className="bar-sep" />
        <div className="anim-icons" role="toolbar" aria-label="Animasyonlar">
          {Object.entries(ANIMATIONS).map(([k, a]) => {
            const Icon = ANIM_ICONS[k];
            return (
              <button key={k} className={`anim-btn ${activeAnims.includes(k) ? 'on' : ''}`}
                      onClick={() => clickAnim(k)} title={`${a.label} (${a.tr}) — tıkla ve oluştur`} aria-label={a.label}>
                <Icon size={17} />
                <span>{a.tr}</span>
              </button>
            );
          })}
        </div>
        <button className="run-btn" onClick={() => onRun()} disabled={busy}>
          {busy ? <LoaderCircle size={18} className="spin" /> : <CornerDownLeft size={18} />}
          {busy ? 'Çiziliyor' : 'Run'}
        </button>
      </div>
    </div>
  );
}
