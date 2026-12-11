import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { Box, Clock, Trash, Sparkles, KeyRound, X, LoaderCircle, Plus } from 'lucide-react';
import Composer from './components/Composer.jsx';
import Stage from './components/Stage.jsx';
import Inspector from './components/Inspector.jsx';
import DirectionPicker from './components/DirectionPicker.jsx';
import AiSettings from './components/AiSettings.jsx';
import { parsePrompt, ANIMATIONS, DIRECTIONS, LOCOMOTION, setPromptDirection } from './engine/promptParser.js';
import { VIEWS, generateView, loadAiSettings, saveAiSettings } from './engine/aiViews.js';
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
  const [picker, setPicker] = useState(null); // { step, anims, prompt, direction }
  const [aiCfg, setAiCfg] = useState(loadAiSettings);
  const [aiOpen, setAiOpen] = useState(false);
  const [aiBusy, setAiBusy] = useState(null); // üretilen görünüm adı
  const [aiError, setAiError] = useState(null);
  const fileRef = useRef(null);
  const viewFileRef = useRef(null);
  const viewSlotRef = useRef(null);

  const { settings } = useMemo(() => parsePrompt(prompt), [prompt]);
  const asset = assets.find((a) => a.id === activeId) || null;
  const aiReady = !!aiCfg.apiKey;
  const hasViewOf = (a, view) => !!a && (view === 'front' || !!a.views?.[view]);
  const hasView = (view) => hasViewOf(asset, view);

  // Örnek varlıklar: görsel yüklemeden de denenebilsin.
  useEffect(() => {
    const samples = [
      { name: 'Örnek şövalye', canvas: demoKnight() },
      { name: 'Örnek iksir', canvas: demoPotion() },
    ].map((s) => ({ id: nextId(), name: s.name, raw: s.canvas, thumb: s.canvas.toDataURL(), sample: true, views: {} }));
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
        added.push({ id: nextId(), name: f.name, raw: img, thumb: url, views: {} });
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

  // Sprite üretimi. opts.asset: güncellenmiş varlık (yeni görünüm eklendiyse),
  // opts.forceFront: görünüm yoksa önden görselle devam et.
  const run = useCallback((overridePrompt, opts = {}) => {
    const p = typeof overridePrompt === 'string' ? overridePrompt : prompt;
    const a = opts.asset || asset;
    if (!a) { notify('Önce bir karakter ya da eşya görseli ekle.'); return; }
    const { settings: s } = parsePrompt(p);

    // Koş / yürü için yön belirtilmediyse sor.
    const anims = s.animations;
    if (!s.direction && !opts.noDirection && anims.some((x) => LOCOMOTION.includes(x))) {
      setAiError(null);
      setPicker({ step: 'choose', anims, prompt: p, direction: null });
      return;
    }
    // Seçilen yönün görünümü yoksa oluşturmayı teklif et.
    const dir = s.direction ? DIRECTIONS[s.direction] : null;
    if (dir && !opts.forceFront && !hasViewOf(a, dir.view)) {
      setAiError(null);
      setPicker({ step: 'missing', anims, prompt: p, direction: s.direction });
      return;
    }
    setPicker(null);
    const srcImg = dir && !opts.forceFront && dir.view !== 'front' ? a.views[dir.view].raw : a.raw;

    setBusy(true);
    // Arayüz önce "çiziliyor" durumunu göstersin diye bir kare beklet.
    setTimeout(() => {
      try {
        const src = prepareSource(srcImg, { removeBg: s.removeBg && tolerance > 0, tolerance });
        const res = buildSpriteSheet(src, s);
        const entry = { id: nextId(), prompt: p, assetName: a.name, thumb: res.frames[0].canvas.toDataURL(), result: res };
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

  function withView(a, view, raw, thumb, extra = {}) {
    const next = { ...a, views: { ...a.views, [view]: { raw, thumb, ...extra } } };
    setAssets((list) => list.map((x) => (x.id === a.id ? next : x)));
    return next;
  }

  async function createViewWithAi(view, then) {
    if (!asset) return;
    if (!aiReady) { setAiOpen(true); return; }
    setAiBusy(view);
    setAiError(null);
    try {
      const url = await generateView(aiCfg, asset.raw, view);
      const img = await loadImage(url);
      const next = withView(asset, view, img, url, { ai: true });
      notify(`${VIEWS[view].label} görünümü oluşturuldu.`);
      then?.(next);
    } catch (err) {
      setAiError(err.message);
      if (!then) notify(err.message);
    } finally {
      setAiBusy(null);
    }
  }

  async function uploadView(view, file, then) {
    if (!asset || !file?.type.startsWith('image/')) return;
    const url = URL.createObjectURL(file);
    const img = await loadImage(url);
    const next = withView(asset, view, img, url);
    then?.(next);
  }

  function chooseDirection(dir) {
    const next = setPromptDirection(picker.prompt, dir);
    setPrompt(next);
    if (dir === null) run(next, { noDirection: true });
    else run(next);
  }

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
        <span className="muted top-hint">Görsel → prompt → sprite sheet. Sprite'lar tarayıcında çizilir.</span>
        <button className={`chip-toggle ai-chip ${aiReady ? 'on' : ''}`} onClick={() => setAiOpen(true)}>
          <KeyRound size={14} /> {aiReady ? 'Yapay zekâ bağlı' : 'Yapay zekâyı bağla'}
        </button>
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

        {asset && (
          <>
            <h2>Görünümler</h2>
            <p className="muted small views-note">Yönlü koşu için karakterin farklı açılardan görünümleri. Sol yönler aynalanır.</p>
            <ul className="views">
              {Object.entries(VIEWS).map(([key, v]) => {
                const has = hasView(key);
                const thumb = key === 'front' ? asset.thumb : asset.views?.[key]?.thumb;
                return (
                  <li key={key} className={has ? 'has' : ''}>
                    <button className="view-slot" title={`${v.label}: ${v.hint}. Tıkla ve görsel yükle.`}
                            onClick={() => { if (key === 'front') return; viewSlotRef.current = key; viewFileRef.current?.click(); }}
                            disabled={key === 'front'}>
                      {has ? <img src={thumb} alt="" /> : <span className="view-arrow">{aiBusy === key ? <LoaderCircle size={16} className="spin" /> : <Plus size={16} />}</span>}
                    </button>
                    <span className="view-label">{v.arrow} {v.label}</span>
                    {key !== 'front' && !has && (
                      <button className="icon-btn sm" title={`${v.label} görünümünü yapay zekâ ile oluştur`} aria-label={`${v.label} oluştur`}
                              disabled={!!aiBusy} onClick={() => createViewWithAi(key)}><Sparkles size={13} /></button>
                    )}
                    {key !== 'front' && has && (
                      <button className="icon-btn sm" aria-label={`${v.label} görünümünü kaldır`}
                              onClick={() => { const { [key]: _, ...rest } = asset.views; setAssets((l) => l.map((x) => (x.id === asset.id ? { ...x, views: rest } : x))); }}>
                        <X size={13} />
                      </button>
                    )}
                  </li>
                );
              })}
            </ul>
            <input ref={viewFileRef} type="file" accept="image/*" hidden
                   onChange={(e) => { uploadView(viewSlotRef.current, e.target.files[0]); e.target.value = ''; }} />
          </>
        )}

        <h2><Clock size={15} /> Geçmiş</h2>
        {history.length === 0 && <p className="muted small">Oluşturduğun sprite'lar burada listelenir.</p>}
        <ul className="history">
          {history.map((h) => (
            <li key={h.id}>
              <button className={result === h.result ? 'on' : ''} onClick={() => { setResult(h.result); setPrompt(h.prompt); }}>
                <img src={h.thumb} alt="" />
                <span>
                  <b>
                    {h.result.animations.map((a) => ANIMATIONS[a.key]?.label).join(' + ')}
                    {h.result.meta.settings.direction && ` ${DIRECTIONS[h.result.meta.settings.direction].arrow} ${DIRECTIONS[h.result.meta.settings.direction].tr}`}
                  </b>
                  <small>{h.prompt}</small>
                </span>
              </button>
            </li>
          ))}
        </ul>
      </nav>

      <main className="main">
        <Stage result={result} busy={busy} onPick={() => fileRef.current?.click()} />
        <div className="composer-wrap">
        {picker && (
          <DirectionPicker
            state={picker}
            asset={asset}
            hasView={hasView}
            aiReady={aiReady}
            aiBusy={!!aiBusy}
            aiError={aiError}
            onChoose={chooseDirection}
            onGenerateAi={() => createViewWithAi(DIRECTIONS[picker.direction].view, (a) => run(picker.prompt, { asset: a }))}
            onUploadView={(f) => uploadView(DIRECTIONS[picker.direction].view, f, (a) => run(picker.prompt, { asset: a }))}
            onFallback={() => run(picker.prompt, { forceFront: true })}
            onOpenAiSettings={() => setAiOpen(true)}
            onClose={() => setPicker(null)}
          />
        )}
        <Composer
          prompt={prompt}
          setPrompt={setPrompt}
          asset={asset}
          onClearAsset={() => setActiveId(null)}
          onFiles={addFiles}
          onRun={run}
          busy={busy}
        />
        </div>
      </main>

      <Inspector prompt={prompt} setPrompt={setPrompt} settings={settings}
                 tolerance={tolerance} setTolerance={setTolerance}
                 hasView={hasView} center={asset?.thumb}
                 result={result} onExport={onExport} />

      {aiOpen && (
        <AiSettings value={aiCfg} onClose={() => setAiOpen(false)}
                    onSave={(cfg) => { setAiCfg(cfg); saveAiSettings(cfg); setAiOpen(false); notify(cfg.apiKey ? 'Yapay zekâ bağlantısı kaydedildi.' : 'Yapay zekâ bağlantısı kaldırıldı.'); }} />
      )}
      {dragging && <div className="drop-overlay">Görseli bırak</div>}
      {toast && <div className="toast" role="status">{toast}</div>}
    </div>
  );
}
