// Exposure sheet for The Open Hand. Camera coordinates and face marks are
// relative to the original drawings, independent of export resolution.
module.exports = ({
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
}) => {
  const { sin, cos, PI, abs, pow, floor } = Math;
  const ink = '#190f20';
  function panel(key, i, z = 1, x = 0.5, y = 0.5, act = null) {
    const a = art[key],
      w = a.width / 2,
      h = a.height / 2,
      ox = (i % 2) * w,
      oy = floor(i / 2) * h;
    z *= 1.026;
    put(-1280 * x * (z - 1), -720 * y * (z - 1), (1280 * z) / w, 0, (720 * z) / h);
    c.drawImage(a, ox, oy, w, h, 0, 0, w, h);
    if (act) {
      c.scale(w / 836, h / 470);
      act();
    }
    end();
  }
  // Hand-drawn eyelids, catchlights and strands overlay the held poses.
  function blink(t, at, x, y, w, h, r, shade = '#b8674b') {
    const u = 1 - abs(t - at) * 9;
    if (u <= 0) return;
    put(x, y, 1, r);
    w *= 1.12;
    h *= 1.29;
    let v = ease(0, 0.7, u);
    c.beginPath();
    c.moveTo(-w, -4);
    c.quadraticCurveTo(0, -h * 2.19, w, 0);
    c.quadraticCurveTo(w * 0.23, h * (3.4 * v - 1.34), -w, -4);
    c.fillStyle = grad(-h, h, '#623035', shade);
    c.fill();
    c.beginPath();
    c.moveTo(-w - 4, -4);
    c.quadraticCurveTo(w * 0.23, h * (3.4 * v - 1.34), w + 1, 0);
    c.strokeStyle = ink;
    c.lineWidth = w * 0.12;
    c.stroke();
    end();
  }
  function hair(t, x, y, len, color, sign = 1) {
    put(x, y, sign, 0, 1);
    for (let i = 0; i < 7; i++) {
      let y0 = i * 6,
        u = len * rand(i) * 0.6 + len * 0.55;
      c.beginPath();
      c.moveTo(0, y0);
      c.bezierCurveTo(
        -70,
        y0 + 45 * sin(t * 3.2 + i * 0.26),
        -u * 0.61,
        71 * cos(3 * t + i * 0.43),
        -u,
        y0 - 64 + 54 * sin(4 * t + i * 0.49),
      );
      c.lineWidth = i % 3 === 1 ? 1.5 : 0.72;
      c.strokeStyle = color;
      c.stroke();
    }
    end();
  }
  // Align each drawing to the breast rather than the top of the wing.
  function gull(t, x, y, w, phase = 0, dir = 1, magic = false) {
    const cells = [
      [193, 336, 310],
      [625, 335, 310],
      [1060, 335, 310],
      [232, 604, 310],
      [628, 590, 334],
      [1057, 586, 333],
      [214, 943, 339],
      [627, 952, 341],
      [1048, 959, 336],
    ];
    const f = [0, 0, 1, 2, 3, 4, 5, 6, 7, 8, 3, 2, 1][floor(mod(t * 15 + phase, 13))];
    const [mx, my, bw] = cells[f],
      a = art.wings;
    const sx = (f % 3) * 416,
      sy = floor(f / 3) * 416;
    const x0 = x + (((sx - mx) * w) / bw) * dir,
      y0 = y + ((sy - my) * w) / bw;
    if (magic) {
      glow(x, y, w * 0.9, '#ffab13c2');
      glow(x, y, w * 0.58, '#fff39fe7');
    }
    put(x0, y0, (w / bw) * dir, 0, w / bw);
    if (magic) {
      c.globalCompositeOperation = 'lighter';
      alpha(0.92);
    }
    c.drawImage(a, sx, sy, 416, 416, 0, 0, 416, 416);
    end();
  }
  function flock(t, n, travel = 1) {
    for (let i = 0; i < n; i++) {
      let k = pow(i / n, 3),
        u = mod(rand(i) * 2240 + (280 + 510 * k) * t, 2240) - 480;
      let x = travel === 1 ? u : 1280 - u;
      gull(
        t * (0.93 + 0.22 * rand(i + 3)),
        x,
        34 + rand(i + 62) * 294 + sin(1.7 * t + i) * 63 + k * 148,
        41 + 178 * k,
        i * 13.47,
        travel,
      );
    }
  }
  function foam(t, x, y, w, h, dx) {
    for (let i = 0; i < 205; i++) {
      const u = mod(rand(i + 9) + t * (0.65 + rand(i) * 1.4), 1),
        k = rand(i + 2);
      const px = x + w * (rand(5 + i) - 0.5) + u * dx,
        py = y - 4 * u * (1 - u) * k * h + 76 * u;
      const s = 0.52 + rand(i + 4) ** 3 * 4.1;
      oval(i % 3 ? '#fffceaee' : '#92effbcd', px, py, s, s * (1.25 + abs(2 * u - 1) * 0.89), -atan(dx, h, u));
    }
  }
  function atan(dx, h, u) {
    return Math.atan2(dx, 4 * (2 * u - 1) * h + 76);
  }
  function sparks(t, x, y, r) {
    glow(x, y, r * (0.75 + 0.13 * sin(t * 9)), '#ffbe2366');
    for (let j = 0; j < 88; j++) {
      const v = mod(t * 0.7 + j * 0.121, 1),
        a = 9 * j + t,
        d = r * v;
      star(x + d * cos(a), y + d * sin(a) - v * 56, (j % 9 ? 3 : 8) * sin(v * PI));
    }
  }
  function breeze(t) {
    for (let i = 0; i < 42; i++) {
      let k = rand(i + 3);
      let x = mod(rand(i) * 1650 - t * (162 + k * 298), 1650) - 138;
      let y = rand(i + 55) * 784 + 74 * sin(t * 2 + i);
      oval(
        i % 3 ? '#ffdb4dcc' : '#fff8c6d0',
        x,
        y,
        (3 + 11 * k * k) * abs(sin(t * 4 + i)),
        2 + k * 2,
        t * 2 + i,
      );
    }
  }
  function sea(t) {
    if (t < 1.82) {
      panel('land', 0, 1 + 0.105 * t, 0.67, 0.64);
      flock(t, 7);
      gull(t, -240 + 847 * t, 450 - 120 * t, 393);
    } else if (t < 4.35) {
      panel('A1', 0, 1.02 + 0.18 * ease(1.82, 4.35, t), 0.58, 0.43, () => {
        blink(t, 3.34, 392, 118, 24, 10, 0.26);
        star(594, 264, 3 + 3 * cos(t * 6));
        star(485, 335, 4 + 3 * sin(t * 6));
      });
      sparks(t, 756, 502, 140 * ease(3.05, 4.27, t));
    } else if (t < 7.75) {
      panel('A1', 1, 1.36 - 0.34 * ease(4.25, 6.81, t), 0.29, 0.4, () => {
        sparks(t, 153, 185, 240);
        hair(t, 644, 90, 135, '#ffebc7ce', -1);
      });
      for (let j = 0; j < 14; j++) {
        let u = t - 4.23 - j * 0.158;
        if (u > 0)
          gull(t, 248 + u * (410 + rand(j) * 374), 295 - u * 185 + sin(j) * 96, 28 + u * 63, j * 4.67);
      }
      gull(t, -260 + 1140 * (t - 6.42), 452 - 170 * (t - 6.42), 520);
    } else if (t < 10.82) {
      panel('A1', 2, 1.24 - 0.22 * ease(7.75, 10.82, t), 0.43, 0.29, () => {
        blink(t, 9.22, 530, 121, 19, 8, -0.25);
        star(284, 145, 4 + 3 * cos(t * 9));
        star(427, 137, 1.5 + sin(t * 6));
        for (let i = 0; i < 3; i++) {
          let s = mod(t * 1.25 + 0.32 * i, 1);
          oval('#ffffffbe', 298 + s * 6, 201 + 226 * s * s, 1.2, 3);
        }
      });
      gull(t, 1790 - 1550 * (t - 10.04), 212 + 377 * (t - 10.04), 613, 6, -1);
    } else if (t < 12.47) {
      panel('A1', 3, 1 + 0.28 * ease(10.82, 11.26, t) + 0.06 * (t - 11), 0.79, 0.28, () => {
        hair(t, 338, 146, 212, '#fff6dfbf');
        blink(t, 10.94, 552, 112, 36, 19, 0.26);
        blink(t, 10.94, 677, 146, 24, 16, 0.49);
      });
    } else if (t < 15.35) {
      let u = t - 12.47;
      panel('A2', 0, 1.16 + 0.09 * cos(3 * u), 0.54, 0.49 + 0.32 * sin(4 * u), () => {
        hair(t, 519, 199, 128, '#ea673fc9', -1);
        blink(t, 13.92, 456, 166, 14, 8, -0.24);
      });
      foam(t, 202, 631, 624, 228 + 109 * sin(t * 6), 118);
      foam(t, 954, 719, 793, 186, -75);
    } else if (t < 18.42) {
      panel('A2', 1, 1.51 - 0.48 * ease(15.35, 16.42, t), 0.27, 0.22, () => {
        hair(t, 145, 92, 126, '#fff3daca');
        blink(t, 16.95, 309, 102, 16, 8, 0.46);
      });
      for (let j = 0; j < 5; j++)
        gull(t, (t - 17.15) * 1210 - j * 287, 443 + 67 * cos(j) - 124 * (t - 17.15), 126 + 74 * j, j);
    } else if (t < 22.18) {
      rescue(t);
    } else if (t < 23.48) {
      const grip = t >= 22.94;
      panel('grab', grip ? 1 : 0, 1.02 + 0.17 * ease(22.18, 23, t) + 0.055 * ease(23.21, 22.94, t), 0.5, 0.5);
      foam(t, 421, 745, 912, 221, 154);
    } else if (t < 24.32) {
      let u = t - 23.48;
      panel('A2', 2, 1.19 - 0.17 * ease(0, 0.84, u), 0.45, 0.92 - 0.74 * ease(0, 0.84, u));
      foam(t, 442, 744, 941, 180 + 80 * sin(t * 4), -145);
    } else if (t < 26.85) {
      const j = t < 25.37 ? 2 : 3;
      panel('grab', j, 1.05 + 0.062 * (t - 24.32), 0.48, 0.52 + 0.14 * sin(t * 4));
      if (j === 2) foam(t, 374, 735, 933, 170, -195);
    } else {
      panel('A2', 3, 1.01 + 0.24 * ease(26.85, 30, t), 0.464, 0.32, () => {
        blink(t, 27.74, 298, 172, 19, 9, -0.13);
        hair(t, 121, 233, 104, '#fc943e8e');
        star(309, 235, 2 + 2 * cos(t * 4));
      });
      motes(t, 42, '#fff7ca99', -54, 23);
    }
  }
  function rescue(t) {
    const u = t - 18.42;
    const ocean = () => panel('land', 1, 1.21 + 0.14 * u, 0.03 + 0.065 * u, 0.67 + 0.037 * sin(t * 4));
    ocean();
    const x = -180 + 243 * u,
      y = 508 + 19 * sin(4.2 * u);
    // Uneven spacing in the source sheet. Clip along the projecting blades.
    const pose = [0, 0, 1, 1, 2, 2, 3, 3, 0][floor(mod(u * 8, 9))];
    const origin = [296, 621, 976, 1290][pose];
    const clips = [
      'M0 0 H1199 V318 H745 L581 300 H0Z',
      'M0 316 H678 L700 330 H1199 V641 H742 L736 727 H669 V657 H439 V728 H345 V640 H0Z',
      'M0 650 H345 V732 H442 V654 H664 V732 H745 V662 H1199 V978 H603 V1005 H475 V980 H274 V1006 H0Z',
      'M0 1015 H285 L322 983 H460 L483 1015 H594 L631 980 H780 V1012 H1199 V1312 H0Z',
    ];
    put(x, y, 0.66 + 0.05 * u, 0.059 * sin(4.2 * u + 0.5));
    oval('#11344ca6', 0, 8, 492, 22);
    c.translate(-598, -origin);
    c.clip(new (require('@napi-rs/canvas').Path2D)(clips[pose]));
    c.drawImage(art.boat, 0, 0);
    end();
    // The nearest crest occludes the keel and oar tips.
    c.save();
    c.beginPath();
    c.moveTo(0, 760);
    for (let i = 0; i <= 1280; i += 5) {
      const crest = y - 17 + 10 * sin(i * 0.021 + 4 * t) + 4 * cos(i * 0.082 + 6 * t) + 4 * rand(i);
      c.lineTo(i, crest);
    }
    c.lineTo(1280, 760);
    c.clip();
    ocean();
    c.restore();
    foam(t, x + 323 + u * 23, y + 4, 112, 89, -195);
    foam(t, x - 78, y + 14, 713, 41, -167);
    for (let i = 0; i < 11; i++) {
      gull(t, -107 - 124 * i + u * (598 + 12 * i), 174 + 97 * sin(i + u * 1.7), 74 + 8 * i, i);
    }
    gull(t, -355 + 679 * u, 238 + 91 * sin(2.7 * u), 388, 1);
  }
  function runner(t, key, x, y, s) {
    const f = floor(mod(t * 12, 8)),
      a = art[key],
      w = a.width / 4,
      h = a.height / 2;
    let jump = [6, 0, 0, 17, 6, 0, 0, 17][f];
    put(x, y, s);
    oval('#3e253e64', -15, 0, 147 - jump, 15);
    c.drawImage(a, w * (f % 4), floor(f / 4) * h, w, h, -228, -433 - jump, w, h);
    end();
  }
  function meadow(t) {
    const u = t - 9.58;
    const pan = 0.09 + 0.775 * clamp(u / 3.56);
    panel('land', 2, 1.41, pan, 0.79);
    let x = -280 + 413 * u,
      y = 567;
    runner(u, 'runN', x + 362, y, 0.61);
    runner(u + 0.21, 'runM', x, y + 20, 0.68);
    breeze(t);
  }
  function echo(t, start, x, y, dir) {
    for (let i = 0; i < 2; i++) {
      const a = t - start - 0.63 * i;
      if (a < 0 || a > 1.34) continue;
      for (let j = 0; j < 38; j++) {
        let u = a - j * 0.009;
        if (u < 0) continue;
        let px = x + dir * u * 582,
          py = y - u * 126 + sin(7 * u + i * 2) * 29;
        put(px, py);
        alpha((1 - j / 38) * sin(a * 2.34));
        star(0, 0, j === 0 ? 11 : rand(j) * 3);
        if (j === 0) glow(0, 0, 48, '#ffec5680');
        end();
      }
    }
  }
  function sun(t) {
    if (t < 2.34) {
      panel('B1', 0, 1.04 + 0.12 * t, 0.56, 0.59, () => {
        sparks(t, 476, 333, 69);
        glow(399, 28, 119 + 11 * sin(t * 8), '#ffa82a70');
      });
    } else if (t < 3.59) {
      panel('B1', 2, 1.02 + 0.12 * ease(2.34, 3.59, t), 0.69, 0.5, () => {
        blink(t, 3.04, 550, 130, 22, 8, 0.52);
        glow(765, 357, 197 + 23 * sin(t * 9), '#ffaf3080');
      });
    } else if (t < 4.99) {
      panel('B1', 1, 1 + 0.11 * (t - 3.59), 0.5, 0.34, () => {
        blink(t, 4.32, 361, 124, 40, 15, 0.08, '#ae5534');
        blink(t, 4.32, 552, 116, 44, 16, -0.11, '#ae5534');
        glow(442, 453, 373 + 61 * sin(10 * t), '#ffbd4666');
      });
    } else if (t < 6.76) {
      let j = t < 5.52 ? 0 : t < 5.94 ? 1 : t < 6.18 ? 2 : 3;
      panel('hands', j, 1.1 - 0.05 * (t - 5), 0.53, 0.48, () => {
        sparks(t, 471, 215, 48 + 154 * ease(5.49, 6.2, t));
      });
      if (j === 3) {
        let u = t - 6.18;
        gull(t, 813 + 1115 * u, 299 - u * 571, 200 + 132 * u, 2, 1, true);
      }
    } else if (t < 8) {
      panel('B1', 3, 1.15 - 0.11 * (t - 6.76), 0.31, 0.23);
      sparks(t, 889, 237, 221);
    } else if (t < 9.58) {
      let u = t - 8;
      panel('land', 3, 1.08 + 0.51 * u, 0.64, 0.25);
      let x = 340 + 546 * u,
        y = 642 - 349 * u;
      gull(t, x, y, 221 - 110 * u, 2, 1, true);
      sparks(t, x - 35, y + 15, 114);
      put(0, 0);
      alpha(ease(9.33, 9.58, t));
      rect('#fff6da');
      end();
    } else if (t < 13.12) {
      meadow(t);
      put(0, 0);
      alpha(ease(9.84, 9.58, t));
      rect('#fff6da');
      end();
    } else if (t < 15.29) {
      panel('B2', 0, 1.04 + 0.19 * ease(13.12, 15.3, t), 0.61, 0.24, () => {
        hair(t, 356, 143, 177, '#f88b319f');
        blink(t, 14.15, 480, 94, 21, 7, -0.24);
        blink(t, 14.15, 527, 85, 11, 6, -0.2);
      });
      breeze(t);
    } else if (t < 17.72) {
      let u = t - 15.29;
      panel('land', 0, 1.48 - 0.16 * u, 0.67, 0.35);
      flock(t, 19);
      gull(t, -300 + 804 * u, 421 - 108 * u, 340);
    } else if (t < 19.84) {
      panel('B2', 2, 1 + 0.14 * (t - 17.72), 0.57, 0.2);
      breeze(t);
    } else if (t < 22.29) {
      panel('B2', 1, 1.27 - 0.11 * (t - 19.84), 0.61, 0.43, () => {
        hair(t, 704, 162, 126, '#ea6638b5', -1);
        blink(t, 21.35, 529, 90, 22, 8, -0.2);
      });
      breeze(t);
      echo(t, 20.08, 696, 298, -1);
    } else if (t < 23.88) {
      panel('speak', 0, 1.04 + 0.14 * ease(22.29, 23.88, t), 0.53, 0.36);
      breeze(t);
    } else if (t < 24.76) {
      panel('speak', 1, 1.12 + 0.065 * (t - 23.88), 0.46, 0.37);
      breeze(t);
    } else if (t < 26.48) {
      panel('speak', 2, 1.19 - 0.15 * ease(24.76, 26.48, t), 0.61, 0.36);
      breeze(t);
    } else if (t < 27.24) {
      panel('speak', 3, 1.01 + 0.073 * (t - 26.48), 0.5, 0.37);
      breeze(t);
    } else {
      panel('B2', 3, 1.28 - 0.25 * ease(27.24, 30, t), 0.54, 0.34, () => {
        hair(t, 264, 164, 160, '#fff6deb5');
        blink(t, 28.82, 364, 100, 27, 9, -0.09);
      });
      breeze(t);
      echo(t, 27.37, 711, 303, 1);
    }
    if (t < 9.4) motes(t, 69, '#ffdc829b', 31, -42);
  }
  sea.images = ['land', 'wings', 'A1', 'A2', 'boat', 'grab'];
  sun.images = ['land', 'wings', 'B1', 'B2', 'runM', 'runN', 'hands', 'speak'];
  return id === 'sea' ? sea : sun;
};
