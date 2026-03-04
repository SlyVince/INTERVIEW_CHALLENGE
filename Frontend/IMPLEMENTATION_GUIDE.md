# Frontend Implementation Guide

## Overview

This guide provides helpful patterns and Material-UI component references for building the product search interface. Use it for guidance, but implement your own solution to demonstrate your skills.

---

## File Structure
```
Frontend/
├── components/
│   └── ProductSearch.tsx              ← Build the main component here
├── redux/
│   └── slices/
│       └── productSearch.slice.ts     ← Implement reducers here
├── services/
│   └── productSearchService.ts        ← Implement API call here
└── types/
    └── productSearch.types.ts         ← Types are complete, just import them
```

---

## Recommended Implementation Order

**1. Redux Slice (15 mins)**
- Implement all 7 reducers
- Test: Can you dispatch actions and see state changes?

**2. API Service (5 mins)**
- Implement the searchProducts function
- Test: Can you call the API from browser console?

**3. Component (55 mins)**
- Build search form with inputs
- Connect to Redux state
- Implement search handler
- Display results table
- Add pagination
- Handle loading/error states

---

## Part 1: Redux Slice

### File: `redux/slices/productSearch.slice.ts`

**Reducers you need to implement:**

1. `setSearchTerm` - Updates the search term filter
   - Should also reset pageNumber to 1
   
2. `setStatus` - Updates the status filter
   - Should also reset pageNumber to 1
   
3. `setPageNumber` - Updates current page
   
4. `searchProductsStart` - Called when search begins
   - Set loading to true
   - Clear any errors
   
5. `searchProductsSuccess` - Called when search succeeds
   - Set loading to false
   - Store the products array
   - Store the total count
   
6. `searchProductsFailure` - Called when search fails
   - Set loading to false
   - Store error message
   - Clear products array
   
7. `clearError` - Clears error message

**Key concepts:**
- Redux Toolkit uses Immer, so you can "mutate" state directly
- Use `PayloadAction<T>` for type-safe action payloads
- Consider: Why reset pageNumber when filters change?

---

## Part 2: API Service

### File: `services/productSearchService.ts`

**What you need to implement:**

Function that:
- Makes a POST request to the search endpoint
- Sends the request parameters
- Returns the typed response data
- Handles errors appropriately

**API Details:**
- Endpoint: `http://localhost:5000/api/products/search`
- Method: POST
- Content-Type: application/json
- Request body: `SearchProductsRequest` object
- Response: `SearchProductsResponse` object

**Axios basics:**
```typescript
axios.post<ResponseType>(url, requestBody)
```

The response is in `response.data`.

---

## Part 3: React Component

### File: `components/ProductSearch.tsx`

**Component structure:**
1. Import necessary hooks and components
2. Connect to Redux (useSelector, useDispatch)
3. Local state for form inputs (useState)
4. Event handlers
5. JSX return with UI

### Connecting to Redux

**You need access to:**
- Current products list
- Total count (for pagination)
- Loading state
- Error message
- Current filters (pageNumber, pageSize)

**Hint:** Use `useSelector` with `RootState` type

**You need to dispatch:**
- Actions to update filters
- Actions for search lifecycle (start, success, failure)

**Hint:** Use `useDispatch` hook

### Local State

**Consider what needs to be in local component state vs Redux:**
- Form input values (searchTerm, status) - local or Redux?
- Think: When should these sync with Redux?

### Event Handlers

**handleSearch:**
- Dispatch "start" action
- Call the API service with current filter values
- On success: dispatch "success" action with results
- On error: dispatch "failure" action with error message
- Handle try/catch appropriately

**handleClear:**
- Reset local form inputs
- Reset Redux filters
- Maybe trigger a new search?

**handlePageChange:**
- Update page number in Redux
- Trigger new search with new page

**handleRowsPerPageChange:**
- Update page size in Redux
- Reset to page 1
- Trigger new search

### UI Components You'll Need

**Material-UI Components:**

**For the search form:**
- `TextField` - Text input
- `Select` with `MenuItem` - Dropdown
- `FormControl`, `InputLabel` - Dropdown wrapper
- `Button` - Search and clear buttons
- `Box` - Layout container
- `Paper` - Card-like container

**For displaying results:**
- `Table`, `TableHead`, `TableBody`, `TableRow`, `TableCell`, `TableContainer`
- `Chip` - For status badges with colors
- `Typography` - For text/messages
- `CircularProgress` - Loading spinner
- `Alert` - Error messages
- `TablePagination` - Pagination controls

**For icons:**
- `SearchIcon` from `@mui/icons-material/Search`

### Component States to Handle

**Loading State:**
- Show a spinner
- Maybe disable search button?
- Hide or show results?

