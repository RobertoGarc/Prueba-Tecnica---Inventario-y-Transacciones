export type TransactionType = 'Purchase' | 'Sale';

export interface TransactionCreate {
  transactionType: TransactionType;
  productId: number;
  quantity: number;
  unitPrice: number;
}
