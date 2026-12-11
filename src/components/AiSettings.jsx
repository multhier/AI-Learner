import { useState } from 'react';
import { X } from 'lucide-react';
import { DEFAULT_AI } from '../engine/aiViews.js';

export default function AiSettings({ value, onSave, onClose }) {
  const [cfg, setCfg] = useState(value);
  const set = (k) => (e) => setCfg({ ...cfg, [k]: e.target.value });

  return (
    <div className="modal-back" onMouseDown={(e) => e.target === e.currentTarget && onClose()}>
      <form className="modal" role="dialog" aria-labelledby="ai-title"
            onSubmit={(e) => { e.preventDefault(); onSave(cfg); }}>
        <div className="dir-head">
          <h2 id="ai-title">Yapay zekâ bağlantısı</h2>
          <button type="button" className="icon-btn sm" onClick={onClose} aria-label="Kapat"><X size={14} /></button>
        </div>
        <p className="muted small">
          Karakterin yan, arka ve çapraz görünümlerini çizmek için kullanılır. OpenAI uyumlu bir
          görüntü düzenleme servisi gerekir (<code>/images/edits</code>). Görünüm oluşturduğunda karakter
          görseli bu servise gönderilir; anahtar yalnızca bu tarayıcıda saklanır.
        </p>
        <label className="field">
          <span className="label">Servis adresi</span>
          <input value={cfg.baseUrl} onChange={set('baseUrl')} placeholder={DEFAULT_AI.baseUrl} />
        </label>
        <label className="field">
          <span className="label">Model</span>
          <input value={cfg.model} onChange={set('model')} placeholder={DEFAULT_AI.model} />
        </label>
        <label className="field">
          <span className="label">API anahtarı</span>
          <input type="password" value={cfg.apiKey} onChange={set('apiKey')} placeholder="sk-…" autoComplete="off" />
        </label>
        <div className="modal-actions">
          <button type="button" className="btn ghost" onClick={onClose}>Vazgeç</button>
          <button type="submit" className="btn primary">Kaydet</button>
        </div>
      </form>
    </div>
  );
}
