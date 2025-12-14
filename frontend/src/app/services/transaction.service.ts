import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TransactionCreate } from '../models/transaction.model';

@Injectable({ providedIn: 'root' })
export class TransactionService {

  private baseUrl = 'http://localhost:5233/api/transactions';

  constructor(private http: HttpClient) {}

  create(transaction: TransactionCreate) {
    return this.http.post(this.baseUrl, transaction);
  }
}
