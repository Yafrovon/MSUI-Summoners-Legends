// Local, offline film studies. Coordinates in a 1280 x 720 stage space.
const { createCanvas, loadImage } = require('@napi-rs/canvas');
const fs = require('node:fs'),
  { spawn } = require('node:child_process'),
  { once } = require('node:events');
const folder = '_work/review/kept/Ink/',
  media = '_work/war-media/muster-';
const [id, mode = 'film', times] = process.argv.slice(2);
const [name, offset] = { sea: ['Southshore', 0.45], sun: ['Two-Notes', 66.45] }[id];
const K = mode === 'sheet' ? 0.5 : 1.5,
  W = 1280 * K,
  H = 720 * K,
  fps = 24;
const canvas = createCanvas(W, H),
  c = canvas.getContext('2d'),
  art = {};
const { sin, cos, PI, floor, min, max } = Math,
  tau = 2 * PI;
function rand(i) {
  let a = sin(i * 31.733 + 13.71) * 45993.321;
  return a - floor(a);
}
const mod = (v, n) => ((v % n) + n) % n,
  clamp = (x) => min(1, max(0, x));
function ease(a, b, x) {
  let u = clamp((x - a) / (b - a));
  return u * u * (3 - 2 * u);
}
function put(x, y, s = 1, r = 0, h = s) {
  c.save();
  c.translate(x, y);
  c.rotate(r);
  c.scale(s, h);
}
function end() {
  c.restore();
}
function alpha(v) {
  c.globalAlpha = clamp(v);
}
function rect(f, x = 0, y = 0, w = 1280, h = 720) {
  c.fillStyle = f;
  c.fillRect(x, y, w, h);
}
function oval(f, x, y, a, b = a, r = 0) {
  c.beginPath();
  c.ellipse(x, y, a, b, r, 0, tau);
  c.fillStyle = f;
  c.fill();
}
function poly(f, ...v) {
  c.beginPath();
  c.moveTo(v[0], v[1]);
  for (let i = 2; i < v.length; i += 2) c.lineTo(v[i], v[i + 1]);
  c.fillStyle = f;
  c.fill();
}
function grad(y, h, ...cols) {
  let a = c.createLinearGradient(0, y, 0, h);
  cols.forEach((v, i) => a.addColorStop(i / (cols.length - 1), v));
  return a;
}
function glow(x, y, r, col) {
  let g = c.createRadialGradient(x, y, 0, x, y, r);
  g.addColorStop(0, col);
  g.addColorStop(1, col.slice(0, 7) + '00');
  rect(g, x - r, y - r, 2 * r, 2 * r);
}
function star(x, y, r, f = '#fffbd6') {
  poly(
    f,
    x - r,
    y,
    x - r * 0.12,
    y - r * 0.14,
    x,
    y - r * 1.6,
    x + r * 0.12,
    y - r * 0.14,
    x + r,
    y,
    x + r * 0.12,
    y + r * 0.14,
    x,
    y + r * 1.6,
    x - r * 0.12,
    y + r * 0.14,
  );
}
function motes(t, n, f, dx = 44, dy = -36) {
  for (let i = 0; i < n; i++) {
    let x = mod(rand(i) * 1400 + t * dx * (0.5 + rand(i + 9)) + 24 * sin(i + t), 1400) - 60;
    let y = mod(rand(62 + i) * 800 + t * dy * (1 + rand(i + 5)), 800) - 40;
    oval(f, x, y, 0.7 + rand(i + 33) * 3, 1 + rand(i + 67), i + t);
    if (i % 11 === 0) star(x, y, 3 + 3 * sin(t * 4 + i));
  }
}
const draw = require('./ink.cjs')({
  id,
  c,
  art,
  put,
  end,
  rect,
  oval,
  grad,
  glow,
  star,
  alpha,
  rand,
  mod,
  ease,
  clamp,
  motes,
});
function frame(t) {
  c.save();
  c.scale(K, K);
  c.lineJoin = 'round';
  c.lineCap = 'round';
  draw(t);

  c.globalCompositeOperation = 'source-over';
  alpha(1);
  let shade = c.createRadialGradient(640, 326, 300, 640, 326, 790);
  shade.addColorStop(0, '#18143500');
  shade.addColorStop(1, '#170d3859');
  rect(shade);
  alpha(1 - ease(0, 0.38, t) * ease(30, 29.56, t));
  rect('#110f21');
  c.restore();
}
async function main() {
  fs.mkdirSync(folder, { recursive: true });
  for (let key of draw.images) art[key] = await loadImage(folder + 'art/' + key + '.png');
  if (mode === 'still') {
    frame(+times);
    fs.writeFileSync(folder + name + '-' + times + '.jpg', canvas.toBuffer('image/jpeg', 94));
    return;
  }
  if (mode === 'sheet') {
    let ts = times.split(',').map(Number),
      out = createCanvas(3 * 416, Math.ceil(ts.length / 3) * 234),
      ctx = out.getContext('2d');
    ts.forEach((t, i) => {
      frame(t);
      ctx.drawImage(canvas, (i % 3) * 416, floor(i / 3) * 234, 416, 234);
    });
    fs.writeFileSync(folder + name + '-board.jpg', out.toBuffer('image/jpeg', 92));
    return;
  }
  const memory = fs.readFileSync('godot/scripts/OpeningFilm.cs', 'utf8').split('],[')[0];
  const lines = [...memory.matchAll(/new\(([\d.]+)f,([\d.]+)f,"([^"]*)","([^"]*)"\)/g)];
  function stamp(s) {
    return new Date(Math.round(s * 1000)).toISOString().slice(11, 23).replace('.', ',');
  }
  let events = lines.filter(([, a, b]) => a >= offset && a < offset + 30 && b < offset + 30.1);
  events.sort((a, b) => a[1] - b[1]);
  const subs = events
    .map(([, a, b, who, line], i) =>
      [i + 1, stamp(a - offset) + ' --> ' + stamp(b - offset), (who ? who + '  ·  ' : '') + line, ''].join(
        '\n',
      ),
    )
    .join('\n');
  const dest = folder + name;
  fs.writeFileSync(dest + '.srt', subs);
  const inputs = ['voice', 'score', 'foley'].flatMap((bus) => [
    '-ss',
    String(offset),
    '-t',
    '30',
    '-i',
    media + 'memory-' + bus + '.wav',
  ]);
  const ff = spawn(
    process.env.FFMPEG || 'ffmpeg',
    [
      '-hide_banner',
      '-loglevel',
      'error',
      '-y',
      '-f',
      'rawvideo',
      '-pixel_format',
      'rgba',
      '-video_size',
      W + 'x' + H,
      '-framerate',
      '24',
      '-i',
      'pipe:0',
      ...inputs,
      '-i',
      dest + '.srt',
      '-filter_complex',
      '[1:a][2:a][3:a]amix=inputs=3:normalize=0,afade=in:d=0.14,afade=out:st=29.7:d=0.3[a]',
      '-map',
      '0:v',
      '-map',
      '[a]',
      '-map',
      '4:s',
      '-c:s',
      'mov_text',
      '-metadata:s:s:0',
      'language=eng',
      '-disposition:s:0',
      '0',
      '-c:v',
      'libx264',
      '-preset',
      'veryfast',
      '-crf',
      '16',
      '-pix_fmt',
      'yuv420p',
      '-threads',
      '8',
      '-c:a',
      'aac',
      '-b:a',
      '224k',
      '-movflags',
      '+faststart',
      dest + '.mp4',
    ],
    { stdio: ['pipe', 'ignore', 'inherit'] },
  );
  const exit = once(ff, 'close');
  for (let n = 0; n < 30 * fps; n++) {
    frame(n / fps);
    if (!ff.stdin.write(Buffer.from(canvas.data()))) await once(ff.stdin, 'drain');
    if (n % 120 === 0) console.log(name, n / fps);
  }
  ff.stdin.end();
  if ((await exit)[0]) throw Error('Encoder failed');
}
main().catch((e) => {
  console.error(e);
  process.exitCode = 1;
});
