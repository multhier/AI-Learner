// Görsel yüklenmeden de denenebilmesi için kodla çizilmiş örnek karakter ve eşya.
import { makeCanvas } from './spriteEngine.js';

export function demoKnight() {
  const c = makeCanvas(32, 48);
  const g = c.getContext('2d');
  const r = (col, x, y, w, h) => { g.fillStyle = col; g.fillRect(x, y, w, h); };
  // kask
  r('#5b6b8c', 9, 2, 14, 12); r('#8fa3c9', 10, 3, 12, 4); r('#1b1f2e', 12, 8, 10, 3); r('#e94f37', 14, 0, 4, 3);
  // gövde
  r('#3a4a6b', 8, 14, 16, 14); r('#ffb547', 14, 15, 4, 12); r('#8fa3c9', 9, 15, 4, 4); r('#8fa3c9', 19, 15, 4, 4);
  // kollar
  r('#5b6b8c', 4, 15, 4, 11); r('#f2c9a0', 4, 26, 4, 3); r('#5b6b8c', 24, 15, 4, 11); r('#f2c9a0', 24, 26, 4, 3);
  // kılıç
  r('#d8dde8', 28, 10, 2, 18); r('#8a6a3c', 26, 26, 6, 2);
  // kemer
  r('#8a6a3c', 8, 28, 16, 3); r('#ffd23f', 15, 28, 2, 3);
  // bacaklar
  r('#2a3550', 9, 31, 6, 12); r('#2a3550', 17, 31, 6, 12);
  r('#1b1f2e', 8, 43, 8, 4); r('#1b1f2e', 16, 43, 8, 4);
  return c;
}

export function demoPotion() {
  const c = makeCanvas(24, 30);
  const g = c.getContext('2d');
  const r = (col, x, y, w, h) => { g.fillStyle = col; g.fillRect(x, y, w, h); };
  r('#8a6a3c', 9, 0, 6, 4); r('#d8dde8', 10, 4, 4, 5);
  r('#d8dde8', 4, 9, 16, 19); r('#a63dff', 5, 14, 14, 13); r('#d68bff', 7, 15, 4, 6); r('#ffffff', 7, 11, 2, 2);
  return c;
}
