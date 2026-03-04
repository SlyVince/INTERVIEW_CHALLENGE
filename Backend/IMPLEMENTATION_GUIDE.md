# Backend Implementation Guide

## Overview

This guide provides helpful pointers and patterns for implementing the product search endpoint. Use it as a reference, but implement the solution yourself to demonstrate your understanding.

---

## File Structure
```
Backend/
├── Endpoints/
│   └── SearchProductsEndpoint.cs      ← Implement endpoint logic
├── Models/
│   ├── SearchProductsRequest.cs       ← Add request properties
│   └── SearchProductsResponse.cs      ← Add response properties
├── Validation/
│   └── SearchProductsValidator.cs     ← Add validation rules
└── MockData.cs                       ← Use this for data (already complete)
```

---

## Step 1: Request & Response Models

### SearchProductsRequest.cs
**What you need:**
- Properties for search criteria (searchTerm, status, pageNumber, pageSize)
- All properties should be nullable (optional filters)
- Use `[JsonProperty]` attributes for proper JSON serialization

**Hint:** Look at the challenge requirements for the exact parameter names and types.

---

### SearchProductsResponse.cs
**What you need:**
- List of product results
- Total count (for pagination)
- Current page number and page size
- Use `[JsonProperty]` attributes

**Think about:** What information does the frontend need to display results and pagination?

---

## Step 2: Validation

### SearchProductsValidator.cs
**Required validation rules:**
- Page size constraints (reasonable min/max)
- Page number constraints  
- Status must be a valid value
- Search term minimum length (if provided)

**Helpful FluentValidation methods:**
- `RuleFor(x => x.Property)`
- `.InclusiveBetween(min, max)`
- `.GreaterThanOrEqualTo(value)`
- `.Must(customValidationMethod)`
- `.When(condition)` - only validate if condition is true

**Tip:** All fields are optional, so use `.When()` to only validate when a value is provided.

---

## Step 3: Endpoint Implementation

### SearchProductsEndpoint.cs

**Configure() method needs:**
- HTTP method and route definition
- Allow anonymous access (or configure auth)
- Summary and description for Swagger docs
- Response type definitions (success and error responses)

**ExecuteAsync() method needs:**

1. **Get the data source**
   - Use `MockData.GetMockProducts()` to get the full list

2. **Apply filters**
   - Filter by search term (case-insensitive, name contains)
   - Filter by status (exact match, case-insensitive)
   - Think: What happens if filter values are null or empty?

3. **Count total results**
   - Do this BEFORE pagination
   - This is needed for frontend pagination display

4. **Apply pagination**
   - Use page number and page size to skip/take records
   - Handle default values (what if they're not provided?)
   - Calculate skip amount: think about how to get page 1, page 2, etc.

5. **Build response**
   - Paginated product list
   - Total count
   - Current page info

6. **Error handling**
   - Wrap in try-catch
   - Return appropriate error responses

**Useful LINQ methods:**
- `.Where(predicate)` - filtering
- `.Contains(value, comparer)` - text search
- `.Equals(value, comparer)` - exact match
- `.Skip(count)` - skip records
- `.Take(count)` - take records
- `.Count()` - count results
- `.ToList()` - materialize query

**Case-insensitive comparison:**
```csharp
StringComparison.OrdinalIgnoreCase
```

---

## Step 4: Testing

### Using the HTTP file
Use `test-requests.http` to test your endpoint with different scenarios:
- Empty search (all products)
- Search by name
- Filter by status  
- Combined filters
- Pagination
- Invalid inputs (test validation)

### Swagger UI
Navigate to http://localhost:5000/swagger when running to test interactively.

---

## Expected Behavior

**Search for "Wireless":**
- Should return any product with "Wireless" in their name
- Case-insensitive
- Returns 0+ results

**Filter by "Available":**
- Returns only products with Available status
- Exact match (case-insensitive)

**Pagination:**
- pageNumber=1, pageSize=5 → products 1-5
- pageNumber=2, pageSize=5 → products 6-10
- totalCount should always be the total matching records (before pagination)

**Combined:**
- All filters should work together
- Apply filters first, then paginate

---

## Common Patterns

**Null/empty handling:**
- If search term is null or empty, don't filter by it
- If status is null or empty, don't filter by it
- Use sensible defaults for page number (1) and page size (10)

**Response structure:**
- Should include the filtered/paginated results
- Should include metadata (total count, page info)
- Should be properly typed for TypeScript frontend

---

## Tips

- Start with the models (request/response)
- Then implement validation
- Then implement the endpoint logic
- Test each step incrementally
- Use Swagger UI to verify your API works
- Check the mock data to understand the data structure

**Don't:**
- Return all data and paginate on frontend (paginate on backend!)
- Forget to handle null/empty filter values
- Ignore case sensitivity in searches
- Skip error handling

**Do:**
- Use LINQ for clean, readable filtering
- Apply pagination AFTER filtering
- Count total BEFORE pagination
- Handle edge cases (empty results, invalid inputs)
- Test with different scenarios
