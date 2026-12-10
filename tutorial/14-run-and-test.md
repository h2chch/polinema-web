# Module 14: Run and Test

[Previous: Navigation](13-navigation.md) | [Tutorial index](README.md)

## 12. Build and run

From the new `EbookClient` folder:

```powershell
npm run build
npm start -- --port 4201
```

Open [http://localhost:4201](http://localhost:4201). Keep the API running on port 5000. Use `localhost`, not `127.0.0.1`: the supplied API's CORS policy allows `http://localhost:4200` and `http://localhost:4201` specifically. If port 4201 is occupied, use port 4200 if available. A different port requires the API's CORS configuration to allow that origin and the API to be restarted.

## 13. Try the application

1. Log in as `student@polinema.edu` with password `polinema123`, or register and then log in.
2. Open **Ebook collection** and select a book.
3. Select **Borrow ebook**, then open **My borrowed books**.
4. Select **Return ebook** and confirm the book disappears from the loan list.
5. Log out, open **Forgot password?**, and request a reset for an existing account. For this demo the returned token fills the form; enter a new password and submit. Log in with the new password.

Use Swagger at `http://localhost:5000/swagger` to inspect API responses independently. Restarting the API clears all in-memory changes.

## Troubleshooting

- **.NET project cannot run:** Install the .NET 9 SDK, reopen the terminal, and check `dotnet --list-sdks`. Check whether port 5000 is already in use.
- **Angular CLI reports an unsupported Node version:** Install a version compatible with Angular 22.3.0, such as Node 24.15+ within the 24.x line, then reopen the terminal and run `npm install` again.
- **Browser CORS error:** Check that the client origin is `http://localhost:4201` or `http://localhost:4200` and the API runs on port 5000.
- **401 after a restart or after a token expires:** Log out and log in again. The guard checks only whether a token is present; the API validates it.
- **JWT error `IDX10720`:** The API's HS256 key must be at least 32 bytes. The supplied demo configuration has a 32-byte key; changing it invalidates existing tokens.
- **`No pipe found with name date`:** Ensure `DatePipe` is imported from `@angular/common` and included in the component's `imports`.
- **Required `id` input is unavailable:** Ensure `withComponentInputBinding()` is configured and read `id()` after the router binds it, such as in `ngOnChanges`.

## Security limitations

This is a tutorial, not production authentication. It uses an in-memory store, a demo signing key, reset tokens in API responses, and JWTs in `localStorage`. Production systems need HTTPS, secure secret management, appropriate token storage, secure reset delivery, rate limiting, and server-side authorization. Client-side route guards do not secure an API.

[Previous: Navigation](13-navigation.md) | [Tutorial index](README.md)
