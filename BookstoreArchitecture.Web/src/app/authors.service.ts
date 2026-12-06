import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Book } from './books.service';

export interface Author {
  id: string;
  firstName: string;
  lastName: string;
  age: number;
  books: Book[];
}

export interface AuthorCreateRequest {
  firstName: string;
  lastName: string;
  age: number;
}

@Injectable({ providedIn: 'root' })
export class AuthorsService {
  private readonly http = inject(HttpClient);
  private readonly authorsUrl = '/authors';

  getAuthors(): Observable<Author[]> {
    return this.http.get<Author[]>(this.authorsUrl);
  }

  createAuthor(author: AuthorCreateRequest): Observable<Author> {
    return this.http.post<Author>(this.authorsUrl, author);
  }
}
