/**
 * TypeScript types for Product Search feature
 */

export interface ProductSummary {
  id: string;
  name: string;
  description: string;
  status: 'Available' | 'Discontinued' | 'Coming Soon';
  manufacturer: string;
  category: string;
}

export interface SearchProductsRequest {
  searchTerm?: string;
  status?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface SearchProductsResponse {
  products: ProductSummary[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export type ProductStatus = 'Available' | 'Discontinued' | 'Coming Soon' | 'All';

export interface ProductSearchState {
  products: ProductSummary[];
  totalCount: number;
  loading: boolean;
  error: string | null;
  filters: {
    searchTerm: string;
    status: ProductStatus;
    pageNumber: number;
    pageSize: number;
  };
}
