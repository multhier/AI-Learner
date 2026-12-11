import { useEffect, useRef } from 'react';
import {
  ArrowUpLeft, ArrowUp, ArrowUpRight, ArrowLeft, ArrowRight, ArrowDownLeft, ArrowDown, ArrowDownRight,
  Sparkles, Upload, X, LoaderCircle, KeyRound,
} from 'lucide-react';
import { DIRECTIONS, ANIMATIONS } from '../engine/promptParser.js';
import { VIEWS } from '../engine/aiViews.js';

const GRID = [
  ['up-left', ArrowUpLeft], ['up', ArrowUp], ['up-right', ArrowUpRight],
  ['left', ArrowLeft], [null, null], ['right', ArrowRight],
  ['down-left', ArrowDownLeft], ['down', ArrowDown], ['down-right', ArrowDownRight],
];

/** 3×3 yön ızgarası. Ortada karakter küçük resmi durur. */
export function DirectionPad({ value, onChange, hasView, center, compact = false }) {
  return (
    <div className={`dir-pad ${compact ? 'compact' : ''}`} role="radiogroup" aria-label="Yön">
      {GRID.map(([d, Icon], i) => {
        if (!d) {
          return (
            <button key="c" className={`dir-center ${value === null ? 'on' : ''}`} role="radio" aria-checked={value === null}
                    onClick={() => onChange(null)} title="Yön yok (yerinde)">
              {center ? <img src={center} alt="" /> : '•'}
            </button>
          );
        }
        const info = DIRECTIONS[d];
        const ready = hasView?.(info.view);
        return (
          <button key={d} role="radio" aria-checked={value === d}
                  className={`dir-btn ${value === d ? 'on' : ''} ${ready ? 'ready' : ''}`}
                  onClick={() => onChange(d)}
                  title={`${info.tr} — ${VIEWS[info.view].label}${info.mirror ? ' (aynalanır)' : ''}${ready ? '' : ', görünüm henüz yok'}`}
                  aria-label={info.tr}>
            <Icon size={compact ? 15 : 20} />
          </button>
        );
      })}
    </div>
  );
}

/**
 * Koş / yürü için yön soran açılır panel. İki adımlı:
 *  choose  – yön seç
 *  missing – seçilen yönün görünümü yok: yapay zekâ ile oluştur / yükle / önden devam et
 */
export default function DirectionPicker({
  state, asset, hasView, aiReady, aiBusy, aiError,
  onChoose, onGenerateAi, onUploadView, onFallback, onOpenAiSettings, onClose,
}) {
  const fileRef = useRef(null);
  const ref = useRef(null);

  useEffect(() => {
    const onKey = (e) => { if (e.key === 'Escape' && !aiBusy) onClose(); };
    window.addEventListener('keydown', onKey);
    ref.current?.querySelector('.dir-btn')?.focus();
    return () => window.removeEventListener('keydown', onKey);
  }, [onClose, aiBusy]);

  const animLabel = state.anims.map((a) => ANIMATIONS[a]?.tr).join(' + ');
  const dir = state.direction ? DIRECTIONS[state.direction] : null;
  const view = dir ? VIEWS[dir.view] : null;

  return (
    <div className="dir-popover" ref={ref} role="dialog" aria-label="Yön seç">
      <div className="dir-head">
        <strong>{state.step === 'choose' ? `${animLabel}: hangi yöne?` : `${dir.arrow} ${dir.tr} için ${view.label.toLocaleLowerCase('tr')} gerekiyor`}</strong>
        <button className="icon-btn sm" onClick={onClose} aria-label="Kapat" disabled={aiBusy}><X size={14} /></button>
      </div>

      {state.step === 'choose' && (
        <>
          <DirectionPad value={state.direction} onChange={onChoose} hasView={hasView} center={asset?.thumb} />
          <p className="dir-note">Yeşil noktalı yönlerin görünümü hazır. Diğerleri için karakterin o açıdan görünümü oluşturulur.</p>
        </>
      )}

      {state.step === 'missing' && (
        <div className="dir-missing">
          <p>
            Yüklenen görsel karakteri önden gösteriyor. {dir.tr.toLocaleLowerCase('tr')} koşu için önce karakterin
            {' '}{view.label.toLocaleLowerCase('tr')} görünümü ({view.hint.toLocaleLowerCase('tr')}) çizilmeli.
          </p>
          {aiError && <p className="error" role="alert">{aiError}</p>}
          <div className="dir-actions">
            {aiReady ? (
              <button className="btn primary" onClick={onGenerateAi} disabled={aiBusy}>
                {aiBusy ? <LoaderCircle size={16} className="spin" /> : <Sparkles size={16} />}
                {aiBusy ? `${view.label} çiziliyor…` : `${view.label} oluştur ve sprite'ı yap`}
              </button>
            ) : (
              <button className="btn primary" onClick={onOpenAiSettings}><KeyRound size={16} /> Yapay zekâyı bağla</button>
            )}
            <button className="btn" onClick={() => fileRef.current?.click()} disabled={aiBusy}><Upload size={15} /> {view.label} görseli yükle</button>
            <input ref={fileRef} type="file" accept="image/*" hidden
                   onChange={(e) => { if (e.target.files[0]) onUploadView(e.target.files[0]); e.target.value = ''; }} />
            <button className="btn ghost" onClick={onFallback} disabled={aiBusy}>Önden görünümle devam et</button>
          </div>
          {aiBusy && <p className="dir-note">Bu işlem 20–60 saniye sürebilir.</p>}
        </div>
      )}
    </div>
  );
}
