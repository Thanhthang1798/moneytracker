import { Component, input } from '@angular/core';

@Component({
  selector: 'mk-auth-shell',
  template: `
    <main class="min-h-screen bg-white lg:grid lg:grid-cols-[minmax(420px,520px)_1fr]">
      <section class="flex min-h-screen flex-col justify-center px-6 py-10 sm:px-10">
        <div class="mx-auto w-full max-w-md">
          <div class="mb-9">
            <p class="text-sm font-semibold uppercase tracking-[0.16em] text-emerald-700">MoneyKeeper</p>
            <h1 class="mt-3 text-3xl font-semibold text-gray-950">{{ title() }}</h1>
          </div>
          <ng-content />
        </div>
      </section>
      <section class="hidden min-h-screen bg-[url('https://images.unsplash.com/photo-1554224155-6726b3ff858f?auto=format&fit=crop&w=1600&q=80')] bg-cover bg-center lg:block">
        <div class="h-full w-full bg-gray-950/30"></div>
      </section>
    </main>
  `
})
export class AuthShellComponent {
  readonly title = input.required<string>();
}
