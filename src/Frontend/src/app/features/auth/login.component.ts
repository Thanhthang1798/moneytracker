import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { AuthShellComponent } from './auth-shell.component';

@Component({
  selector: 'mk-login',
  imports: [AuthShellComponent, ReactiveFormsModule, RouterLink],
  template: `
    <mk-auth-shell title="Sign in to your workspace">
      <form class="space-y-5" [formGroup]="form" (ngSubmit)="submit()">
        <label class="block">
          <span class="text-sm font-medium text-gray-700">Email</span>
          <input class="mt-2 w-full rounded-md border border-gray-300 px-3 py-2 outline-none focus:border-emerald-600" type="email" formControlName="email" autocomplete="email" />
        </label>
        <label class="block">
          <span class="text-sm font-medium text-gray-700">Password</span>
          <input class="mt-2 w-full rounded-md border border-gray-300 px-3 py-2 outline-none focus:border-emerald-600" type="password" formControlName="password" autocomplete="current-password" />
        </label>
        @if (error()) {
          <p class="rounded-md border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">{{ error() }}</p>
        }
        <button class="w-full rounded-md bg-emerald-700 px-4 py-2.5 font-semibold text-white hover:bg-emerald-800 disabled:cursor-not-allowed disabled:bg-gray-300" type="submit" [disabled]="form.invalid || loading()">
          {{ loading() ? 'Signing in...' : 'Sign in' }}
        </button>
      </form>
      <p class="mt-6 text-sm text-gray-600">New here? <a class="font-semibold text-emerald-700" routerLink="/register">Create an account</a></p>
    </mk-auth-shell>
  `
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly error = signal<string | null>(null);
  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => void this.router.navigateByUrl('/dashboard'),
      error: () => {
        this.loading.set(false);
        this.error.set('Email or password is not correct.');
      }
    });
  }
}
