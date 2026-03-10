# Frontend Developer Technical Interview Challenge

> **👥 Interviewer?** See `INTERVIEWER_QUICK_START.md` first!

**Duration:** 90 minutes  
**Focus:** React (TypeScript) + Redux + Material-UI  
**Note:** Backend API is fully implemented and running - focus on frontend only

---

## 🚀 Getting Started

### Prerequisites
- Node.js 18+ installed
- Code editor (VS Code recommended)
- Backend API is already running on http://localhost:5000

### Setup & Running

**Verify Backend**
```powershell
cd Backend-Complete
dotnet restore
dotnet build
dotnet run

# Open in browser to verify API is working
http://localhost:5000/api/health
# Should show: "Product Search API is running! ✅"

# View API documentation
http://localhost:5000/swagger
```

**Frontend (You will build this):**
```powershell
cd Frontend
npm install
npm run dev
# App will be available at: http://localhost:3000
```

### Verify Setup
1. ✅ Backend health check: http://localhost:5000/api/health
2. ✅ Swagger docs: http://localhost:5000/swagger
3. ✅ Frontend dev server: http://localhost:3000

---

## Objective

Build a **Product Search and Filter** interface that calls a fully-implemented backend API. This challenge tests your ability to:
- Create a React component with Redux state management
- Integrate with a REST API using proper TypeScript types
- Build responsive UI with Material-UI components
- Handle loading states, errors, and edge cases
- Follow existing code patterns and conventions

---

## Tech Stack

### Frontend (You Build This)
- React 18+ with TypeScript
- Redux Toolkit for state management
- Material-UI for components
- Axios for API calls

### Backend (Already Complete)
- .NET 8 Web API
- FastEndpoints framework
- Mock data with 12 product records
- Full validation and error handling

---

## 🔌 Available API

### Health Check Endpoint
```
GET http://localhost:5000/api/health
Response: "Product Search API is running! ✅"
```

### Search Products Endpoint
```
POST http://localhost:5000/api/products/search
Content-Type: application/json

Request Body:
{
  "searchTerm": "Wireless",   // Optional: Filter by name (contains, case-insensitive)
  "status": "Available",      // Optional: "Available" | "Discontinued" | "Coming Soon"
  "pageNumber": 1,           // Optional: Default 1
  "pageSize": 10             // Optional: Default 10, Max 100
}

Response (200 OK):
{
  "products": [
    {
      "id": "PRD-001",
      "name": "Wireless Keyboard",
      "description": "Ergonomic wireless keyboard with mechanical switches",
      "status": "Available",
      "manufacturer": "TechCorp",
      "category": "Electronics"
    }
  ],
  "totalCount": 1,
  "pageNumber": 1,
  "pageSize": 10
}
```

### Validation Rules (Implemented)
- `pageSize`: Must be 1-100
- `pageNumber`: Must be >= 1
- `status`: Must be "Available", "Discontinued", or "Coming Soon"
- `searchTerm`: Must be >= 2 characters (if provided)

### Mock Data Available
The API contains 12 product records:
- 6 Available products
- 3 Discontinued products
- 3 Coming Soon products

You can test different scenarios using the Swagger UI: http://localhost:5000/swagger

---

## Challenge Requirements

### Part 1: Redux State Management (15 mins)

**Task:** Implement the Redux slice for product search state.

**Location:** `Frontend/src/redux/slices/productSearch.slice.ts`

**Requirements:**

Implement these 7 reducer functions:
```typescript
setSearchTerm(state, action)          // Update search term filter
setStatus(state, action)              // Update status filter
setPageNumber(state, action)          // Update current page
searchProductsStart(state)            // Set loading=true, clear errors
searchProductsSuccess(state, action)  // Store results, set loading=false
searchProductsFailure(state, action)  // Store error, set loading=false
clearError(state)                     // Clear error message
```

**What we're looking for:**
- Proper immutable state updates
- Correct action payload typing
- Resetting page number when filters change
- Clean, organized reducer logic

---

### Part 2: API Service Layer (5 mins)

**Task:** Implement the API service to call the backend search endpoint.

**Location:** `Frontend/src/services/productSearchService.ts`

**Requirements:**

Implement the `searchProducts()` function:
```typescript
export const searchProducts = async (params: SearchProductsParams): Promise<SearchProductsResponse> => {
  // Make POST request to http://localhost:5000/api/products/search
  // Return the response data
};
```

