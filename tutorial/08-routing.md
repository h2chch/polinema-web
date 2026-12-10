# Module 8: Angular Routing

[Previous: Component Communication](07-component-communication.md) | [Tutorial index](README.md) | [Next: Setup](09-setup.md)

## 1. What routing does

Angular routing maps a browser URL to a standalone component without reloading the page.

A route contains:

- a path, such as `books` or `books/:id`;
- the component to display for that path;
- optional guards, redirects, or route data;
- a location in the application template for rendering the page.

The ebook application uses routes for login, registration, password reset, the book collection, book details, and borrowed books.

## 2. Define routes

Routes are stored in `src/app/app.routes.ts`:

```typescript
import { Routes } from "@angular/router";
import { LoginPage } from "./pages/login.page";
import { BookListPage } from "./pages/book-list.page";

export const routes: Routes = [
  { path: "", pathMatch: "full", redirectTo: "books" },
  { path: "login", component: LoginPage },
  { path: "books", component: BookListPage },
  { path: "**", redirectTo: "books" },
];
```

`path: ""` matches the empty URL. `pathMatch: "full"` ensures that only `/` triggers the redirect; it does not accidentally match every route beginning with an empty path.

`**` is a wildcard route. It handles URLs that do not match another route.

## 3. Register the router

Add the routes and router provider to `src/app/app.config.ts`:

```typescript
import { ApplicationConfig } from "@angular/core";
import { provideRouter, withComponentInputBinding } from "@angular/router";
import { routes } from "./app.routes";

export const appConfig: ApplicationConfig = {
  providers: [provideRouter(routes, withComponentInputBinding())],
};
```

`provideRouter` configures Angular routing. `withComponentInputBinding()` lets route parameters bind to component inputs instead of requiring direct snapshot access.

## 4. Render routed components

The root component needs a `RouterOutlet`:

```typescript
import { Component } from "@angular/core";
import { RouterOutlet } from "@angular/router";

@Component({
  selector: "app-root",
  imports: [RouterOutlet],
  template: `
    <header>
      <h1>School Ebook Lending</h1>
    </header>
    <main><router-outlet /></main>
  `,
})
export class App {}
```

Angular replaces the `<router-outlet />` location with the component associated with the current URL.

## 5. Navigate with RouterLink

Use `RouterLink` for client-side navigation instead of a full-page anchor reload:

```typescript
import { Component } from "@angular/core";
import { RouterLink } from "@angular/router";

@Component({
  imports: [RouterLink],
  template: `
    <a routerLink="/books">Ebook collection</a>
    <a routerLink="/login">Log in</a>
  `,
})
export class NavigationComponent {}
```

Absolute links start with `/`, such as `/books`. They are useful for the ebook application's main navigation.

For dynamic routes:

```html
<a [routerLink]="['/books', book.id]">{{ book.title }}</a>
```

The router constructs `/books/42` when `book.id` is `42`.

## 6. Route parameters

A parameter begins with a colon:

```typescript
{ path: "books/:id", component: BookDetailPage }
```

A URL such as `/books/42` sets `id` to `42`.

With component input binding, a component can read the value with `input.required`:

```typescript
import { Component, input, OnChanges } from "@angular/core";

@Component({
  template: `<h2>Book {{ id() }}</h2>`,
})
export class BookDetailPage implements OnChanges {
  readonly id = input.required<string>();

  ngOnChanges(): void {
    console.log("Book ID:", this.id());
  }
}
```

The route input is not safely readable in the constructor because Angular may bind it after construction. `ngOnChanges` is a suitable place to react to route input changes.

## 7. Navigate in TypeScript

Use `Router.navigate` or `Router.navigateByUrl` after an action:

```typescript
import { inject } from "@angular/core";
import { Router } from "@angular/router";

class LoginExample {
  private readonly router = inject(Router);

  loginSucceeded(): void {
    void this.router.navigate(["/books"]);
  }
}
```

`navigate` receives route segments as an array. `navigateByUrl` receives a complete URL string.

Use a route redirect after logout:

```typescript
void this.router.navigate(["/login"]);
```

## 8. Route guards

A guard decides whether navigation may continue:

```typescript
import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";

export const authGuard: CanActivateFn = (_route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isAuthenticated()) {
    return true;
  }

  return router.createUrlTree(["/login"], {
    queryParams: { returnUrl: state.url },
  });
};
```

The route guard redirects unauthenticated users to login and preserves the requested URL. `canActivate` adds the guard to a route:

```typescript
{
  path: "books",
  component: BookListPage,
  canActivate: [authGuard],
}
```

A guard improves navigation behavior but does not secure API endpoints. The server must validate authorization independently.

## 9. Route lifecycle summary

```text
Browser URL changes
  -> Angular matches route
  -> Guards decide whether activation is allowed
  -> Route parameters bind to component inputs
  -> RouterOutlet renders the component
  -> Component calls services and updates signals
  -> Template renders routed content
```

The routing module in this course controls navigation and page selection. Services remain responsible for HTTP and shared application state.

## Small exercise

Add two small routes to a practice routing configuration.

1. Create routes for `welcome` and `welcome/:name`.
2. Configure an empty-path redirect to `welcome`.
3. Add `RouterLink` links for `/welcome` and `/welcome/Alya`.
4. Read the `name` route parameter through a required component input.

**Check:** `/welcome/Alya` renders a personalized heading. `/` redirects to `/welcome`. An unknown URL reaches the wildcard route if a wildcard is included.

[Previous: Component Communication](07-component-communication.md) | [Tutorial index](README.md) | [Next: Setup](09-setup.md)
