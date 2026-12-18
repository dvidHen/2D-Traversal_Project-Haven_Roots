// Sunny Rooms VFX player (same API as the other dotplays iso kits) for Phaser 3: loads the vfx/ strips listed in the pack JSON ("vfx") and plays them
// with the right anchor, blend and additive glow layer. No dependencies besides Phaser.
//   VFX.preload(scene, man, size, base)  in preload()   (base = path to the pack root, e.g. '../')
//   VFX.create(scene, man)               in create()
//   const fx = VFX.play(scene, 'vfx_kettle_steam', x, y, depth, { scale, sy, angle, flipX, alpha })   (sy = extra vertical scale)
//   fx.setPosition(x, y), fx.setVisible(b), fx.setAngle(deg), fx.destroy()
// One-shot effects destroy themselves when done (fx.onDone(cb) runs after that).
'use strict';
window.VFX = {
  key: null, man: null,
  preload(scene, man, size, base = '../') {
    this.key = '@' + size; this.man = man;
    for (const [n, m] of Object.entries(man.vfx || {})) {
      const f = m.files[this.key];
      if (scene.textures.exists('vfx:' + n)) continue;
      scene.load.spritesheet('vfx:' + n, base + f.strip, { frameWidth: f.frame[0], frameHeight: f.frame[1] });
      if (f.glow) scene.load.spritesheet('vfxg:' + n, base + f.glow, { frameWidth: f.frame[0], frameHeight: f.frame[1] });
    }
  },
  create(scene, man) {
    for (const [n, m] of Object.entries(man.vfx || {})) for (const p of ['vfx:', 'vfxg:']) {
      if (!scene.textures.exists(p + n) || scene.anims.exists(p + n)) continue;
      scene.anims.create({ key: p + n, frames: scene.anims.generateFrameNumbers(p + n), frameRate: m.fps, repeat: m.loop ? -1 : 0 });
    }
  },
  play(scene, n, x, y, depth, o = {}) {
    const m = this.man.vfx[n], f = m.files[this.key], ox = f.anchor[0] / f.frame[0], oy = f.anchor[1] / f.frame[1];
    const mk = (tex, add) => {
      const s = scene.add.sprite(x, y, tex).setOrigin(o.flipX ? 1 - ox : ox, oy).setDepth(depth).setScale(o.scale || 1, (o.scale || 1) * (o.sy || 1));
      if (add) s.setBlendMode(Phaser.BlendModes.ADD);
      if (o.flipX) s.setFlipX(true); if (o.angle) s.setAngle(o.angle); if (o.alpha !== undefined) s.setAlpha(o.alpha);
      s.play({ key: tex, startFrame: m.loop && o.random !== false ? Math.floor(Math.random() * m.frames) : 0 });
      return s;
    };
    const parts = [mk('vfx:' + n, m.blend === 'add')];
    if (f.glow) parts.push(mk('vfxg:' + n, true).setDepth(depth + .001));
    let done = null;
    const h = {
      parts,
      setPosition(x2, y2) { parts.forEach(p => p.setPosition(x2, y2)); return h; },
      setVisible(v) { parts.forEach(p => p.setVisible(v)); return h; },
      setAngle(a) { parts.forEach(p => p.setAngle(a)); return h; },
      setDepth(d) { parts.forEach((p, i) => p.setDepth(d + i * .001)); return h; },
      stop() { parts.forEach(p => p.active && p.destroy()); done = null; },
      destroy() { parts.forEach(p => p.active && p.destroy()); if (done) { const c = done; done = null; c(); } },
      onDone(cb) { done = cb; return h; },
    };
    if (!m.loop && !o.keep) parts[0].once('animationcomplete', () => h.destroy());
    return h;
  },
};
