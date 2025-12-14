import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TransactionCreate } from '../../models/transaction.model';
import { TransactionService } from '../../services/transaction.service';
import { ProductService } from '../../services/product.service';
import { Product } from '../../models/product.model';

@Component({
  selector: 'app-transaction-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './transaction-form.component.html'
})
export class TransactionFormComponent implements OnInit {

  products: Product[] = [];
 page = 1;
  pageSize = 1000;
  totalPages = 0;

  model: TransactionCreate = {
    transactionType: 'Purchase',
    productId: 0,
    quantity: 1,
    unitPrice: 0
  };

  constructor(
    private transactionService: TransactionService,
    private productService: ProductService
  ) {}

  ngOnInit(): void {
    this.productService.getProducts(this.page, this.pageSize).subscribe(res => {
      this.products = res.data;
    });
  }

  submit() {
    this.transactionService.create(this.model).subscribe({
      next: () => {
        alert('Transacción registrada');
        this.model = {
          transactionType: 'Purchase',
          productId: 0,
          quantity: 1,
          unitPrice: 0
        };
      },
      error: err => alert('Error al guardar la transacción: ' + err.message)
    });
  }
}
