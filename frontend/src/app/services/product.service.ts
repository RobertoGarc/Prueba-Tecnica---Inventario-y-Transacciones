import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Product } from '../models/product.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private apiUrl = 'http://localhost:5117/api/products';

  constructor(private http: HttpClient) { }


createProduct(product: Partial<Product>): Observable<any> {
  return this.http.post(this.apiUrl, product);
}


 getProducts(page: number, pageSize: number) {
  return this.http.get<any>(
    `${this.apiUrl}?page=${page}&pageSize=${pageSize}`
  );
}


  updateProduct(product: Product): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${product.id}`, product);
  }

  deleteProduct(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
