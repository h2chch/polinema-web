# Module 10: API Integration

[Previous: Setup](09-setup.md) | [Tutorial index](README.md) | [Next: Authentication Pages](11-authentication-pages.md)

## 4. Define API models

Create `src/app/models.ts`:

```typescript
export interface Book {
  id: number;
  title: string;
  author: string;
  description: string;
  totalCopies: number;
  availableCopies: number;
}

export interface Loan {
  id: number;
  userId: number;
  bookId: number;
  borrowedAt: string;
  dueAt: string;
  returnedAt: string | null;
}

export interface BorrowedBook {
  id: number;
  bookId: number;
  title: string;
  borrowedAt: string;
  dueAt: string;
}

export interface LoginResponse {
  token: string;
  name: string;
  email: string;
}

export interface ForgotPasswordResponse {
  message: string;
  resetToken?: string;
}
```

These interfaces describe API responses; they do not validate JSON at runtime.

## 5. Enable HTTP and routing

Replace `src/app/app.config.ts`:

```typescript
import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
} from "@angular/core";
import { provideHttpClient } from "@angular/common/http";
import { provideRouter, withComponentInputBinding } from "@angular/router";
import { routes } from "./app.routes";

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(),
    provideRouter(routes, withComponentInputBinding()),
  ],
};
```

`provideHttpClient()` enables HTTP requests. `withComponentInputBinding()` passes route parameters such as `id` to matching component inputs. You will define `routes` in step 10.

## 6. Create the authentication service and guard

Create `src/app/auth.service.ts`:

```typescript
import { HttpClient } from "@angular/common/http";
import { Injectable, inject, signal } from "@angular/core";
import { Observable, tap } from "rxjs";
import { ForgotPasswordResponse, LoginResponse } from "./models";

const apiUrl = "http://localhost:5000/api";

@Injectable({ providedIn: "root" })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly storageKey = "ebook-access-token";
  private readonly accessToken = signal<string | null>(
    localStorage.getItem(this.storageKey),
  );

  isAuthenticated(): boolean {
    return this.accessToken() !== null;
  }

  getToken(): string | null {
    return this.accessToken();
  }

  login(email: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(apiUrl + "/auth/login", { email, password })
      .pipe(
        tap((response) => {
          localStorage.setItem(this.storageKey, response.token);
          this.accessToken.set(response.token);
        }),
      );
  }

  register(name: string, email: string, password: string): Observable<unknown> {
    return this.http.post(apiUrl + "/auth/signup", { name, email, password });
  }

  requestPasswordReset(email: string): Observable<ForgotPasswordResponse> {
    return this.http.post<ForgotPasswordResponse>(
      apiUrl + "/auth/forgot-password",
      { email },
    );
  }

  resetPassword(
    email: string,
    token: string,
    newPassword: string,
  ): Observable<unknown> {
    return this.http.post(apiUrl + "/auth/reset-password", {
      email,
      token,
      newPassword,
    });
  }

  logout(): void {
    localStorage.removeItem(this.storageKey);
    this.accessToken.set(null);
  }
}
```

`tap` stores the JWT received at login. A signal lets templates react when the login state changes. The token is stored in browser `localStorage` for this demo.

Create `src/app/auth.guard.ts`:

```typescript
import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";
import { AuthService } from "./auth.service";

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

The guard redirects a visitor without a stored token to login and remembers the requested URL. It does not validate the token; the API does that. An expired token still counts as present until the user logs out.

## 7. Create the ebook API service

Create `src/app/ebook-api.service.ts`:

```typescript
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { AuthService } from "./auth.service";
import { Book, BorrowedBook, Loan } from "./models";

const apiUrl = "http://localhost:5000/api";

@Injectable({ providedIn: "root" })
export class EbookApiService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  getBooks(): Observable<Book[]> {
    return this.http.get<Book[]>(apiUrl + "/books", {
      headers: this.authHeaders(),
    });
  }

  getBook(id: number): Observable<Book> {
    return this.http.get<Book>(apiUrl + "/books/" + id, {
      headers: this.authHeaders(),
    });
  }

  borrowBook(id: number): Observable<Loan> {
    return this.http.post<Loan>(
      apiUrl + "/books/" + id + "/borrow",
      {},
      { headers: this.authHeaders() },
    );
  }

  returnBook(id: number): Observable<Loan> {
    return this.http.post<Loan>(
      apiUrl + "/books/" + id + "/return",
      {},
      { headers: this.authHeaders() },
    );
  }

  getMyBorrowedBooks(): Observable<BorrowedBook[]> {
    return this.http.get<BorrowedBook[]>(apiUrl + "/my/loans", {
      headers: this.authHeaders(),
    });
  }

  private authHeaders(): HttpHeaders {
    const token = this.auth.getToken();
    return token
      ? new HttpHeaders({ Authorization: "Bearer " + token })
      : new HttpHeaders();
  }
}
```

These methods return observables. The pages subscribe to the requests and update their signals when responses arrive.

[Previous: Setup](09-setup.md) | [Tutorial index](README.md) | [Next: Authentication Pages](11-authentication-pages.md)
