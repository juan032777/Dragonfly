// Flex & Nyx exporter: loads index8.html in headless Chrome, lets every script and
// patch run, then writes the final data tables to JSON for Unity.
// Usage (from this folder):  npm install && npx playwright install chromium && npm run export
// Options: --html <path to index8.html>  --out <output folder>
import { chromium } from 'playwright';
import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import { execSync } from 'node:child_process';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { GROUPS, NEVER } from './tables.mjs';
import { writeMetaFor } from './meta.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const arg = (k, d) => { const i = process.argv.indexOf(k); return i > 0 ? process.argv[i + 1] : d; };
const repoRoot = path.resolve(here, '../../..');
const htmlPath = path.resolve(arg('--html', path.join(repoRoot, 'index8.html')));
const unityRoot = path.resolve(here, '../..');
const outDir = path.resolve(arg('--out', path.join(unityRoot, 'Assets/FlexNyx/Data/Exported')));

const html = fs.readFileSync(htmlPath);
const sha256 = crypto.createHash('sha256').update(html).digest('hex');
let commit = null;
try { commit = execSync(`git -C "${repoRoot}" log -1 --format=%H -- index8.html`).toString().trim() || null; } catch {}

const browser = await chromium.launch({
  executablePath: process.env.CHROME_PATH || undefined,
  args: ['--autoplay-policy=no-user-gesture-required', '--mute-audio'],
});
const page = await browser.newPage({ viewport: { width: 430, height: 932 }, isMobile: true, hasTouch: true });
const pageErrors = [];
page.on('pageerror', e => pageErrors.push(String(e.message || e).slice(0, 300)));
// The game only needs its own file; block network (fonts, co-op server, ads) so runs are repeatable.
await page.route('**/*', r => (r.request().url().startsWith('file:') ? r.continue() : r.abort()));
await page.goto(pathToFileURL(htmlPath).href, { waitUntil: 'load', timeout: 120000 });
await page.waitForTimeout(1500); // let load-time patches finish

const names = Object.values(GROUPS).flat();
const result = await page.evaluate(({ names, never }) => {
  const fnPaths = [];
  function clean(v, p, seen) {
    if (v === null || typeof v === 'string' || typeof v === 'boolean') return v;
    if (typeof v === 'number') return Number.isFinite(v) ? v : String(v);
    if (typeof v === 'undefined') return undefined;
    if (typeof v === 'function') { fnPaths.push(p); return { __fn: v.name || 'anonymous' }; }
    if (typeof v !== 'object') return String(v);
    if (seen.has(v)) return { __ref: true };
    if (typeof Node !== 'undefined' && v instanceof Node) return { __dom: v.nodeName };
    if (ArrayBuffer.isView(v)) return Array.from(v);
    seen.add(v);
    let out;
    if (Array.isArray(v)) out = v.map((x, i) => { const c = clean(x, `${p}[${i}]`, seen); return c === undefined ? null : c; });
    else {
      out = {};
      for (const k of Object.keys(v)) { const c = clean(v[k], `${p}.${k}`, seen); if (c !== undefined) out[k] = c; }
    }
    seen.delete(v);
    return out;
  }
  const tables = {}, missing = [];
  for (const n of names) {
    if (never.includes(n)) continue;
    let v;
    try { v = (0, eval)(`typeof ${n} === 'undefined' ? undefined : ${n}`); } catch { v = undefined; }
    if (v === undefined) { missing.push(n); continue; }
    tables[n] = clean(v, n, new WeakSet());
  }
  return { tables, missing, fnPaths };
}, { names, never: NEVER });
await browser.close();

// Write one file per group, keys in table-list order.
fs.mkdirSync(outDir, { recursive: true });
const files = [];
for (const [group, list] of Object.entries(GROUPS)) {
  const obj = {};
  for (const n of list) if (n in result.tables) obj[n] = result.tables[n];
  if (!Object.keys(obj).length) continue;
  const file = path.join(outDir, `${group}.json`);
  fs.writeFileSync(file, JSON.stringify(obj, null, 2) + '\n');
  writeMetaFor(file, unityRoot);
  files.push({ file: `${group}.json`, tables: Object.keys(obj) });
}

// Quick counts so a bad export is obvious at a glance.
const W = result.tables.WORLDS || [];
const levels = W.reduce((s, w) => s + ((w.levels || []).length), 0);
const manifest = {
  source: 'index8.html',
  sourceSha256: sha256,
  sourceCommit: commit,
  exporterVersion: 1,
  files,
  counts: {
    worlds: W.length,
    levels,
    storyScenes: Object.keys(result.tables.STORY || {}).length,
    nyxSkins: (result.tables.SKINS || []).length,
    flexSkins: (result.tables.FLEX_SKINS || []).length,
    iapProducts: Object.keys(result.tables.IAP_PRODUCTS || {}).length,
  },
  missingTables: result.missing,
  functionFieldsSkipped: result.fnPaths.length,
  functionFieldExamples: result.fnPaths.slice(0, 25),
  pageErrors: [...new Set(pageErrors)],
};
const mf = path.join(outDir, '_manifest.json');
fs.writeFileSync(mf, JSON.stringify(manifest, null, 2) + '\n');
writeMetaFor(mf, unityRoot);

console.log(`Exported ${files.length} files to ${path.relative(repoRoot, outDir)}`);
console.log(JSON.stringify(manifest.counts), 'missing:', manifest.missingTables.join(', ') || 'none',
  '| function fields skipped:', manifest.functionFieldsSkipped, '| page errors:', manifest.pageErrors.length);
