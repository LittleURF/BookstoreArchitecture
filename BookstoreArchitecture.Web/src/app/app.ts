import { DecimalPipe } from '@angular/common';
import { Component, OnInit, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Author, AuthorCreateRequest, AuthorsService } from './authors.service';
import { Book, BookCreateRequest, BooksService } from './books.service';

@Component({
  selector: 'app-root',
  imports: [DecimalPipe, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App implements OnInit {
  protected readonly books = signal<Book[]>([]);
  protected readonly authors = signal<Author[]>([]);
  protected readonly selectedBook = signal<Book | null>(null);
  protected readonly loading = signal(true);
  protected readonly authorsLoading = signal(true);
  protected readonly saving = signal(false);
  protected readonly savingAuthor = signal(false);
  protected readonly deletingBookId = signal<string | null>(null);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly successMessage = signal<string | null>(null);

  protected newBook: BookCreateRequest = this.emptyBook();
  protected newAuthor: AuthorCreateRequest = this.emptyAuthor();

  constructor(
    private readonly booksService: BooksService,
    private readonly authorsService: AuthorsService,
  ) {}

  ngOnInit(): void {
    this.loadBooks();
    this.loadAuthors();
  }

  protected loadBooks(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.booksService.getBooks().subscribe({
      next: (books) => {
        this.books.set(books);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.errorMessage.set(this.getErrorMessage(error));
        this.loading.set(false);
      },
    });
  }

  protected showDetails(id: string): void {
    this.errorMessage.set(null);
    this.booksService.getBook(id).subscribe({
      next: (book) => this.selectedBook.set(book),
      error: (error: unknown) => this.errorMessage.set(this.getErrorMessage(error)),
    });
  }

  protected loadAuthors(): void {
    this.authorsLoading.set(true);

    this.authorsService.getAuthors().subscribe({
      next: (authors) => {
        this.authors.set(authors);
        this.authorsLoading.set(false);
      },
      error: (error: unknown) => {
        this.errorMessage.set(this.getErrorMessage(error));
        this.authorsLoading.set(false);
      },
    });
  }

  protected closeDetails(): void {
    this.selectedBook.set(null);
  }

  protected addBook(form: NgForm): void {
    if (form.invalid || this.saving() || this.authors().length === 0) {
      return;
    }

    const request = { ...this.newBook, title: this.newBook.title.trim() };
    this.saving.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.booksService.createBook(request).subscribe({
      next: (book) => {
        this.books.update((books) => [...books, book]);
        this.authors.update((authors) =>
          authors.map((author) =>
            author.id === book.authorId ? { ...author, books: [...author.books, book] } : author,
          ),
        );
        this.newBook = this.emptyBook();
        form.resetForm(this.newBook);
        this.saving.set(false);
        this.successMessage.set(`“${book.title}” was added to the shelf.`);
      },
      error: (error: unknown) => {
        this.errorMessage.set(this.getErrorMessage(error));
        this.saving.set(false);
      },
    });
  }

  protected addAuthor(form: NgForm): void {
    if (form.invalid || this.savingAuthor()) {
      return;
    }

    const request = {
      ...this.newAuthor,
      firstName: this.newAuthor.firstName.trim(),
      lastName: this.newAuthor.lastName.trim(),
    };
    this.savingAuthor.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.authorsService.createAuthor(request).subscribe({
      next: (author) => {
        this.authors.update((authors) => [...authors, author]);
        this.newAuthor = this.emptyAuthor();
        form.resetForm(this.newAuthor);
        this.savingAuthor.set(false);
        this.successMessage.set(`${author.firstName} ${author.lastName} was added to the authors.`);
      },
      error: (error: unknown) => {
        this.errorMessage.set(this.getErrorMessage(error));
        this.savingAuthor.set(false);
      },
    });
  }

  protected deleteBook(book: Book): void {
    if (this.deletingBookId() || !window.confirm(`Delete “${book.title}” from the collection?`)) {
      return;
    }

    this.deletingBookId.set(book.id);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.booksService.deleteBook(book.id).subscribe({
      next: () => {
        this.books.update((books) => books.filter((item) => item.id !== book.id));
        this.authors.update((authors) =>
          authors.map((author) =>
            author.id === book.authorId
              ? { ...author, books: author.books.filter((item) => item.id !== book.id) }
              : author,
          ),
        );
        if (this.selectedBook()?.id === book.id) {
          this.selectedBook.set(null);
        }
        this.deletingBookId.set(null);
        this.successMessage.set(`“${book.title}” was removed from the shelf.`);
      },
      error: (error: unknown) => {
        this.errorMessage.set(this.getErrorMessage(error));
        this.deletingBookId.set(null);
      },
    });
  }

  private emptyBook(): BookCreateRequest {
    return { title: '', pageCount: 1, price: 0.01, currencyCode: 'USD', authorId: '' };
  }

  private emptyAuthor(): AuthorCreateRequest {
    return { firstName: '', lastName: '', age: 18 };
  }

  protected authorName(authorId: string | null): string {
    const author = this.authors().find((item) => item.id === authorId);
    return author ? `${author.firstName} ${author.lastName}` : 'Author not assigned';
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      const problem = error.error as { title?: string; detail?: string } | null;
      return problem?.detail ?? problem?.title ?? error.message;
    }

    return 'Something went wrong. Please try again.';
  }
}
