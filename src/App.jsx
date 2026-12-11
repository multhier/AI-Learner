import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { Box, Clock, Trash } from 'lucide-react';
import Composer from './components/Composer.jsx';
import Stage from './components/Stage.jsx';
import Inspector from './components/Inspector.jsx';
import { parsePrompt, ANIMATIONS } from './engine/promptParser.js';
import { buildSpriteSheet, loadImage, prepareSource, sheetToJSON } from './engine/spriteEngine.js';
import { canvasToBlob, downloadBlob, framesToGif } from './engine/exporters.js';
import { demoKnight, demoPotion } from './engine/demo.js';

let uid = 0;
const nextId = () => `${Date.now().toString(36)}${uid++}`;

export default function App() {
  const [assets, setAssets] = useState([]);
  const [activeId, setActiveId] = useState(null);
  const [prompt, setPrompt] = useState('run 8 frames 128x128 quality 90');
  const [tolerance, setTolerance] = useState(40);
  const [result, setResult] = useState(null);
  const [history, setHistory] = useState([]);
  const [busy, setBusy] = useState(false);
  const [toast, setToast] = useState(null);
  const [dragging, setDragging] = useState(false);
  const fileRef = useRef(null);

  const { settings } = useMemo(() => parsePrompt(prompt), [prompt]);
  const asset = assets.find((a) => a.id === activeId) || null;

  // Örnek varlıklar: görsel yüklemeden de denenebilsin.
  useEffect(() => {
    const samples = [
      { name: 'Örnek şövalye', canvas: demoKnight() },
      { name: 'Örnek iksir', canvas: demoPotion() },
    ].map((s) => ({ id: nextId(), name: s.name, raw: s.canvas, thumb: s.canvas.toDataURL(), sample: true }));
    setAssets(samples);
    setActiveId(samples[0].id);
  }, []);

  const notify = (msg) => {
    setToast(msg);
    clearTimeout(notify.t);
    notify.t = setTimeout(() => setToast(null), 2600);
  };

  const addFiles = useCallback(async (files) => {
    const imgs = files.filter((f) => f.type.startsWith('image/'));
    if (!imgs.length) { notify('Yalnızca görsel dosyaları yüklenebilir (PNG, JPG, WebP).'); return; }
    const added = [];
    for (const f of imgs) {
      const url = URL.createObjectURL(f);
      try {
        const img = await loadImage(url);
        added.push({ id: nextId(), name: f.name, raw: img, thumb: url });
      } catch {
        notify(`${f.name} açılamadı.`);
      }
    }
    if (added.length) {
      setAssets((a) => [...added, ...a]);
      setActiveId(added[0].id);
      notify(`${added.length} görsel eklendi. Şimdi Run'a bas.`);
    }
  }, []);

  const run = useCallback((overridePrompt) => {
    const p = typeof overridePrompt === 'string' ? overridePrompt : prompt;
    if (!asset) { notify('Önce bir karakter ya da eşya görseli ekle.'); return; }
    const { settings: s } = parsePrompt(p);
    setBusy(true);
    // Arayüz önce "çiziliyor" durumunu göstersin diye bir kare beklet.
    setTimeout(() => {
      try {
        const src = prepareSource(asset.raw, { removeBg: s.removeBg && tolerance > 0, tolerance });
        const res = buildSpriteSheet(src, s);
        const entry = { id: nextId(), prompt: p, assetName: asset.name, thumb: res.frames[0].canvas.toDataURL(), result: res };
        setResult(res);
        setHistory((h) => [entry, ...h].slice(0, 30));
      } catch (err) {
        console.error(err);
        notify('Sprite oluşturulamadı: ' + err.message);
      } finally {
        setBusy(false);
      }
    }, 30);
  }, [asset, prompt, tolerance]);

  async function onExport(kind) {
    if (!result) return;
    const safe = (asset?.name || 'sprite').replace(/\.[^.]+$/, '')
      .replace(/[çğıöşüÇĞİÖŞÜ]/g, (c) => ({ ç: 'c', ğ: 'g', ı: 'i', ö: 'o', ş: 's', ü: 'u', Ç: 'C', Ğ: 'G', İ: 'I', Ö: 'O', Ş: 'S', Ü: 'U' })[c])
      .replace(/[^\w-]+/g, '-');
    const base = `${safe}_${result.animations.map((a) => a.key).join('-')}`;
    if (kind === 'png' || kind === 'webp') {
      const blob = await canvasToBlob(result.canvas, kind, settings.quality);
      downloadBlob(blob, `${base}.${kind}`);
    } else if (kind === 'json') {
      const json = JSON.stringify(sheetToJSON(result, `${base}.png`), null, 2);
      downloadBlob(new Blob([json], { type: 'application/json' }), `${base}.json`);
    } else if (kind === 'gif') {
      for (const a of result.animations) downloadBlob(framesToGif(a.frames, a.fps), `${base}_${a.key}.gif`);
    }
    notify('İndirme başladı.');
  }

  function onDrop(e) {
    e.preventDefault();
    setDragging(false);
    addFiles([...e.dataTransfer.files]);
  }

  return (
    <div className={`app ${dragging ? 'dragging' : ''}`}
         onDragOver={(e) => { e.preventDefault(); setDragging(true); }}
         onDragLeave={(e) => { if (e.target === e.currentTarget) setDragging(false); }}
         onDrop={onDrop}>
      <header className="topbar">
        <div className="brand">
          <span className="logo" aria-hidden="true" />
          SpriteLab
        </div>
        <span className="muted top-hint">Görsel → prompt → sprite sheet. Her şey tarayıcında çizilir, hiçbir dosya yüklenmez.</span>
      </header>

      <nav className="sidebar" aria-label="Varlıklar ve geçmiş">
        <h2><Box size={15} /> Varlıklar</h2>
        <ul className="asset-list">
          {assets.map((a) => (
            <li key={a.id}>
              <button className={`asset ${a.id === activeId ? 'on' : ''}`} onClick={() => setActiveId(a.id)}>
                <img src={a.thumb} alt="" />
                <span>{a.name}</span>
              </button>
              {!a.sample && (
                <button className="icon-btn sm del" aria-label={`${a.name} sil`}
                        onClick={() => { setAssets((x) => x.filter((y) => y.id !== a.id)); if (a.id === activeId) setActiveId(null); }}>
                  <Trash size={13} />
                </button>
              )}
            </li>
          ))}
        </ul>
        <button className="btn ghost full" onClick={() => fileRef.current?.click()}>Görsel yükle</button>
        <input ref={fileRef} type="file" accept="image/*" hidden multiple
               onChange={(e) => { addFiles([...e.target.files]); e.target.value = ''; }} />

        <h2><Clock size={15} /> Geçmiş</h2>
        {history.length === 0 && <p className="muted small">Oluşturduğun sprite'lar burada listelenir.</p>}
        <ul className="history">
          {history.map((h) => (
            <li key={h.id}>
              <button className={result === h.result ? 'on' : ''} onClick={() => { setResult(h.result); setPrompt(h.prompt); }}>
                <img src={h.thumb} alt="" />
                <span>
                  <b>{h.result.animations.map((a) => ANIMATIONS[a.key]?.label).join(' + ')}</b>
                  <small>{h.prompt}</small>
                </span>
              </button>
            </li>
          ))}
        </ul>
      </nav>

      <main className="main">
        <Stage result={result} busy={busy} onPick={() => fileRef.current?.click()} />
        <Composer
          prompt={prompt}
          setPrompt={setPrompt}
          asset={asset}
          onClearAsset={() => setActiveId(null)}
          onFiles={addFiles}
          onRun={run}
          busy={busy}
        />
      </main>

      <Inspector prompt={prompt} setPrompt={setPrompt} settings={settings}
                 tolerance={tolerance} setTolerance={setTolerance}
                 result={result} onExport={onExport} />

      {dragging && <div className="drop-overlay">Görseli bırak</div>}
      {toast && <div className="toast" role="status">{toast}</div>}
    </div>
  );
}
