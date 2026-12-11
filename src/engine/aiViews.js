// Karakterin başka açıdan görünümünü (yan profil, arka, 3/4) bir görüntü üretim
// yapay zekâsıyla oluşturur. OpenAI uyumlu /images/edits uç noktasını kullanır;
// adres, model ve anahtar kullanıcı ayarlarından gelir.

export const VIEWS = {
  front:   { label: 'Ön',            hint: 'Kameraya bakıyor (yüklenen görsel)', arrow: '↓' },
  side:    { label: 'Yan profil',    hint: 'Sağa bakıyor; sola için aynalanır', arrow: '→' },
  back:    { label: 'Arka',          hint: 'Kameraya sırtı dönük', arrow: '↑' },
  front34: { label: 'Ön çapraz',     hint: '3/4 önden, sağa dönük', arrow: '↘' },
  back34:  { label: 'Arka çapraz',   hint: '3/4 arkadan, sağa dönük', arrow: '↗' },
};

const VIEW_PROMPTS = {
  side: 'a strict side profile view, the whole body turned 90 degrees so the character faces to the RIGHT of the image',
  back: 'a back view, the character seen from directly behind, facing away from the camera',
  front34: 'a three-quarter front view, the body turned about 45 degrees toward the RIGHT of the image',
  back34: 'a three-quarter back view, seen from behind and turned about 45 degrees toward the RIGHT of the image',
  front: 'a front view facing the camera',
};

export function buildViewPrompt(view) {
  return [
    `Redraw this exact same character as ${VIEW_PROMPTS[view]}.`,
    'Neutral relaxed standing pose with both arms down along the body and legs slightly apart, ready to run (not a T-pose).',
    'Keep the identical face, hair, outfit, armor, cape, colors, proportions and art style.',
    'Full body visible from head to feet, centered, orthographic game character turnaround style.',
    'Plain transparent background, no ground shadow, no text, no extra objects.',
  ].join(' ');
}

export const DEFAULT_AI = { baseUrl: 'https://api.openai.com/v1', apiKey: '', model: 'gpt-image-1' };

export function loadAiSettings() {
  try {
    return { ...DEFAULT_AI, ...JSON.parse(localStorage.getItem('spritelab.ai') || '{}') };
  } catch {
    return { ...DEFAULT_AI };
  }
}

export function saveAiSettings(cfg) {
  localStorage.setItem('spritelab.ai', JSON.stringify(cfg));
}

function toPngBlob(img) {
  const c = document.createElement('canvas');
  c.width = img.width;
  c.height = img.height;
  c.getContext('2d').drawImage(img, 0, 0);
  return new Promise((res) => c.toBlob(res, 'image/png'));
}

/**
 * @param {{baseUrl:string, apiKey:string, model:string}} cfg
 * @param {HTMLImageElement|HTMLCanvasElement} sourceImg  Karakterin ön görseli
 * @param {keyof VIEWS} view
 * @returns {Promise<string>} data URL (PNG)
 */
export async function generateView(cfg, sourceImg, view, { signal } = {}) {
  if (!cfg.apiKey) throw new Error('Yapay zekâ ayarlarında API anahtarı yok.');
  const fd = new FormData();
  fd.append('model', cfg.model || DEFAULT_AI.model);
  fd.append('image', await toPngBlob(sourceImg), 'character.png');
  fd.append('prompt', buildViewPrompt(view));
  fd.append('size', '1024x1536');
  fd.append('background', 'transparent');
  fd.append('n', '1');

  const url = `${(cfg.baseUrl || DEFAULT_AI.baseUrl).replace(/\/+$/, '')}/images/edits`;
  let res;
  try {
    res = await fetch(url, { method: 'POST', headers: { Authorization: `Bearer ${cfg.apiKey}` }, body: fd, signal });
  } catch (e) {
    if (e.name === 'AbortError') throw e;
    throw new Error(`Servise ulaşılamadı (${url}). Adresi ve internet bağlantısını kontrol et.`);
  }
  let body = null;
  try { body = await res.json(); } catch { /* boş gövde */ }
  if (!res.ok) {
    const msg = body?.error?.message || `HTTP ${res.status}`;
    if (res.status === 401) throw new Error(`API anahtarı reddedildi: ${msg}`);
    throw new Error(`Görünüm oluşturulamadı: ${msg}`);
  }
  const item = body?.data?.[0];
  if (item?.b64_json) return `data:image/png;base64,${item.b64_json}`;
  if (item?.url) return item.url;
  throw new Error('Servis yanıtında görsel yok.');
}
