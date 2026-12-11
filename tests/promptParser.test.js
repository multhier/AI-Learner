import { describe, it, expect } from 'vitest';
import { parsePrompt, setPromptParam, setPromptAnimation, findAnimations } from '../src/engine/promptParser.js';

describe('parsePrompt', () => {
  it('reads an English prompt', () => {
    const { settings: s } = parsePrompt('run 8 frames 64x48 quality 85 12 fps scale 2 pixel cols 4 padding 2 left');
    expect(s.animations).toEqual(['run']);
    expect(s.frames).toBe(8);
    expect([s.frameWidth, s.frameHeight]).toEqual([64, 48]);
    expect(s.quality).toBe(85);
    expect(s.fps).toBe(12);
    expect(s.scale).toBe(2);
    expect(s.pixelArt).toBe(true);
    expect(s.columns).toBe(4);
    expect(s.padding).toBe(2);
    expect(s.direction).toBe('left');
  });

  it('reads a Turkish prompt', () => {
    const { settings: s } = parsePrompt('koşan karakter 6 kare 128x128 kalite yüksek gölgesiz sola');
    expect(s.animations).toEqual(['run']);
    expect(s.frames).toBe(6);
    expect(s.quality).toBe(90);
    expect(s.shadow).toBe(false);
    expect(s.direction).toBe('left');
  });

  it('collects several animations in order', () => {
    expect(findAnimations('idle walk ve saldırı')).toEqual(['idle', 'walk', 'attack']);
  });

  it('keeps defaults for an empty prompt', () => {
    const { settings: s, tags } = parsePrompt('');
    expect(s.animations).toEqual(['run']);
    expect(tags).toEqual([]);
  });

  it('accepts width/height words and percent quality', () => {
    const { settings: s } = parsePrompt('walk genişlik 96 yükseklik 64 %70');
    expect([s.frameWidth, s.frameHeight, s.quality]).toEqual([96, 64, 70]);
  });

  it('clamps extreme values', () => {
    const { settings: s } = parsePrompt('run 500 frames 5000x2 quality 300');
    expect(s.frames).toBe(64);
    expect(s.frameWidth).toBe(1024);
    expect(s.frameHeight).toBe(8);
    expect(s.quality).toBe(100);
  });
});

describe('prompt editing', () => {
  it('replaces an existing parameter', () => {
    expect(setPromptParam('run 8 frames 64x64', 'frames', 12)).toBe('run 12 frames 64x64');
    expect(setPromptParam('run 8 frames 64x64', 'size', { w: 32, h: 32 })).toBe('run 8 frames 32x32');
  });
  it('appends a missing parameter', () => {
    expect(setPromptParam('run', 'quality', 70)).toBe('run quality 70');
  });
  it('swaps the animation word', () => {
    expect(setPromptAnimation('koş 8 frames 64x64', 'jump')).toBe('jump 8 frames 64x64');
  });
});

import { findDirection, setPromptDirection } from '../src/engine/promptParser.js';

describe('directions', () => {
  it('finds the 8 directions in English and Turkish', () => {
    expect(findDirection('run right')).toBe('right');
    expect(findDirection('koş sola')).toBe('left');
    expect(findDirection('run up-right')).toBe('up-right');
    expect(findDirection('koş sağ yukarı')).toBe('up-right');
    expect(findDirection('koş aşağı sol')).toBe('down-left');
    expect(findDirection('run down')).toBe('down');
    expect(findDirection('yürü yukarı')).toBe('up');
    expect(findDirection('run 8 frames')).toBe(null);
  });
  it('does not confuse other words', () => {
    expect(findDirection('arka planı koru run')).toBe(null);
    expect(findDirection('upload')).toBe(null);
  });
  it('replaces the direction in the prompt', () => {
    expect(setPromptDirection('run right 8 frames', 'down-left')).toBe('run 8 frames down-left');
    expect(setPromptDirection('koş sağ yukarı 64x64', 'left')).toBe('koş 64x64 left');
    expect(setPromptDirection('run left', null)).toBe('run');
  });
  it('leaves direction empty when not given', () => {
    expect(parsePrompt('run').settings.direction).toBe(null);
  });
});
