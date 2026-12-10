# Module 4: Angular Forms

[Previous: Control Flow and Lists](03-control-flow.md) | [Tutorial index](README.md) | [Next: Services and Dependency Injection](05-services-di.md)

## 1. Why applications need form state

HTML inputs collect text, selections, dates, and files, but a component also needs to know:

- whether the user has entered valid values;
- whether a field has been touched or changed;
- which values should be sent to a service;
- whether submission is in progress;
- which error should be displayed.

Angular can manage this state in the template or in the component class. This course uses **reactive forms** because form structure and validation belong in TypeScript, remain easy to test, and scale well when forms become complex.

## 2. Import the reactive forms module

Reactive forms use classes from `@angular/forms`.

```typescript
import { Component } from "@angular/core";
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";

@Component({
  imports: [ReactiveFormsModule],
  template: `<!-- form markup -->`,
})
export class ProfilePage {}
```

A standalone component must include `ReactiveFormsModule` in `imports`. It provides directives such as `[formGroup]`, `formControlName`, and `(ngSubmit)`.

## 3. Create a FormGroup

A `FormGroup` represents a form with named controls. Each `FormControl` represents one input.

```typescript
readonly form = new FormGroup({
  email: new FormControl("", {
    nonNullable: true,
    validators: [Validators.required, Validators.email],
  }),
  password: new FormControl("", {
    nonNullable: true,
    validators: [Validators.required, Validators.minLength(6)],
  }),
});
```

`nonNullable: true` keeps the control as a string instead of allowing `null` after certain reset operations. `Validators.required` rejects an empty value. `Validators.email` requires an email-shaped value, and `Validators.minLength(6)` requires at least six characters.

## 4. Bind the form to the template

Use `[formGroup]` on the `<form>` element and `formControlName` on each input.

```html
<form [formGroup]="form" (ngSubmit)="submit()">
  <p>
    <label for="email">Email</label>
    <input id="email" type="email" formControlName="email" />
  </p>

  @if (form.controls.email.touched && form.controls.email.invalid) {
  <p role="alert">Enter a valid email address.</p>
  }

  <p>
    <label for="password">Password</label>
    <input id="password" type="password" formControlName="password" />
  </p>

  @if (form.controls.password.touched && form.controls.password.invalid) {
  <p role="alert">Enter a password of at least 6 characters.</p>
  }

  <button type="submit">Log in</button>
</form>
```

`[formGroup]` connects the HTML form to `form` in the component. `formControlName` connects an input to a named control in that group. `(ngSubmit)` calls the component method when the form is submitted.

Validation messages appear only after a control has been touched, avoiding errors while the user has not interacted with the field.

## 5. Handle submission

Check form validity before reading values or calling a service.

```typescript
submit(): void {
  if (this.form.invalid) {
    this.form.markAllAsTouched();
    return;
  }

  const { email, password } = this.form.getRawValue();
  console.log(email, password);
}
```

`form.invalid` is true while one or more controls fail validation. `markAllAsTouched()` displays all validation messages after an attempted submit. `getRawValue()` returns the current values of every control, including controls that are disabled.

For login and registration, replace `console.log` with an injected service call rather than placing HTTP code in the page component.

## 6. Use form state with submission state

A signal can represent UI state that is separate from form values.

```typescript
import { Component, signal } from "@angular/core";

@Component({
  template: `
    @if (errorMessage()) {
      <p role="alert">{{ errorMessage() }}</p>
    }
    <button type="submit" [disabled]="submitting()">
      {{ submitting() ? "Submitting..." : "Submit" }}
    </button>
  `,
})
export class SubmissionExample {
  readonly submitting = signal(false);
  readonly errorMessage = signal("");
}
```

Set `submitting` to `true` while a request is running and to `false` when it succeeds or fails. Disable duplicate submissions and show a response or error message through signals.

## 7. Complete reactive form pattern

The authentication pages in this course follow this structure:

```typescript
import { Component, inject, signal } from "@angular/core";
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";

@Component({
  imports: [ReactiveFormsModule],
  template: `
    <form [formGroup]="form" (ngSubmit)="submit()">
      <label for="email">Email</label>
      <input id="email" type="email" formControlName="email" />

      @if (form.controls.email.touched && form.controls.email.invalid) {
        <p role="alert">Enter a valid email address.</p>
      }

      @if (errorMessage()) {
        <p role="alert">{{ errorMessage() }}</p>
      }

      <button type="submit" [disabled]="submitting()">Submit</button>
    </form>
  `,
})
export class LoginFormExample {
  readonly submitting = signal(false);
  readonly errorMessage = signal("");

  readonly form = new FormGroup({
    email: new FormControl("", {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set("");

    const { email } = this.form.getRawValue();
    // Inject a service and call its login or submit method here.
  }
}
```

## 8. Useful FormControl operations

Reactive forms provide operations for common workflows:

- `setValue(value)` replaces a control's value when every control value is known.
- `patchValue(partialValue)` updates selected fields without replacing the whole form.
- `reset()` restores a control or form to its initial state.
- `markAsTouched()` marks one field as visited.
- `markAllAsTouched()` marks every field as visited.
- `getRawValue()` reads form values, including disabled controls.

Use `reset()` after a successful operation only if the page should show an empty form afterward. Preserve existing values when navigation or error feedback needs to keep the user's input.

## 9. Reactive forms or template-driven forms

Template-driven forms use `ngModel` and keep much of the form model in the template. Reactive forms are used in this course because they:

- keep form structure and validators in the component class;
- make testing and subscriptions easier to organize;
- support reusable validation and complex form state;
- integrate clearly with signals and injected services.

Both approaches use HTML forms and validation concepts. Later modules use reactive forms for login, registration, and password reset.

## Small exercise

Create a small reactive registration form.

1. Add `name`, `email`, and `password` controls to a `FormGroup`.
2. Require a name, require a valid email, and require a password of at least six characters.
3. Add touched-state validation messages and a submit method.
4. Call `markAllAsTouched()` and return when `form.invalid`.

**Check:** An empty submission displays validation messages. The submit method can read values with `getRawValue()` only after the form becomes valid.

[Previous: Control Flow and Lists](03-control-flow.md) | [Tutorial index](README.md) | [Next: Services and Dependency Injection](05-services-di.md)
