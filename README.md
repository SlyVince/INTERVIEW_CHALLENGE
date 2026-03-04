# Full Stack Developer Technical Interview Challenge

> **👥 Interviewer?** See `INTERVIEWER_QUICK_START.md` first!  
> **🎨 Frontend-only candidate?** See `FRONTEND_ONLY_VARIANT.md`

**Duration:** 90 minutes  
**Focus:** React (TypeScript) + .NET Web API  
**Variant:** Full-Stack (both backend and frontend)  

---

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK installed
- Node.js 18+ installed
- Code editor (VS Code recommended)

### Setup & Running

**Backend:**
```powershell
cd Backend
dotnet restore
dotnet build
dotnet run
# API will be available at: http://localhost:5000
# Swagger UI: http://localhost:5000/swagger
```

**Frontend:**
```powershell
cd Frontend
npm install
npm run dev
# App will be available at: http://localhost:3000
```

### Verify Setup
1. Backend health check: http://localhost:5000/api/health
2. Swagger docs: http://localhost:5000/swagger
3. Frontend dev server: http://localhost:3000

---

## Objective

Build a **Product Search and Filter** feature that allows users to search for products by name and filter by status. This challenge tests your ability to:
- Create a React component with state management (Redux)
- Build a .NET minimal API endpoint using FastEndpoints
- Integrate frontend and backend with proper error handling
- Follow existing code patterns and conventions

---

## Tech Stack

### Frontend
- React 18+ with TypeScript
- Redux Toolkit for state management
- Material-UI for components
- Axios for API calls
- Formik + Yup for validation

### Backend
- .NET 8+ Minimal API
- FastEndpoints framework
- FluentValidation for request validation
- Dependency Injection

---

## Challenge Requirements

### Part 1: Backend API Endpoint (30-35 mins)

**Task:** Create a new endpoint `SearchProductsEndpoint` that accepts search criteria and returns filtered product results.

**Location:** Create in the provided starter files under `Backend/`

**Requirements:**
1. Create `SearchProductsEndpoint.cs` using FastEndpoints pattern
2. Accept the following parameters:
   - `searchTerm` (string, optional) - Search by product name
   - `status` (string, optional) - Filter by status: "Available", "Discontinued", "Coming Soon"
   - `pageNumber` (int, optional, default: 1)
   - `pageSize` (int, optional, default: 10)

3. Create request/response models:
   - `SearchProductsRequest` - Input model
   - `SearchProductsResponse` - Output model with list of products and total count

4. Add validation using FluentValidation:
   - `pageSize` must be between 1-100
   - `pageNumber` must be >= 1
   - `status` must be one of the allowed values

5. Return mock data (you can use the provided sample data)

6. Include proper error handling and logging

**What we're looking for:**
- Clean endpoint structure following FastEndpoints conventions
- Proper dependency injection
- Request validation
- Error handling
- Code organization

---

### Part 2: Frontend React Component (50-55 mins)

**Task:** Create a product search interface that calls your API endpoint and displays results.

**Location:** Create in the provided starter files under `Frontend/`

**Requirements:**

1. Create `ProductSearch.tsx` component with:
   - Text input for product name search
   - Dropdown/Select for status filter (Available, Discontinued, Coming Soon, All)
   - Search button with icon
   - Results table/list displaying:
     - Product Name
     - Description
     - Status (with colored chip/badge)
     - Manufacturer
     - Category
     - Actions button (just UI, no functionality needed)

2. Create Redux slice `productSearch.slice.ts`:
   - Store search results
   - Store loading state
   - Store error messages
   - Store current search filters

3. Create API service `productSearchService.ts`:
   - Function to call the search endpoint
   - Proper error handling
   - TypeScript types for request/response

4. Implement:
   - Loading spinner while fetching
   - Error message display
   - Empty state when no results
   - Form validation (search term min length, etc.)

5. Style using Material-UI components (TextField, Select, Button, Table/List)

**What we're looking for:**
- Component composition and organization
- Proper Redux integration
- Type safety with TypeScript
- Error handling and loading states
- Clean, readable code
- Understanding of React hooks

---

## Evaluation Criteria

### Must Have (70%)
- ✅ API endpoint accepts parameters and returns data
- ✅ Frontend component renders and displays data
- ✅ API and frontend communicate successfully
- ✅ Basic validation on both sides
- ✅ Loading and error states handled
- ✅ TypeScript types properly defined

### Nice to Have (30%)
- ✅ Clean code structure and naming conventions
- ✅ Reusable components
- ✅ Comprehensive error handling
- ✅ Accessibility considerations
- ✅ Pagination implementation
- ✅ Unit test structure (you don't need to write tests, just show awareness)

---

---

## 📚 Implementation Guides

For detailed step-by-step instructions:
- **Backend:** See `Backend/IMPLEMENTATION_GUIDE.md`
- **Frontend:** See `Frontend/IMPLEMENTATION_GUIDE.md`

---

## 💡 Tips for Success

- Read the requirements carefully before coding
- Test incrementally (don't wait until the end)
- Use the provided types and patterns
- Ask questions if requirements are unclear
- Handle edge cases (empty results, errors, loading states)
- TypeScript strict mode is enabled - avoid using `any`

---

## 📝 Evaluation Criteria

You'll be evaluated on:

**Backend:**
- Endpoint implementation and routing
- Request validation
- Filtering and pagination logic
- Error handling

**Frontend:**
- Redux state management
- Component structure and UI
- API integration
- User experience (loading, errors, empty states)

**General:**
- Code quality and organization
- TypeScript usage
- Following existing patterns
- Problem-solving approach

Good luck! 🚀
- ✅ Sample data for mocking
- ✅ Example endpoint and component patterns
- ✅ TypeScript type definitions starter
- ✅ HTTP request file for testing API

---

## Submission

At the end of the session, be prepared to:
1. **Demo your solution** - Show it working (or explain blockers)
2. **Walk through your code** - Explain key decisions
3. **Discuss improvements** - What would you do with more time?
4. **Answer questions** - Architecture, patterns, testing approach

---

## Questions During the Challenge?

Feel free to ask:
- ✅ Clarifying questions about requirements
- ✅ Questions about existing patterns/conventions
- ✅ Environment/setup issues

Try to solve on your own:
- ❌ Implementation details (show us your approach)
- ❌ Debugging your code (show us your debugging process)

---

## Good Luck!

Remember: We're more interested in your **thought process**, **code quality**, and **problem-solving approach** than a perfect solution. If you get stuck, explain your approach and what you'd do next.