**Error State:**
- Display error message clearly
- Allow user to dismiss it
- Maybe show a retry option?

**Empty State:**
- When no results match the search
- Show helpful message
- Suggest trying different filters

**Results State:**
- Display in a table
- Show all required columns
- Status as colored chip
- Make it readable and organized

### Status Chip Colors

Match the status to appropriate Chip colors:
- Available → success (green)
- Discontinued → error (red/orange)
- Coming Soon → warning (yellow/blue)

Chip component accepts a `color` prop.

### Pagination

**TablePagination component needs:**
- `count` - total number of items
- `page` - current page (0-indexed!)
- `rowsPerPage` - items per page
- `onPageChange` - handler for page changes
- `onRowsPerPageChange` - handler for page size changes

**Important:** TablePagination uses 0-based indexing, but your API might use 1-based!

---

## Testing Your Implementation

**Manual Testing Checklist:**

Search functionality:
- [ ] Can search by product name
- [ ] Search is case-insensitive
- [ ] Empty search returns all results

Filter functionality:
- [ ] Can filter by each status
- [ ] "All" status shows everything
- [ ] Combined search + filter works

States:
- [ ] Loading spinner shows while fetching
- [ ] Error displays if API fails
- [ ] Empty state shows when no results
- [ ] Results display correctly

Pagination:
- [ ] Can navigate between pages
- [ ] Can change rows per page
- [ ] Total count displays correctly
- [ ] Page resets when filters change

Data display:
- [ ] All columns show correct data
- [ ] Status shows as colored chip
- [ ] Table is readable and organized

---

## Common Material-UI Patterns

**TextField:**
```tsx
<TextField
  label="Label text"
  value={stateValue}
  onChange={(e) => setStateValue(e.target.value)}
  placeholder="Placeholder..."
/>
```

**Select:**
```tsx
<FormControl>
  <InputLabel>Label</InputLabel>
  <Select value={value} onChange={(e) => setValue(e.target.value)}>
    <MenuItem value="option1">Option 1</MenuItem>
    <MenuItem value="option2">Option 2</MenuItem>
  </Select>
</FormControl>
```

**Button:**
```tsx
<Button 
  variant="contained" 
  onClick={handler}
  startIcon={<SomeIcon />}
>
  Button Text
</Button>
```

**Table:**
```tsx
<TableContainer component={Paper}>
  <Table>
    <TableHead>
      <TableRow>
        <TableCell>Column 1</TableCell>
        <TableCell>Column 2</TableCell>
      </TableRow>
    </TableHead>
    <TableBody>
      {data.map((item) => (
        <TableRow key={item.id}>
          <TableCell>{item.value1}</TableCell>
          <TableCell>{item.value2}</TableCell>
        </TableRow>
      ))}
    </TableBody>
  </Table>
</TableContainer>
```

**Chip:**
```tsx
<Chip 
  label="Text" 
  color="success" // or "error", "warning", "info", "default"
  size="small"
/>
```

---

## Tips & Best Practices

**Redux:**
- Keep related state together in one slice
- Use typed actions for type safety
- Dispatch actions, don't mutate state directly outside reducers

**TypeScript:**
- Use the provided types from `productSearch.types.ts`
- Avoid `any` - use proper typing
- Type your event handlers correctly

**React:**
- Use functional components with hooks
- Keep components focused (single responsibility)
- Extract reusable pieces if needed

**Error Handling:**
- Always use try-catch for async operations
- Provide meaningful error messages to users
- Don't let errors crash the app

**UX:**
- Show loading states
- Handle empty results gracefully
- Make error messages clear and actionable
- Keep the UI responsive

**Performance:**
- Consider: Should search trigger on every keystroke?
- Think about debouncing expensive operations
- Only fetch when necessary

---

## Debugging Tips

**Redux not updating?**
- Check Redux DevTools
- Verify actions are being dispatched
- Ensure reducers are returning new state

**API not responding?**
- Check browser Network tab
- Verify backend is running on port 5000
- Check request payload format
- Look for CORS errors

**TypeScript errors?**
- Import types from `productSearch.types.ts`
- Use proper generic types with axios
- Type your action payloads correctly

**Components not rendering?**
- Check React DevTools
- Verify state values
- Console.log to debug data flow

---

## Extra Credit (If Time Permits)

- Debounced search (search as you type with delay)
- Keyboard shortcuts (Enter to search)
- Form validation with visual feedback
- Accessible ARIA labels
- Responsive design for mobile
- Clear individual filters
- Sort columns

---

Remember: The goal is to demonstrate your understanding of React, Redux, TypeScript, and Material-UI. Focus on clean, working code over perfect polish!
