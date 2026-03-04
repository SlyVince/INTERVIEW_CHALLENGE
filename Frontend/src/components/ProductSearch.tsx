import React, { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Box, Paper, Typography } from '@mui/material';
import { searchProducts } from '../services/productSearchService';
import {
  searchProductsStart,
  searchProductsSuccess,
  searchProductsFailure,
} from '../redux/slices/productSearch.slice';
import { ProductStatus } from '../types/productSearch.types';
import { RootState } from '../redux/store';
import axios from 'axios';

/**
 * Product Search Component
 * 
 * TODO: Implement the complete component with:
 * 
 * 1. SEARCH FORM (using Material-UI components):
 *    - TextField for product name search
 *    - Select dropdown for status filter (All, Available, Discontinued, Coming Soon)
 *    - Search Button with icon
 * 
 * 2. STATE MANAGEMENT:
 *    - Connect to Redux store using useSelector
 *    - Get: products, loading, error from state
 *    - Local state for form inputs (searchTerm, status)
 * 
 * 3. SEARCH HANDLER:
 *    - Dispatch searchProductsStart()
 *    - Call searchProducts() service
 *    - Dispatch searchProductsSuccess() with results
 *    - Handle errors with searchProductsFailure()
 * 
 * 4. ERROR DISPLAY:
 *    - Show Alert component if error exists
 *    - Include close button to clear error
 * 
 * 5. LOADING STATE:
 *    - Show CircularProgress while loading
 *    - Center it in a Box component
 * 
 * 6. RESULTS TABLE:
 *    - TableContainer with Paper
 *    - Columns: Name, Description, Status, Manufacturer, Category, Actions
 *    - Map through products array to display rows
 *    - Use Chip component for status with color coding:
 *      * Available = success (green)
 *      * Discontinued = error (red)
 *      * Coming Soon = warning (orange)
 *    - Show empty state message when no results
 * 
 * Material-UI Components you'll need:
 * - TextField, Select, MenuItem, FormControl, InputLabel
 * - Button (with SearchIcon)
 * - Alert (for errors)
 * - CircularProgress (for loading)
 * - Table, TableHead, TableBody, TableRow, TableCell, TableContainer
 * - Chip (for status badges)
 * - Box, Paper, Typography
 */

const ProductSearch: React.FC = () => {
  const dispatch = useDispatch();
  
  // TODO: Connect to Redux store - get products, loading, error from state
  
  // TODO: Create local state for search inputs (searchTerm, status)
  
  // TODO: Implement handleSearch function
  
  // TODO: Implement handleStatusChange function

  return (
    <Box sx={{ padding: 3 }}>
      <Typography variant="h4" gutterBottom>
        Product Search
      </Typography>

      {/* TODO: Build search form with TextField, Select, and Button */}
      
      {/* TODO: Show error Alert if error exists */}
      
      {/* TODO: Show CircularProgress while loading */}
      
      {/* TODO: Build results table - show products or empty state */}
      
      <Paper sx={{ padding: 2 }}>
        <Typography variant="body2" color="textSecondary" align="center">
          Component not yet implemented. Build the search form and results table here.
        </Typography>
      </Paper>
    </Box>
  );
};

export default ProductSearch;
