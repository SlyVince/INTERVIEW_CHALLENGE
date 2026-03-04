import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { ProductSearchState, ProductSummary, ProductStatus } from '../../types/productSearch.types';

/**
 * Redux slice for Product Search feature
 * TODO: Implement the slice with actions and reducers
 * 
 * Required actions:
 * - setSearchTerm: Update search term filter
 * - setStatus: Update status filter
 * - setPageNumber: Update current page
 * - searchProductsStart: Set loading state when search begins
 * - searchProductsSuccess: Store results when search succeeds
 * - searchProductsFailure: Store error when search fails
 * - clearError: Clear error message
 */

const initialState: ProductSearchState = {
  products: [],
  totalCount: 0,
  loading: false,
  error: null,
  filters: {
    searchTerm: '',
    status: 'All',
    pageNumber: 1,
    pageSize: 10,
  },
};

const productSearchSlice = createSlice({
  name: 'productSearch',
  initialState,
  reducers: {
    // TODO: Implement reducers
    // Example structure:
    
    setSearchTerm: (state, action: PayloadAction<string>) => {
      // TODO: Update search term and reset to page 1
    },

    setStatus: (state, action: PayloadAction<ProductStatus>) => {
      // TODO: Update status filter and reset to page 1
    },

    setPageNumber: (state, action: PayloadAction<number>) => {
      // TODO: Update page number
    },

    searchProductsStart: (state) => {
      // TODO: Set loading true, clear errors
    },

    searchProductsSuccess: (state, action: PayloadAction<{ products: ProductSummary[]; totalCount: number }>) => {
      // TODO: Set loading false, store results
    },

    searchProductsFailure: (state, action: PayloadAction<string>) => {
      // TODO: Set loading false, store error
    },

    clearError: (state) => {
      // TODO: Clear error message
    },
  },
});

export const productSearchReducer = productSearchSlice.reducer;
export const {
  setSearchTerm,
  setStatus,
  setPageNumber,
  searchProductsStart,
  searchProductsSuccess,
  searchProductsFailure,
  clearError,
} = productSearchSlice.actions;
