import { Routes } from '@angular/router';
import { ProductListComponent } from './components/product-list/product-list.component';
import { TransactionFormComponent } from './components/transaction-form/transaction-form.component';

export const routes: Routes = [
  { path: '', component: ProductListComponent },
  { path: 'transaction', component: TransactionFormComponent }
];
