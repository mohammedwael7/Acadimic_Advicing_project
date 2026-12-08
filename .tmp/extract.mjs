import { createRequire } from 'node:module';
import fs from 'node:fs';
import path from 'node:path';

const pdfjsRoot = 'C:/Windows/System32/deepseek-harness/node_modules/.pnpm/pdfjs-dist@6.3.289/node_modules/pdfjs-dist';
const pdfjs = await import('file:///' + path.join(pdfjsRoot, 'legacy/build/pdf.mjs').replace(/\\/g, '/'));

const src = 'C:/Users/mohamed/.dsh/attachments/v1/files/a2/a24d529b6ca14fe3ffc5a2c538d061858610127ce64891bea19c3c112eac66cf/DOC-20261126-WA0080.pdf';
const outDir = 'C:/Users/mohamed/Acadimic_Advicing_project/.tmp/pages';
fs.mkdirSync(outDir, { recursive: true });

const data = new Uint8Array(fs.readFileSync(src));
const doc = await pdfjs.getDocument({
  data,
  standardFontDataUrl: path.join(pdfjsRoot, 'standard_fonts/').replace(/\\/g, '/') + '/',
  cMapUrl: path.join(pdfjsRoot, 'cmaps/').replace(/\\/g, '/') + '/',
  cMapPacked: true,
  useSystemFonts: false,
}).promise;

console.log('pages:', doc.numPages);
const all = [];
for (let i = 1; i <= doc.numPages; i++) {
  const page = await doc.getPage(i);
  const tc = await page.getTextContent();
  // group items into lines using transform[5] (y) and transform[4] (x)
  const items = tc.items
    .filter((it) => typeof it.str === 'string')
    .map((it) => ({ s: it.str, x: it.transform[4], y: it.transform[5], w: it.width, h: it.height }));
  const lines = [];
  for (const it of items) {
    if (!it.s.trim()) continue;
    let line = lines.find((l) => Math.abs(l.y - it.y) < 3);
    if (!line) { line = { y: it.y, items: [] }; lines.push(line); }
    line.items.push(it);
  }
  lines.sort((a, b) => b.y - a.y);
  const text = lines.map((l) => l.items.sort((a, b) => a.x - b.x).map((i) => i.s).join(' ').replace(/\s+/g, ' ').trim()).join('\n');
  all.push(`\n===== PAGE ${i} =====\n${text}`);
  fs.writeFileSync(path.join(outDir, `p${String(i).padStart(3, '0')}.txt`), text, 'utf8');
}
fs.writeFileSync('C:/Users/mohamed/Acadimic_Advicing_project/.tmp/spec-full.txt', all.join('\n'), 'utf8');
console.log('done');
