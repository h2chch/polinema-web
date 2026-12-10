# Module 2: Signals and Computed Values

[Previous: Angular Patterns](01-angular-patterns.md) | [Tutorial index](README.md) | [Next: Control Flow and Lists](03-control-flow.md)

## 1. What is component state?

A component often needs to remember values that change while the user interacts with the page:

- loading or submitting status;
- the result of an API request;
- validation and error messages;
- selected items;
- values derived from those items.

Angular signals provide a reactive way to store and update this state.

## 2. Create and read a signal

A signal holds a value and notifies Angular when the value changes.

```typescript
import { Component, signal } from "@angular/core";

@Component({
  template: `
    <p>{{ message() }}</p>
    <button type="button" (click)="updateMessage()">Update message</button>
  `,
})
export class ExampleComponent {
  readonly message = signal("Hello");

  updateMessage(): void {
    this.message.set("Welcome to Angular");
  }
}
```

- `signal("Hello")` creates a signal with the initial value `"Hello"`.
- `message()` reads the current value.
- `set(newValue)` replaces the current value.
- `(click)="updateMessage()"` calls a component method when the button is selected.

When a signal changes, Angular updates template expressions that depend on it. The component can therefore change state without manually selecting and modifying DOM elements.

## 3. Use set and update

Use `set` when the new value is known completely:

```typescript
loading.set(true);
errorMessage.set("Unable to load ebooks");
```

Use `update` when the new value depends on the previous value:

```typescript
readonly count = signal(0);

increase(): void {
  this.count.update((current) => current + 1);
}
```

The update function receives the current value and returns the next value. This is useful for counters and toggles.

## 4. Signals in this course

The ebook application uses signals for page state such as:

```typescript
readonly loading = signal(true);
readonly submitting = signal(false);
readonly errorMessage = signal("");
readonly books = signal<Book[]>([]);
```

A signal should represent state owned by the component. The API request and the HTTP call may belong to a service, but the page-specific result and loading state stay in the component.

## 5. Why computed values?

A `computed` signal derives a value from one or more other signals.

```typescript
import { Component, computed, signal } from "@angular/core";

@Component({
  template: `<p>{{ availableMessage() }}</p>`,
})
export class BookAvailabilityComponent {
  readonly availableCopies = signal(3);
  readonly borrowedCopies = signal(1);

  readonly totalCopies = computed(
    () => this.availableCopies() + this.borrowedCopies(),
  );

  readonly availableMessage = computed(() =>
    this.availableCopies() === 0
      ? "No copies are available"
      : `${this.availableCopies()} of ${this.totalCopies()} copies available`,
  );
}
```

Angular recalculates a computed value when one of its source signals changes. It also caches the result while the source values remain unchanged.

Use `computed` instead of storing both source state and a manually maintained copy:

```typescript
readonly books = signal<Book[]>([]);
readonly availableBooks = computed(() =>
  this.books().filter((book) => book.availableCopies > 0)
);
```

This prevents derived state from becoming out of sync. For example, if `books` changes, `availableBooks` derives the latest result automatically.

## 6. Read-only computed signals

Computed signals are read-only. Read their value with `availableBooks()`, but do not call `set` or `update` on them:

```typescript
const books = this.availableBooks();
```

Update the source signals, such as `books`, instead. The computed value will update after its dependencies change.

## Small exercise

Create a small component that tracks the number of borrowed and available ebook copies.

1. Add `availableCopies = signal(2)` and `borrowedCopies = signal(1)`.
2. Add `totalCopies = computed(() => this.availableCopies() + this.borrowedCopies())`.
3. Add a button that increases `borrowedCopies` and decreases `availableCopies`.

**Check:** The total stays constant, and the template updates immediately when either source signal changes. If you remove the `computed` value, manually adding two separate values should reveal why derived state can become out of sync.

[Previous: Angular Patterns](01-angular-patterns.md) | [Tutorial index](README.md) | [Next: Control Flow and Lists](03-control-flow.md)
