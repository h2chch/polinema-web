# Module 6: HTTP and RxJS

[Previous: Angular Services and Dependency Injection](05-services-di.md) | [Tutorial index](README.md) | [Next: Component Communication](07-component-communication.md)

## 1. HTTP requests in Angular

Angular applications use `HttpClient` for browser HTTP requests. The ebook tutorial uses REST endpoints on `http://localhost:5000/api`.

HTTP requests expose the result as an RxJS **Observable**. An Observable describes a future data stream or event. It does not start the request by itself; the component subscribes to begin work.

## 2. Enable HttpClient

Add `provideHttpClient()` to `src/app/app.config.ts`:

```typescript
import { ApplicationConfig } from "@angular/core";
import { provideHttpClient } from "@angular/common/http";

export const appConfig: ApplicationConfig = {
  providers: [provideHttpClient()],
};
```

The provider makes `HttpClient` available for services and components through dependency injection.

## 3. Make GET and POST requests

`HttpClient.get` reads resources:

```typescript
import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";

@Injectable({ providedIn: "root" })
export class BookService {
  private readonly http = inject(HttpClient);

  getBooks() {
    return this.http.get<Book[]>("http://localhost:5000/api/books");
  }
}
```

`HttpClient.post` sends a request body:

```typescript
login(email: string, password: string) {
  return this.http.post<LoginResponse>(
    "http://localhost:5000/api/auth/login",
    { email, password },
  );
}
```

The generic type describes the expected response in TypeScript. It does not validate JSON received from the server.

## 4. Subscribe to an observable

Create an Observable by calling a service method, but subscribe to begin the request:

```typescript
this.bookService.getBooks().subscribe({
  next: (books) => this.books.set(books),
  error: () => this.errorMessage.set("Unable to load ebooks"),
  complete: () => this.loading.set(false),
});
```

The handlers mean:

- `next`: received a value;
- `error`: the request failed;
- `complete`: the Observable finished successfully.

HTTP requests usually emit once and then complete, so components most often use `next` and `error`.

## 5. Loading, success, and error state

A typical component updates signals around a request:

```typescript
readonly loading = signal(true);
readonly errorMessage = signal("");
readonly books = signal<Book[]>([]);

loadBooks(): void {
  this.loading.set(true);
  this.errorMessage.set("");

  this.bookService.getBooks().subscribe({
    next: (books) => {
      this.books.set(books);
      this.loading.set(false);
    },
    error: () => {
      this.errorMessage.set("Unable to load ebooks");
      this.loading.set(false);
    },
  });
}
```

Set loading before subscription, set success or error values in their handlers, and clear loading in both outcomes.

## 6. RxJS operators

RxJS operators transform, filter, or react to Observable values. The course uses `tap` and `finalize`:

```typescript
import { finalize, tap } from "rxjs";

return this.http
  .post<LoginResponse>("/api/auth/login", { email, password })
  .pipe(
    tap((response) => {
      localStorage.setItem("ebook-access-token", response.token);
    }),
  );
```

`tap` performs a side effect for every emitted value without changing it. Here it stores a returned JWT.

```typescript
this.bookService
  .getBooks()
  .pipe(finalize(() => this.loading.set(false)))
  .subscribe({
    next: (books) => this.books.set(books),
    error: () => this.errorMessage.set("Unable to load ebooks"),
  });
```

`finalize` runs after the Observable completes or errors. This guarantees that loading clears in both outcomes.

## 7. Send authorization headers

Protected API endpoints can require a bearer token:

```typescript
import { HttpHeaders } from "@angular/common/http";

const headers = new HttpHeaders({
  Authorization: `Bearer ${token}`,
});

this.http.get<Book[]>("/api/books", { headers });
```

In this course, `EbookApiService` obtains the token from `AuthService` and adds an `Authorization` header to protected requests.

A route guard should improve navigation, but it does not prove the API is secured. The API must validate the token on every protected endpoint.

## 8. Handle HTTP errors

The `error` handler can inspect status codes or API response bodies:

```typescript
error: (error) => {
  this.errorMessage.set(
    error.status === 401
      ? "Email or password is incorrect."
      : "Unable to complete the request.",
  );
};
```

An API may return plain text or JSON. Check the response shape used by the endpoint instead of assuming every error has the same body.

## 9. The request lifecycle

```text
Component validates form or event
  -> Component calls an injected service method
  -> Service creates an HttpClient request
  -> Subscriber waits for next or error
  -> finalize clears loading state
  -> Component stores the result in signals
  -> Template renders success or error content
```

Keep HTTP details in the service, while page components handle UI state and reactively subscribe to the returned Observable.

## Small exercise

Create a small `WeatherService` or `BookService` using `HttpClient`.

1. Inject `HttpClient` into an `@Injectable` service.
2. Return an observable from a `getBooks()` GET request.
3. Add `loading = signal(true)` and `errorMessage = signal("")` to a component.
4. Subscribe with `next` and `error` handlers, or use `finalize`.

**Check:** Loading clears after success or failure, the result is stored in a signal, and the template renders a success or error state. The API URL should match the server running in the setup module.

[Previous: Angular Services and Dependency Injection](05-services-di.md) | [Tutorial index](README.md) | [Next: Component Communication](07-component-communication.md)
