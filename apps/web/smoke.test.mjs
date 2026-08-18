import assert from 'node:assert/strict';
import { readFile } from 'node:fs/promises';
import test from 'node:test';

test('application shell exposes the Smartboxx root component', async () => {
  const [index, component] = await Promise.all([
    readFile(new URL('./src/index.html', import.meta.url), 'utf8'),
    readFile(new URL('./src/app/app.component.ts', import.meta.url), 'utf8'),
  ]);
  assert.match(index, /<sbx-root><\/sbx-root>/);
  assert.match(component, /selector: 'sbx-root'/);
});
