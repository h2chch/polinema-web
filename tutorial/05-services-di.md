# Module 5: Angular Services and Dependency Injection

[Previous: Angular Forms](04-forms.md) | [Tutorial index](README.md) | [Next: HTTP and RxJS](06-http-rxjs.md)

## 1. Why use services?

Components should focus on user-facing behavior: rendering state, handling input, and responding to events. They should not contain every API call or repeated application rule.

An Angular **service** is a reusable class for shared application responsibilities, such as:

- HTTP communication;
- authentication state;
- browser storage;
- data transformation;
- rules shared by several components.

In this course:

- `AuthService` manages login, logout, token storage, and authentication state;
- `EbookApiService` makes authenticated ebook and loan requests;
- page components subscribe to those services and manage UI state.

## 2. Create a service

Mark a class with `@Injectable`:

```typescript
import { Injectable } from "@angular/core";

@Injectable({ providedIn: "root" })
export class ExampleService {
  getMessage(): string {
    return "Hello from a service";
  }
}
```

`providedIn: "root"` registers the service in the application root injector. Angular can create and provide the service to components anywhere in the application.

## 3. Dependency injection

**Dependency injection (DI)** means a component receives objects it needs from Angular instead of creating them with `new`.

```typescript
import { Component, inject } from "@angular/core";
import { ExampleService } from "./example.service";

@Component({
  template: `<p>{{ message }}</p>`,
})
export class ExampleComponent {
  private readonly example = inject(ExampleService);
  readonly message = this.example.getMessage();
}
```

The `inject(ExampleService)` call asks Angular to resolve the service. Angular checks registered providers, creates or reuses the instance, and supplies it to the component.

This separation makes components easier to reuse and test because infrastructure can be replaced or mocked.

## 4. Multiple dependencies

A service can also receive dependencies through `inject`:

```typescript
import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";

@Injectable({ providedIn: "root" })
export class ExampleApiService {
  private readonly http = inject(HttpClient);

  getItems() {
    return this.http.get<unknown[]>("http://localhost:5000/api/items");
  }
}
```

Here Angular supplies both `ExampleApiService` and `HttpClient`. The service can focus on constructing requests and exposing meaningful methods.

## 5. An authentication service pattern

The course uses a service to own authentication state:

```typescript
import { HttpClient } from "@angular/common/http";
import { Injectable, inject, signal } from "@angular/core";

@Injectable({ providedIn: "root" })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly accessToken = signal<string | null>(null);

  isAuthenticated(): boolean {
    return this.accessToken() !== null;
  }

  login(email: string, password: string) {
    return this.http.post<{ token: string }>(
      "http://localhost:5000/api/auth/login",
      { email, password },
    );
  }

  logout(): void {
    this.accessToken.set(null);
  }
}
```

The component does not need to know how the login endpoint builds its request. It injects `AuthService` and calls `login(email, password)`.

## 6. Inject a service into a component

```typescript
import { Component, inject, signal } from "@angular/core";
import { AuthService } from "./auth.service";

@Component({
  template: `
    @if (errorMessage()) {
      <p role="alert">{{ errorMessage() }}</p>
    }
  `,
})
export class LoginExample {
  private readonly auth = inject(AuthService);
  readonly errorMessage = signal("");

  submit(email: string, password: string): void {
    this.auth.login(email, password).subscribe({
      next: () => this.errorMessage.set(""),
      error: () => this.errorMessage.set("Unable to log in"),
    });
  }
}
```

`inject` keeps the component independent of service construction and makes shared state available through the service instance.

## 7. Choosing service responsibility

Keep component-specific state in components:

- form values;
- loading and submission status;
- success and error messages shown on that page;
- the selected book or route input.

Keep reusable or infrastructure behavior in services:

- HTTP methods;
- authorization headers;
- token storage;
- shared authentication state;
- data formatting or rules used across multiple pages.

A useful boundary is: components decide **what happens on the page**, while services decide **how shared operations are performed**.

## Small exercise

Separate a component from a data service.

1. Create `BookService` with `@Injectable({ providedIn: "root" })` and a `getFeaturedTitle()` method.
2. Create a standalone component that injects `BookService`.
3. Read the featured title in the component constructor or field initialization.
4. Render the title with an inline template.

**Check:** The component contains no `new BookService()` call. Angular injects the service and the template displays the value returned by the service.

[Previous: Angular Forms](04-forms.md) | [Tutorial index](README.md) | [Next: HTTP and RxJS](06-http-rxjs.md)
