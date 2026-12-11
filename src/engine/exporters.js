import { GIFEncoder, quantize, applyPalette } from 'gifenc';

export function downloadBlob(blob, name) {
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = name;
  document.body.appendChild(a);
  a.click();
  setTimeout(() => { a.remove(); URL.revokeObjectURL(url); }, 4000);
}

export function canvasToBlob(canvas, format = 'png', quality = 90) {
  const type = format === 'webp' ? 'image/webp' : 'image/png';
  return new Promise((res) => canvas.toBlob(res, type, quality / 100));
}

/** Bir animasyonun karelerinden şeffaf arka planlı animasyonlu GIF üretir. */
export function framesToGif(frames, fps = 12) {
  const gif = GIFEncoder();
  const delay = Math.round(1000 / fps);
  for (const f of frames) {
    const { width: w, height: h } = f.canvas;
    const { data } = f.canvas.getContext('2d').getImageData(0, 0, w, h);
    const palette = quantize(data, 256, { format: 'rgba4444', oneBitAlpha: true });
    const index = applyPalette(data, palette, 'rgba4444');
    let transparentIndex = palette.findIndex((c) => c[3] === 0);
    gif.writeFrame(index, w, h, {
      palette,
      delay,
      transparent: transparentIndex >= 0,
      transparentIndex: Math.max(0, transparentIndex),
      dispose: 2,
    });
  }
  gif.finish();
  return new Blob([gif.bytes()], { type: 'image/gif' });
}
