import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../services/product.service';
import { Product } from '../../models/product.model';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './product-list.component.html'
})
export class ProductListComponent implements OnInit {

  products: Product[] = [];

  page = 1;
  pageSize = 10;
  totalPages = 0;

  newProduct: Partial<Product> = {
    name: '',
    price: 0,
    stock: 0
  };

  editing = false;
  model: Product | null = null;

  constructor(private productService: ProductService) {}

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.productService.getProducts(this.page, this.pageSize).subscribe({
      next: res =>{
        this.products = res.data;
        this.totalPages = res.totalPages;
      } ,

      error: err => console.error('Error cargando productos', err)
    });
  }

  next() {
    if (this.page < this.totalPages) {
      console.log("hola");
      this.page++;
      this.load();
    }
  }

  prev() {
    if (this.page > 1) {
      this.page--;
      this.load();
    }
  }

  create() {
    if (!this.newProduct.name) return alert('Nombre requerido');

    this.productService.createProduct(this.newProduct).subscribe(() => {
      this.newProduct = { name: '', price: 0, stock: 0 };
      this.load();
    });
  }

  edit(product: Product) {
    this.editing = true;
    this.model = { ...product };
  }

  save() {
    if (!this.model) return;

    this.productService.updateProduct(this.model).subscribe(() => {
      this.cancel();
      this.load();
    });
  }

  cancel() {
    this.editing = false;
    this.model = null;
  }

  remove(id: number) {
    if (!confirm('¿Eliminar producto?')) return;

    this.productService.deleteProduct(id).subscribe(() => {
      this.load();
    });
  }
}