**What we're looking for:**
- Correct HTTP method (POST)
- Proper TypeScript typing
- Basic error handling

---

### Part 3: React Component (55 mins)

**Task:** Build the complete product search interface.

**Location:** `Frontend/src/components/ProductSearch.tsx`

**Requirements:**

1. **Search Form:**
   - Text input for product name search (Material-UI TextField)
   - Dropdown for status filter: All, Available, Discontinued, Coming Soon (Material-UI Select)
   - Search button with loading indicator (Button + CircularProgress)
   - Clear filters button

2. **Results Display:**
   - Table showing: Name, Description, Status, Manufacturer, Category
   - Status displayed as colored chips:
     - Green for Available
     - Red for Discontinued
     - Orange for Coming Soon
   - Loading state (show spinner while fetching)
   - Empty state (message when no results)
   - Error state (display error messages)

3. **Pagination:**
   - Material-UI TablePagination component
   - Show total count of results
   - Allow changing page number
   - Allow changing rows per page (10, 25, 50)

4. **Event Handlers:**
   - Search button triggers API call
   - Clear button resets all filters
   - Page changes update results
   - Rows-per-page changes update results

**What we're looking for:**
- Proper Redux integration (useSelector, useDispatch)
- Clean component structure
- TypeScript usage (no `any` types)
- Material-UI components used correctly
- All loading/error/empty states handled
- Good user experience

---

## 📚 Implementation Guide

For detailed step-by-step instructions, see `Frontend/IMPLEMENTATION_GUIDE.md`

**Recommended order:**
1. Start with Redux slice (15 mins)
2. Implement API service (5 mins)  
3. Build the component (55 mins)
   - Search form first
   - Then results table
   - Finally pagination
4. Test and refine (5-10 mins)

---

## 💡 Tips for Success

- Read all requirements before coding
- Test incrementally - don't wait until the end
- Use the Swagger UI to understand the API responses
- All TypeScript types are already defined in `productSearch.types.ts`
- Redux store is already configured - just implement the reducers
- Handle edge cases: empty search, no results, API errors
- TypeScript strict mode is enabled - avoid using `any`

---

## 📝 Evaluation Criteria

You'll be evaluated on:

**Redux State Management:**
- All reducers implemented correctly
- Proper immutable state updates
- Correct action payload handling
- Error state management

**API Integration:**
- Correct POST request implementation
- Proper TypeScript types used
- Error handling
- Response data handling

**Component Implementation:**
- Search form functionality
- Results table display
- Pagination working correctly
- Loading/error/empty states
- Material-UI components used properly

**Code Quality:**
- Clean, organized code
- TypeScript best practices
- Component structure
- No console errors

Good luck! 🚀

---

## 🔍 Testing Your Implementation

### Manual Testing Checklist

**Search functionality:**
- [ ] Search for "Wireless" returns matching products
- [ ] Search for "Chair" returns matching products
- [ ] Empty search returns all products

**Filter functionality:**
- [ ] Filter by "Available" shows only available products (6 results)
- [ ] Filter by "Discontinued" shows only discontinued products (3 results)
- [ ] Filter by "Coming Soon" shows only coming soon products (3 results)
- [ ] "All" status shows all products (12 results)

**Combined filters:**
- [ ] Search + status filter works correctly
- [ ] Results update when filters change

**Pagination:**
- [ ] Page navigation works (next/previous)
- [ ] Rows per page selection works (10, 25, 50)
- [ ] Total count displays correctly

**States:**
- [ ] Loading spinner shows while fetching
- [ ] Error message displays if API fails
- [ ] Empty state shows when no results match
- [ ] Clear button resets all filters

---

## ❓ Questions During the Challenge?

Feel free to ask:
- ✅ Clarifying questions about requirements
- ✅ Questions about the API response format
- ✅ Environment/setup issues

Try to solve on your own:
- ❌ Implementation details (show us your approach)
- ❌ Debugging your code (show us your debugging process)

---

## 📤 At the End

Be prepared to:
1. **Demo your solution** - Show it working (or explain blockers)
2. **Walk through your code** - Explain key decisions  
3. **Discuss improvements** - What would you add with more time?
4. **Answer questions** - Architecture, patterns, testing approach

---

## Good Luck!

Remember: We're interested in your **thought process**, **code quality**, and **problem-solving approach** more than a perfect solution. If you get stuck, explain your approach and what you'd do next.
