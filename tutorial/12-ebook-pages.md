# Module 12: Ebook Pages

[Previous: Authentication Pages](11-authentication-pages.md) | [Tutorial index](README.md) | [Next: Navigation](13-navigation.md)

## 9. Create the ebook pages

### Ebook collection

Create `src/app/pages/book-list.page.ts`:

```typescript
import { Component, inject, signal } from "@angular/core";
import { RouterLink } from "@angular/router";
import { finalize } from "rxjs";
import { EbookApiService } from "../ebook-api.service";
import { Book } from "../models";

@Component({
  imports: [RouterLink],
  template: `
    <h2>Ebook collection</h2>
    @if (loading()) {
      <p>Loading ebooks...</p>
    }
    @if (errorMessage()) {
      <p role="alert">{{ errorMessage() }}</p>
    }
    @if (!loading() && !errorMessage() && books().length === 0) {
      <p>No ebooks are currently listed.</p>
    }
    <ul>
      @for (book of books(); track book.id) {
        <li>
          <a [routerLink]="['/books', book.id]">{{ book.title }}</a>
          by {{ book.author }} ({{ book.availableCopies }} available)
        </li>
      }
    </ul>
  `,
})
export class BookListPage {
  private readonly api = inject(EbookApiService);
  books = signal<Book[]>([]);
  loading = signal(true);
  errorMessage = signal("");

  constructor() {
    this.api
      .getBooks()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (books) => this.books.set(books),
        error: () =>
          this.errorMessage.set(
            "Unable to load ebooks. Log in again if your token expired.",
          ),
      });
  }
}
```

`finalize` clears loading on completion, error, or unsubscription. Read signals with parentheses, for example `books()`.

### Ebook details and borrowing

Create `src/app/pages/book-detail.page.ts`:

```typescript
import { Component, OnChanges, inject, input, signal } from "@angular/core";
import { RouterLink } from "@angular/router";
import { finalize } from "rxjs";
import { EbookApiService } from "../ebook-api.service";
import { Book } from "../models";

@Component({
  imports: [RouterLink],
  template: `
    <p><a routerLink="/books">Back to ebook collection</a></p>
    @if (loading()) {
      <p>Loading ebook...</p>
    }
    @if (book(); as selectedBook) {
      <h2>{{ selectedBook.title }}</h2>
      <p>By {{ selectedBook.author }}</p>
      <p>{{ selectedBook.description }}</p>
      <p>
        {{ selectedBook.availableCopies }} of
        {{ selectedBook.totalCopies }} copies available
      </p>
      <button
        type="button"
        (click)="borrow()"
        [disabled]="borrowing() || selectedBook.availableCopies < 1"
      >
        Borrow ebook
      </button>
    }
    @if (statusMessage()) {
      <p role="status">
        {{ statusMessage() }}
        <a routerLink="/my/loans">View my borrowed books</a>
      </p>
    }
    @if (errorMessage()) {
      <p role="alert">{{ errorMessage() }}</p>
    }
  `,
})
export class BookDetailPage implements OnChanges {
  private readonly api = inject(EbookApiService);
  readonly id = input.required<string>();
  book = signal<Book | null>(null);
  loading = signal(true);
  borrowing = signal(false);
  statusMessage = signal("");
  errorMessage = signal("");

  ngOnChanges(): void {
    this.statusMessage.set("");
    this.loadBook();
  }

  private loadBook(): void {
    this.loading.set(true);
    this.errorMessage.set("");
    this.book.set(null);
    this.api
      .getBook(Number(this.id()))
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (book) => this.book.set(book),
        error: () =>
          this.errorMessage.set("Ebook not found or unable to load it."),
      });
  }

  borrow(): void {
    const book = this.book();
    if (!book) return;
    this.errorMessage.set("");
    this.statusMessage.set("");
    this.borrowing.set(true);
    this.api
      .borrowBook(book.id)
      .pipe(finalize(() => this.borrowing.set(false)))
      .subscribe({
        next: () => {
          this.statusMessage.set("This ebook is now in your borrowed books.");
          this.loadBook();
        },
        error: (error) =>
          this.errorMessage.set(
            typeof error.error === "string"
              ? error.error
              : "Unable to borrow this ebook.",
          ),
      });
  }
}
```

`ngOnChanges` runs after Angular binds the route input, and when that input changes. Do not call `this.id()` in the constructor: the required input is not available yet.

### Borrowed books and returns

Create `src/app/pages/borrowed-books.page.ts`:

```typescript
import { DatePipe } from "@angular/common";
import { Component, inject, signal } from "@angular/core";
import { finalize } from "rxjs";
import { EbookApiService } from "../ebook-api.service";
import { BorrowedBook } from "../models";

@Component({
  imports: [DatePipe],
  template: `
    <h2>My borrowed books</h2>
    @if (loading()) {
      <p>Loading borrowed books...</p>
    }
    @if (errorMessage()) {
      <p role="alert">{{ errorMessage() }}</p>
    }
    @if (!loading() && !errorMessage() && books().length === 0) {
      <p>You have no borrowed ebooks.</p>
    }
    <ul>
      @for (book of books(); track book.id) {
        <li>
          <h3>{{ book.title }}</h3>
          <p>Borrowed: {{ book.borrowedAt | date }}</p>
          <p>Due: {{ book.dueAt | date }}</p>
          <button
            type="button"
            (click)="returnBook(book)"
            [disabled]="returningBookId() === book.bookId"
          >
            Return ebook
          </button>
        </li>
      }
    </ul>
  `,
})
export class BorrowedBooksPage {
  private readonly api = inject(EbookApiService);
  books = signal<BorrowedBook[]>([]);
  loading = signal(true);
  errorMessage = signal("");
  returningBookId = signal<number | null>(null);

  constructor() {
    this.loadBooks();
  }

  private loadBooks(): void {
    this.loading.set(true);
    this.errorMessage.set("");
    this.api
      .getMyBorrowedBooks()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (books) => this.books.set(books),
        error: () => this.errorMessage.set("Unable to load borrowed books."),
      });
  }

  returnBook(book: BorrowedBook): void {
    this.errorMessage.set("");
    this.returningBookId.set(book.bookId);
    this.api
      .returnBook(book.bookId)
      .pipe(finalize(() => this.returningBookId.set(null)))
      .subscribe({
        next: () => this.loadBooks(),
        error: (error) =>
          this.errorMessage.set(
            typeof error.error === "string"
              ? error.error
              : "Unable to return this ebook.",
          ),
      });
  }
}
```

Import `DatePipe` in the component to use `| date`. On successful return, the component reloads the current user's loans.

[Previous: Authentication Pages](11-authentication-pages.md) | [Tutorial index](README.md) | [Next: Navigation](13-navigation.md)
