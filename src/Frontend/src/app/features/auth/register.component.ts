import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { AuthShellComponent } from './auth-shell.component';

@Component({
  selector: 'mk-register',
  imports: [AuthShellComponent, ReactiveFormsModule, RouterLink],
  template: `
    <mk-auth-shell title="Create your MoneyKeeper account">
      <form class="space-y-5" [formGroup]="form" (ngSubmit)="submit()">
        <label class="block">
          <span class="text-sm font-medium text-gray-700">Full name</span>
          <input class="mt-2 w-full rounded-md border border-gray-300 px-3 py-2 outline-none focus:border-emerald-600" formControlName="fullName" autocomplete="name" />
        </label>
        <label class="block">
          <span class="text-sm font-medium text-gray-700">Email</span>
          <input class="mt-2 w-full rounded-md border border-gray-300 px-3 py-2 outline-none focus:border-emerald-600" type="email" formControlName="email" autocomplete="email" />
        </label>
        <label class="block">
          <span class="text-sm font-medium text-gray-700">Password</span>
          <input class="mt-2 w-full rounded-md border border-gray-300 px-3 py-2 outline-none focus:border-emerald-600" type="password" formControlName="password" autocomplete="new-password" />
        </label>
        @if (error()) {
          <p class="rounded-md border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">{{ error() }}</p>
        }
        <button class="w-full rounded-md bg-emerald-700 px-4 py-2.5 font-semibold text-white hover:bg-emerald-800 disabled:cursor-not-allowed disabled:bg-gray-300" type="submit" [disabled]="form.invalid || loading()">
          {{ loading() ? 'Creating...' : 'Create account' }}
        </button>
      </form>
      <p class="mt-6 text-sm text-gray-600">Already have an account? <a class="font-semibold text-emerald-700" routerLink="/login">Sign in</a></p>
    </mk-auth-shell>
  `
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly error = signal<string | null>(null);
  readonly form = this.fb.nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(160)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]]
  });

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.auth.register({ ...this.form.getRawValue(), phoneNumber: null }).subscribe({
      next: () => void this.router.navigateByUrl('/dashboard'),
      error: () => {
        this.loading.set(false);
        this.error.set('Could not create the account. Try another email address.');
      }
    });
  }
}
