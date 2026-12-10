# Module 7: Component Communication

[Previous: HTTP and RxJS](06-http-rxjs.md) | [Tutorial index](README.md) | [Next: Routing](08-routing.md)

## 1. Why components communicate

A larger Angular page is usually divided into components. One component may own data, while another renders that data or handles a user action.

Angular components communicate through:

- **Inputs:** pass data from a parent to a child;
- **Outputs:** send events from a child to a parent;
- **Signals:** share reactive state owned by a component or service;
- **Services:** coordinate state or behavior used across unrelated components.

Choose the smallest communication mechanism that fits the component relationship.

## 2. Pass data with inputs

The Angular `input()` function declares a component input:

```typescript
import { Component, input } from "@angular/core";

@Component({
  selector: "app-book-card",
  template: `
    <h3>{{ book().title }}</h3>
    <p>{{ book().author }}</p>
  `,
})
export class BookCardComponent {
  readonly book = input.required<Book>();
}
```

`input.required<Book>()` declares that the parent must provide a `Book`. Read the input value in the template or class with `book()`.

A parent component passes the value as a property:

```html
<app-book-card [book]="selectedBook" />
```

Use inputs for data that flows down from parent to child.

## 3. Use input change behavior carefully

An input signal is read-only. The child should not replace or mutate the object passed by the parent.

For route inputs, Angular also supports component input binding:

```typescript
readonly id = input.required<string>();

ngOnChanges(): void {
  this.loadBook(Number(this.id()));
}
```

`ngOnChanges` runs when an Angular input changes. It is useful for loading new route data after a route parameter changes.

## 4. Send events with outputs

A child sends an event through `output()`:

```typescript
import { Component, output } from "@angular/core";

@Component({
  template: ` <button type="button" (click)="borrow()">Borrow ebook</button> `,
})
export class BorrowButtonComponent {
  readonly borrowed = output<number>();

  borrow(): void {
    this.borrowed.emit(42);
  }
}
```

`output<number>()` declares that the event emits a number. `emit(value)` sends the event to the parent.

The parent listens with a matching event binding:

```html
<app-borrow-button (borrowed)="handleBorrow($event)" />
```

Use outputs for actions or notifications that flow up from child to parent.

## 5. Two-way binding

A component can expose paired input and output names for two-way binding. Angular uses the pattern `name` plus `nameChange`.

```typescript
readonly selectedBookId = model<number | null>(null);
```

```html
<app-book-picker [(selectedBookId)]="bookId" />
```

`model()` supports writing from the child and parent binding. Use it only when the value represents a genuinely shared control state, not for unrelated commands or HTTP operations.

## 6. Communication with a service

Unrelated components should usually communicate through a shared service rather than passing values through many intermediate components.

```typescript
import { Injectable, signal } from "@angular/core";

@Injectable({ providedIn: "root" })
export class StatusService {
  readonly message = signal("");

  show(message: string): void {
    this.message.set(message);
  }
}
```

One component writes the service signal:

```typescript
readonly status = inject(StatusService);

completeBorrow(): void {
  this.status.show("The ebook is now borrowed.");
}
```

Another component reads it:

```typescript
readonly status = inject(StatusService);
```

```html
@if (status.message()) {
<p role="status">{{ status.message() }}</p>
}
```

A shared signal works well for application state used by multiple components. It should not replace every parent-child input and output relationship.

## 7. Choose the communication pattern

| Relationship                                         | Prefer                                                      |
| ---------------------------------------------------- | ----------------------------------------------------------- |
| Parent passes a value to a child                     | `input()`                                                   |
| Child reports an action or value to a parent         | `output()`                                                  |
| A control modifies a shared value in both directions | `model()`                                                   |
| Unrelated components share application state         | Injected service and signals                                |
| A child needs to retrieve data                       | Injected service, but the parent can also own loading state |

Avoid relying on DOM queries or direct component references for normal communication. Angular bindings make data flow explicit and easier to debug.

## 8. Apply the pattern to the ebook app

The existing tutorial often keeps communication simpler:

- page components receive route values through component input binding;
- page components call injected services;
- services own HTTP requests and shared authentication state;
- components update signals for loading, success, and error state;
- template bindings render the state and listen for button events.

This keeps route pages independent while sharing HTTP and authentication behavior through services.

## Small exercise

Create a parent-child book card relationship.

1. Create `BookCardComponent` with a required `book` input.
2. Render the book title and author in the child template.
3. Add an `borrowed` output and emit the book ID when a button is selected.
4. Add the child to a parent and handle `(borrowed)="handleBorrow($event)"`.

**Check:** The parent sends the book down through the input, and the child sends the ID back through the output. The parent stores a status message or updates a signal in `handleBorrow`.

[Previous: HTTP and RxJS](06-http-rxjs.md) | [Tutorial index](README.md) | [Next: Routing](08-routing.md)
