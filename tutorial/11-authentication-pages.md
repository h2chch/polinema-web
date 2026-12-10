# Module 11: Authentication Pages

[Previous: API Integration](10-api-integration.md) | [Tutorial index](README.md) | [Next: Ebook Pages](12-ebook-pages.md)

## 8. Create the authentication pages

Create a `src/app/pages` folder. Each page below is a standalone Angular component. Its `template` contains plain HTML; no CSS is needed.

### Login

Create `src/app/pages/login.page.ts`:

```typescript
import { Component, inject, signal } from "@angular/core";
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";
import { ActivatedRoute, Router, RouterLink } from "@angular/router";
import { AuthService } from "../auth.service";

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <h2>Log in</h2>
    <form [formGroup]="form" (ngSubmit)="submit()">
      <p>
        <label for="email">Email</label><br />
        <input id="email" type="email" formControlName="email" />
      </p>
      <p>
        <label for="password">Password</label><br />
        <input id="password" type="password" formControlName="password" />
      </p>
      @if (form.touched && form.invalid) {
        <p role="alert">Enter a valid email and password.</p>
      }
      @if (errorMessage()) {
        <p role="alert">{{ errorMessage() }}</p>
      }
      <button type="submit" [disabled]="submitting()">Log in</button>
    </form>
    <p><a routerLink="/forgot-password">Forgot password?</a></p>
    <p><a routerLink="/register">Create an account</a></p>
  `,
})
export class LoginPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  errorMessage = signal("");
  submitting = signal(false);

  readonly form = new FormGroup({
    email: new FormControl("", {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
    password: new FormControl("", {
      nonNullable: true,
      validators: [Validators.required],
    }),
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.errorMessage.set("");
    this.submitting.set(true);
    this.auth
      .login(this.form.controls.email.value, this.form.controls.password.value)
      .subscribe({
        next: () => {
          this.submitting.set(false);
          const returnUrl =
            this.route.snapshot.queryParamMap.get("returnUrl") || "/books";
          void this.router.navigateByUrl(returnUrl);
        },
        error: (error) => {
          this.submitting.set(false);
          this.errorMessage.set(
            error.status === 401
              ? "Email or password is incorrect."
              : "Unable to log in. Check that the API is running.",
          );
        },
      });
  }
}
```

`FormGroup` owns the controls; `formControlName` binds each input. A valid login stores the token via `AuthService` and navigates to the requested page.

### Registration

Create `src/app/pages/register.page.ts`:

```typescript
import { Component, inject, signal } from "@angular/core";
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";
import { Router, RouterLink } from "@angular/router";
import { AuthService } from "../auth.service";

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <h2>Create an account</h2>
    <form [formGroup]="form" (ngSubmit)="submit()">
      <p>
        <label for="name">Name</label><br />
        <input id="name" type="text" formControlName="name" />
      </p>
      <p>
        <label for="email">Email</label><br />
        <input id="email" type="email" formControlName="email" />
      </p>
      <p>
        <label for="password">Password (at least 6 characters)</label><br />
        <input id="password" type="password" formControlName="password" />
      </p>
      @if (form.touched && form.invalid) {
        <p role="alert">
          Enter a name, valid email, and password of at least 6 characters.
        </p>
      }
      @if (errorMessage()) {
        <p role="alert">{{ errorMessage() }}</p>
      }
      <button type="submit" [disabled]="submitting()">Register</button>
    </form>
    <p><a routerLink="/login">Back to log in</a></p>
  `,
})
export class RegisterPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  errorMessage = signal("");
  submitting = signal(false);

  readonly form = new FormGroup({
    name: new FormControl("", {
      nonNullable: true,
      validators: [Validators.required],
    }),
    email: new FormControl("", {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
    password: new FormControl("", {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(6)],
    }),
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.errorMessage.set("");
    this.submitting.set(true);
    const { name, email, password } = this.form.getRawValue();
    this.auth.register(name, email, password).subscribe({
      next: () => {
        this.submitting.set(false);
        void this.router.navigate(["/login"]);
      },
      error: (error) => {
        this.submitting.set(false);
        this.errorMessage.set(
          typeof error.error === "string"
            ? error.error
            : "Unable to create account.",
        );
      },
    });
  }
}
```

Signup creates a student account. It does not log the user in automatically.

### Forgot and reset password

Create `src/app/pages/forgot-password.page.ts`:

```typescript
import { Component, inject, signal } from "@angular/core";
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";
import { Router, RouterLink } from "@angular/router";
import { AuthService } from "../auth.service";

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <h2>Forgot password</h2>
    <form [formGroup]="form" (ngSubmit)="requestReset()">
      <p>
        <label for="email">Account email</label><br />
        <input id="email" type="email" formControlName="email" />
      </p>
      @if (form.controls.email.touched && form.controls.email.invalid) {
        <p role="alert">Enter a valid email address.</p>
      }
      <button type="submit" [disabled]="submitting()">
        Request reset token
      </button>
    </form>
    @if (message()) {
      <p role="status">{{ message() }}</p>
    }
    @if (resetRequested()) {
      <form [formGroup]="form" (ngSubmit)="resetPassword()">
        <p>
          <label for="token">Reset token</label><br />
          <input id="token" type="text" formControlName="resetToken" />
        </p>
        <p>
          <label for="newPassword">New password (at least 6 characters)</label
          ><br />
          <input
            id="newPassword"
            type="password"
            formControlName="newPassword"
          />
        </p>
        @if (form.touched && form.invalid) {
          <p role="alert">
            Enter a valid email, token, and password of at least 6 characters.
          </p>
        }
        <button type="submit" [disabled]="submitting()">Reset password</button>
      </form>
    }
    @if (errorMessage()) {
      <p role="alert">{{ errorMessage() }}</p>
    }
    <p><a routerLink="/login">Back to log in</a></p>
  `,
})
export class ForgotPasswordPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  message = signal("");
  errorMessage = signal("");
  resetRequested = signal(false);
  submitting = signal(false);

  readonly form = new FormGroup({
    email: new FormControl("", {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
    resetToken: new FormControl("", {
      nonNullable: true,
      validators: [Validators.required],
    }),
    newPassword: new FormControl("", {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(6)],
    }),
  });

  requestReset(): void {
    if (this.form.controls.email.invalid) {
      this.form.controls.email.markAsTouched();
      return;
    }
    this.errorMessage.set("");
    this.message.set("");
    this.resetRequested.set(false);
    this.form.controls.resetToken.reset();
    this.submitting.set(true);
    this.auth.requestPasswordReset(this.form.controls.email.value).subscribe({
      next: (response) => {
        this.message.set(response.message);
        this.form.controls.resetToken.setValue(response.resetToken ?? "");
        this.resetRequested.set(true);
        this.submitting.set(false);
      },
      error: () => {
        this.errorMessage.set("Unable to request a password reset.");
        this.submitting.set(false);
      },
    });
  }

  resetPassword(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.errorMessage.set("");
    this.submitting.set(true);
    const { email, resetToken, newPassword } = this.form.getRawValue();
    this.auth.resetPassword(email, resetToken, newPassword).subscribe({
      next: () => {
        this.submitting.set(false);
        void this.router.navigate(["/login"]);
      },
      error: (error) => {
        this.errorMessage.set(
          typeof error.error === "string"
            ? error.error
            : "Unable to reset the password.",
        );
        this.submitting.set(false);
      },
    });
  }
}
```

The demo API returns a reset token in the response for an existing account; the component puts it into the form. A real application would deliver the token securely instead of returning it in the API response.

[Previous: API Integration](10-api-integration.md) | [Tutorial index](README.md) | [Next: Ebook Pages](12-ebook-pages.md)
