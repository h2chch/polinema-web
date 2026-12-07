# Module 5: Navigation

[Previous: Ebook Pages](04-ebook-pages.md) | [Tutorial index](README.md) | [Next: Run and Test](06-run-and-test.md)

## 10. Add routes

Replace `src/app/app.routes.ts`:

```typescript
import { Routes } from "@angular/router";
import { authGuard } from "./auth.guard";
import { LoginPage } from "./pages/login.page";
import { RegisterPage } from "./pages/register.page";
import { ForgotPasswordPage } from "./pages/forgot-password.page";
import { BookListPage } from "./pages/book-list.page";
import { BookDetailPage } from "./pages/book-detail.page";
import { BorrowedBooksPage } from "./pages/borrowed-books.page";

export const routes: Routes = [
  { path: "", pathMatch: "full", redirectTo: "books" },
  { path: "login", component: LoginPage },
  { path: "register", component: RegisterPage },
  { path: "forgot-password", component: ForgotPasswordPage },
  { path: "books", component: BookListPage, canActivate: [authGuard] },
  { path: "books/:id", component: BookDetailPage, canActivate: [authGuard] },
  { path: "my/loans", component: BorrowedBooksPage, canActivate: [authGuard] },
  { path: "**", redirectTo: "books" },
];
```

`pathMatch: 'full'` limits the empty-path redirect to `/`. The guarded routes require a token to be present in the client.

## 11. Create the navigation shell

Replace `src/app/app.ts`:

```typescript
import { Component, inject } from "@angular/core";
import { Router, RouterLink, RouterOutlet } from "@angular/router";
import { AuthService } from "./auth.service";

@Component({
  selector: "app-root",
  imports: [RouterLink, RouterOutlet],
  template: `
    <header>
      <h1>School Ebook Lending</h1>
      <nav aria-label="Main navigation">
        @if (auth.isAuthenticated()) {
          <a routerLink="/books">Ebook collection</a>
          <a routerLink="/my/loans">My borrowed books</a>
          <button type="button" (click)="logout()">Log out</button>
        } @else {
          <a routerLink="/login">Log in</a>
          <a routerLink="/register">Register</a>
        }
      </nav>
    </header>
    <main><router-outlet /></main>
  `,
})
export class App {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  logout(): void {
    this.auth.logout();
    void this.router.navigate(["/login"]);
  }
}
```

The generated `src/main.ts` bootstraps `App` with `appConfig`. The router places the active page inside `<router-outlet />`.

[Previous: Ebook Pages](04-ebook-pages.md) | [Tutorial index](README.md) | [Next: Run and Test](06-run-and-test.md)
