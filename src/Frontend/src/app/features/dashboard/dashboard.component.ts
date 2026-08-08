import { HttpClient } from '@angular/common/http';
import { DecimalPipe } from '@angular/common';
import { Component, computed, signal } from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';
import { API_BASE_URL } from '../../core/api/api.config';

interface AccountDto {
  id: string;
  name: string;
  type: number;
  currency: string;
  balance: number;
  color: string;
  icon: string;
}

@Component({
  selector: 'mk-dashboard',
  imports: [DecimalPipe],
  template: `
    <main class="min-h-screen bg-slate-50">
      <header class="border-b border-slate-200 bg-white">
        <div class="mx-auto flex max-w-6xl items-center justify-between px-5 py-4">
          <div>
            <p class="text-sm font-semibold text-emerald-700">MoneyKeeper</p>
            <h1 class="text-xl font-semibold text-slate-950">Dashboard</h1>
          </div>
          <button class="rounded-md border border-slate-300 px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100" type="button" (click)="auth.logout()">Sign out</button>
        </div>
      </header>

      <section class="mx-auto grid max-w-6xl gap-5 px-5 py-6 lg:grid-cols-[1fr_360px]">
        <div class="space-y-5">
          <div class="grid gap-4 sm:grid-cols-3">
            <article class="rounded-lg border border-slate-200 bg-white p-4">
              <p class="text-sm text-slate-500">Total balance</p>
              <p class="mt-2 text-2xl font-semibold text-slate-950">{{ totalBalance() | number: '1.0-0' }} VND</p>
            </article>
            <article class="rounded-lg border border-slate-200 bg-white p-4">
              <p class="text-sm text-slate-500">Accounts</p>
              <p class="mt-2 text-2xl font-semibold text-slate-950">{{ accounts().length }}</p>
            </article>
            <article class="rounded-lg border border-slate-200 bg-white p-4">
              <p class="text-sm text-slate-500">Status</p>
              <p class="mt-2 text-2xl font-semibold text-emerald-700">Active</p>
            </article>
          </div>

          <section class="rounded-lg border border-slate-200 bg-white">
            <div class="border-b border-slate-200 px-4 py-3">
              <h2 class="font-semibold text-slate-950">Accounts</h2>
            </div>
            <div class="divide-y divide-slate-100">
              @for (account of accounts(); track account.id) {
                <div class="flex items-center justify-between px-4 py-3">
                  <div class="flex items-center gap-3">
                    <span class="h-9 w-9 rounded-md" [style.background]="account.color"></span>
                    <div>
                      <p class="font-medium text-slate-900">{{ account.name }}</p>
                      <p class="text-sm text-slate-500">{{ account.currency }}</p>
                    </div>
                  </div>
                  <p class="font-semibold text-slate-950">{{ account.balance | number: '1.0-0' }}</p>
                </div>
              } @empty {
                <p class="px-4 py-8 text-sm text-slate-500">No accounts yet. Create one through the API to see it here.</p>
              }
            </div>
          </section>
        </div>

        <aside class="rounded-lg border border-slate-200 bg-white p-4">
          <h2 class="font-semibold text-slate-950">Signed in as</h2>
          <p class="mt-2 text-sm text-slate-600">{{ auth.session()?.fullName }}</p>
          <p class="text-sm text-slate-500">{{ auth.session()?.email }}</p>
        </aside>
      </section>
    </main>
  `
})
export class DashboardComponent {
  readonly accounts = signal<AccountDto[]>([]);
  readonly totalBalance = computed(() => this.accounts().reduce((sum, account) => sum + account.balance, 0));

  constructor(private readonly http: HttpClient, readonly auth: AuthService) {
    this.http.get<AccountDto[]>(`${API_BASE_URL}/accounts`).subscribe({
      next: (accounts) => this.accounts.set(accounts),
      error: () => this.accounts.set([])
    });
  }
}
