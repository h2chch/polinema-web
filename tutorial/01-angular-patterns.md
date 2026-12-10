# Module 1: Angular Component and Service Patterns

[Previous: Create an Angular App](00-create-angular-app.md) | [Tutorial index](README.md) | [Next: Signals and Computed Values](02-signals-computed.md)

## 1. How Angular builds a user interface

Angular applications are organized into **components**. A component controls a focused piece of the interface and contains:

- a TypeScript class that manages behavior and state;
- an HTML template that describes what the component renders;
- metadata that registers the component and its dependencies.

In this course, the components are **standalone**. They do not require an NgModule declaration.

```typescript
import { Component, signal } from "@angular/core";

@Component({
  selector: "app-book-list",
  template: `
    <h2>Available ebooks</h2>
    <p>{{ status() }}</p>
  `,
})
export class BookListComponent {
  readonly status = signal("Loading ebooks...");
}
```

`@Component` connects the class to its template. `selector` is the HTML element name Angular uses for a component, while `template` contains the inline markup. This tutorial uses an inline template instead of a separate HTML file.

## 2. Import template features

Standalone components must import Angular features used by their templates. This tutorial imports directives and pipes explicitly.

```typescript
import { Component } from "@angular/core";
import { RouterLink } from "@angular/router";

@Component({
  imports: [RouterLink],
  template: `<a routerLink="/books">View ebooks</a>`,
})
export class NavigationComponent {}
```

`RouterLink` enables navigation links. Components that use `DatePipe`, for example, must import `DatePipe` from `@angular/common`.

## 3. Why use services

A **service** contains shared behavior or data access that does not belong exclusively to one component. Components should stay focused on:

- displaying state;
- collecting user input;
- calling methods;
- showing loading and error states.

Services can handle:

- HTTP requests;
- authentication state;
- shared configuration;
- reusable validation or formatting;

In this course, `AuthService` manages the token and login state, while `EbookApiService` communicates with the ASP.NET Core API.

```typescript
import { Injectable, inject } from "@angular/core";
import { HttpClient } from "@angular/common/http";

@Injectable({ providedIn: "root" })
export class ExampleService {
  private readonly http = inject(HttpClient);

  getBooks() {
    return this.http.get<unknown[]>("/api/books");
  }
}
```

`@Injectable({ providedIn: "root" })` makes the service available for dependency injection throughout the application. Angular creates and shares one service instance in the typical application scope.

## 4. Inject a service into a component

Components receive services with `inject` instead of creating them with `new`.

```typescript
import { Component, inject, signal } from "@angular/core";
import { ExampleService } from "./example.service";

@Component({
  template: `<p>{{ message() }}</p>`,
})
export class ExampleComponent {
  private readonly example = inject(ExampleService);
  readonly message = signal("");

  constructor() {
    this.example.getBooks().subscribe({
      next: (books) => this.message.set(`${books.length} ebooks found`),
      error: () => this.message.set("Unable to load ebooks"),
    });
  }
}
```

`inject` asks Angular for the service registered in the application. This pattern makes components easier to reuse and test because HTTP and other infrastructure remain outside the component class.

## 5. Follow the course pattern

The course uses this flow:

```text
Route
  -> Component renders the page
  -> Component calls a service
  -> Service sends an HTTP request
  -> API returns a response
  -> Component stores the result in a signal
  -> Template renders the result
```

The responsibility split is:

- **Component:** page behavior and UI state;
- **Service:** API access and shared application state;
- **Model:** TypeScript shape of a request or response;
- **Route:** maps a URL to a component;
- **Template:** renders state and handles user actions.

When deciding where code belongs, keep API calls and repeated application logic in services. Keep page-specific loading, form, and display state in components.

## Small exercise

Create a standalone `BookWelcomeComponent` in a temporary TypeScript file or experiment in the browser console.

1. Add a component class with a `title` property.
2. Add an inline template that renders `<h2>{{ title }}</h2>`.
3. Add a button and a `changeTitle()` method that updates the title.

**Check:** The component renders in the template, and selecting the button changes the heading. The title belongs in the component; it is not stored in a DOM element or service.

[Previous: Create an Angular App](00-create-angular-app.md) | [Tutorial index](README.md) | [Next: Signals and Computed Values](02-signals-computed.md)
