import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'sbx-root',
  standalone: true,
  template: `
    <main>
      <h1>Smartboxx</h1>
      <p>The modular platform foundation is ready.</p>
    </main>
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppComponent {}
