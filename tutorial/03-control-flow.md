# Module 3: Angular Control Flow and Lists

[Previous: Signals and Computed Values](02-signals-computed.md) | [Tutorial index](README.md) | [Next: Angular Forms](04-forms.md)

## 1. Render content conditionally

Angular templates use control-flow blocks to decide which markup should be rendered.

```html
@if (loading()) {
<p>Loading ebooks...</p>
} @else {
<p>Ebooks loaded.</p>
}
```

The `@if` block reads the `loading` signal with `loading()`. It renders the loading paragraph while the signal is true and the alternate paragraph otherwise.

Multiple conditions can be connected with `@else if`:

```html
@if (loading()) {
<p>Loading...</p>
} @else if (errorMessage()) {
<p role="alert">{{ errorMessage() }}</p>
} @else {
<p>Ready</p>
}
```

Use `role="alert"` for visible errors so assistive technologies announce the message.

## 2. Render a list

Use `@for` to render one block of markup for every item in an array or signal:

```typescript
readonly books = signal<Book[]>([]);
```

```html
<ul>
  @for (book of books(); track book.id) {
  <li>
    <h3>{{ book.title }}</h3>
    <p>By {{ book.author }}</p>
  </li>
  } @empty {
  <li>No ebooks are currently listed.</li>
  }
</ul>
```

`book of books()` reads the current array and creates one block for each item. `track book.id` gives Angular a stable identity for each item. The `@empty` block renders only when the list has no items.

## 3. Track items with an identity

The `track` expression should identify an item uniquely and preferably without changing as the item is updated.

```html
@for (loan of borrowedBooks(); track loan.id) {
<article>{{ loan.title }}</article>
}
```

This example tracks database record IDs. Angular can reuse existing DOM elements when a list is reloaded or reordered instead of recreating every element.

Avoid using array indexes when items can be added, removed, or reordered. An item index is not stable when the list changes.

## 4. Use control flow with API state

UI components often combine loading, error, empty, and success states:

```html
@if (loading()) {
<p>Loading ebooks...</p>
} @if (errorMessage()) {
<p role="alert">{{ errorMessage() }}</p>
} @if (!loading() && !errorMessage() && books().length === 0) {
<p>No ebooks are currently listed.</p>
}

<ul>
  @for (book of books(); track book.id) {
  <li>{{ book.title }} - {{ book.availableCopies }} available</li>
  }
</ul>
```

The loading and error blocks can appear independently, so the success and empty states should also check `loading()` and `errorMessage()`.

## 5. Combine control flow with a computed value

Computed values are useful when control flow depends on derived state:

```typescript
readonly books = signal<Book[]>([]);
readonly availableBooks = computed(() =>
  this.books().filter((book) => book.availableCopies > 0)
);
```

```html
@if (availableBooks().length === 0) {
<p>No ebook copies are available.</p>
} @else { @for (book of availableBooks(); track book.id) {
<p>{{ book.title }}</p>
} }
```

The template reads derived state from `availableBooks` without maintaining a second list manually.

## 6. When to use control flow

Use `@if`, `@else`, and `@else if` for choosing markup based on component state. Use `@for` for repeated markup based on a collection. Use `@empty` when the collection should display a dedicated empty state.

This pattern keeps conditional UI close to the template while the component owns the state and derived values.

## Small exercise

Add a small ebook list block to a component template.

1. Create a `loading = signal(false)`, `errorMessage = signal("")`, and `books = signal<string[]>([])`.
2. Render a loading paragraph, an error paragraph, and an empty-state paragraph.
3. Set the three signals to try loading, error, empty, and success states.

**Check:** Exactly the appropriate content appears in each state. The list shows the string values with `@for` and track each item using a unique string or stable ID.

[Previous: Signals and Computed Values](02-signals-computed.md) | [Tutorial index](README.md) | [Next: Angular Forms](04-forms.md)
