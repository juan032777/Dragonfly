// Writes Unity .meta files with stable GUIDs (md5 of the path inside the Unity project),
// so files added from here and files Unity sees on the Mac always agree.
import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';

export const guidFor = rel => crypto.createHash('md5').update('flexnyx:' + rel.split(path.sep).join('/')).digest('hex');

const tail = '  userData: \n  assetBundleName: \n  assetBundleVariant: \n';
function body(rel, isDir) {
  if (isDir) return `folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n${tail}`;
  const ext = path.extname(rel).toLowerCase();
  if (ext === '.cs') return `MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n${tail}`;
  if (ext === '.asmdef') return `AssemblyDefinitionImporter:\n  externalObjects: {}\n${tail}`;
  if (['.json', '.txt', '.md', '.csv', '.xml', '.bytes', '.yaml'].includes(ext)) return `TextScriptImporter:\n  externalObjects: {}\n${tail}`;
  if (ext === '.fbx') return `ModelImporter:\n  serializedVersion: 22200\n  externalObjects: {}\n${tail}`;
  return `DefaultImporter:\n  externalObjects: {}\n${tail}`;
}

// Writes the .meta for one file (and any parent folders under Assets/) if missing.
export function writeMetaFor(absPath, unityRoot) {
  const rel = path.relative(unityRoot, absPath);
  const parts = rel.split(path.sep);
  if (parts[0] !== 'Assets') return;
  for (let i = 2; i <= parts.length; i++) {
    const sub = parts.slice(0, i).join(path.sep);
    const abs = path.join(unityRoot, sub);
    const metaPath = abs + '.meta';
    if (fs.existsSync(metaPath)) continue;
    const isDir = fs.statSync(abs).isDirectory();
    fs.writeFileSync(metaPath, `fileFormatVersion: 2\nguid: ${guidFor(sub)}\n${body(sub, isDir)}`);
  }
}

// Walks Assets/ and adds any missing .meta files (skips hidden files like .gitkeep).
export function metaAll(unityRoot) {
  const walk = dir => {
    for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
      if (e.name.startsWith('.') || e.name.endsWith('.meta') || e.name.endsWith('~')) continue;
      const abs = path.join(dir, e.name);
      writeMetaFor(abs, unityRoot);
      if (e.isDirectory()) walk(abs);
    }
  };
  walk(path.join(unityRoot, 'Assets'));
}

if (process.argv[1] && process.argv[1].endsWith('meta.mjs')) {
  const root = path.resolve(path.dirname(new URL(import.meta.url).pathname), '../..');
  metaAll(root);
  console.log('meta files up to date');
}
