import { configureStore } from '@reduxjs/toolkit';
import { productSearchReducer } from './slices/productSearch.slice';

export const store = configureStore({
  reducer: {
    productSearch: productSearchReducer,
  },
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
