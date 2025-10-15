# Household Registration API Documentation

## Overview
The Household Registration API provides comprehensive CRUD operations with advanced search, filtering, and pagination capabilities using query parameters.

## Base URL
```
/api/HouseholdRegistration
```

## Endpoints

### 1. Get All Household Registrations (with optional filters)
**GET** `/api/HouseholdRegistration`

#### Query Parameters:
- `stateId` (int, optional): Filter by state ID
- `districtId` (int, optional): Filter by district ID  
- `blockId` (int, optional): Filter by block ID
- `village` (int, optional): Filter by village ID
- `isActive` (bool, optional): Filter by active status
- `limit` (int, optional): Limit number of results (default: all)

#### Examples:
```http
GET /api/HouseholdRegistration
GET /api/HouseholdRegistration?stateId=1&limit=50
GET /api/HouseholdRegistration?districtId=5&isActive=true
GET /api/HouseholdRegistration?village=10&limit=100
```

### 2. Get Household Registration by ID
**GET** `/api/HouseholdRegistration/{id}`

#### Example:
```http
GET /api/HouseholdRegistration/123
```

### 3. Create New Household Registration
**POST** `/api/HouseholdRegistration`

#### Request Body:
```json
{
  "respondentName": "John Doe",
  "respondentGender": 1,
  "respondentAge": 35,
  "householdHeadName": "Jane Doe",
  "phone": "9876543210",
  "religion": 1,
  "socialCategory": 2,
  "isMigrantWorker": 0,
  "childrenUnder3": 1,
  "children3to6": 2,
  "children6to18": 1,
  "adultsAbove18": 2,
  "pregnantWomen": 1,
  "stateId": 1,
  "districtId": 5,
  "blockId": 10,
  "village": 25,
  "address": "123 Main Street",
  "visitDate": "2024-01-15",
  "createdBy": 1
}
```

### 4. Update Household Registration
**PUT** `/api/HouseholdRegistration/{id}`

#### Request Body:
```json
{
  "respondentName": "John Doe Updated",
  "respondentGender": 1,
  "respondentAge": 36,
  "householdHeadName": "Jane Doe",
  "phone": "9876543210",
  "religion": 1,
  "socialCategory": 2,
  "isMigrantWorker": 0,
  "childrenUnder3": 1,
  "children3to6": 2,
  "children6to18": 1,
  "adultsAbove18": 2,
  "pregnantWomen": 1,
  "stateId": 1,
  "districtId": 5,
  "blockId": 10,
  "village": 25,
  "address": "123 Main Street Updated",
  "visitDate": "2024-01-15",
  "updatedBy": 1
}
```

### 5. Delete Household Registration (Soft Delete)
**DELETE** `/api/HouseholdRegistration/{id}`

#### Example:
```http
DELETE /api/HouseholdRegistration/123
```

### 6. Get Paginated Results with Advanced Filters
**GET** `/api/HouseholdRegistration/paginated`

#### Query Parameters:
- `searchTerm` (string, optional): Search in respondent name, household head name, phone, address, remarks
- `stateId` (int, optional): Filter by state ID
- `districtId` (int, optional): Filter by district ID
- `blockId` (int, optional): Filter by block ID
- `village` (int, optional): Filter by village ID
- `religion` (int, optional): Filter by religion
- `socialCategory` (int, optional): Filter by social category
- `isMigrantWorker` (int, optional): Filter by migrant worker status (0/1)
- `visitDateFrom` (DateOnly, optional): Filter from visit date (YYYY-MM-DD)
- `visitDateTo` (DateOnly, optional): Filter to visit date (YYYY-MM-DD)
- `isActive` (bool, optional): Filter by active status
- `pageNumber` (int, default: 1): Page number for pagination
- `pageSize` (int, default: 10): Number of items per page
- `sortBy` (string, default: "HouseholdId"): Sort field (HouseholdId, RespondentName, HouseholdHeadName, VisitDate, CreatedAt)
- `sortDirection` (string, default: "desc"): Sort direction (asc/desc)

#### Examples:
```http
GET /api/HouseholdRegistration/paginated?pageNumber=1&pageSize=20
GET /api/HouseholdRegistration/paginated?searchTerm=John&stateId=1&pageNumber=1&pageSize=10
GET /api/HouseholdRegistration/paginated?isMigrantWorker=1&sortBy=VisitDate&sortDirection=asc
GET /api/HouseholdRegistration/paginated?visitDateFrom=2024-01-01&visitDateTo=2024-12-31
GET /api/HouseholdRegistration/paginated?religion=1&socialCategory=2&pageNumber=2&pageSize=15
```

#### Response Format:
```json
{
  "success": true,
  "message": "Success",
  "data": {
    "data": [...], // Array of household registrations
    "totalCount": 150,
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 15
  },
  "statusCode": 200,
  "errors": []
}
```

### 7. Search with Filters (All Results)
**GET** `/api/HouseholdRegistration/search`

#### Query Parameters:
Same as paginated endpoint, but returns all matching results without pagination.

#### Examples:
```http
GET /api/HouseholdRegistration/search?searchTerm=John
GET /api/HouseholdRegistration/search?stateId=1&districtId=5
GET /api/HouseholdRegistration/search?isMigrantWorker=1&religion=1
GET /api/HouseholdRegistration/search?visitDateFrom=2024-01-01&visitDateTo=2024-12-31
```

### 8. Get by State
**GET** `/api/HouseholdRegistration/by-state/{stateId}`

#### Example:
```http
GET /api/HouseholdRegistration/by-state/1
```

### 9. Get by District
**GET** `/api/HouseholdRegistration/by-district/{districtId}`

#### Example:
```http
GET /api/HouseholdRegistration/by-district/5
```

### 10. Get by Village
**GET** `/api/HouseholdRegistration/by-village/{villageId}`

#### Example:
```http
GET /api/HouseholdRegistration/by-village/25
```

### 11. Get Migrant Worker Households
**GET** `/api/HouseholdRegistration/migrant-workers/{isMigrantWorker}`

#### Parameters:
- `isMigrantWorker`: 1 for migrant workers, 0 for non-migrant workers

#### Examples:
```http
GET /api/HouseholdRegistration/migrant-workers/1
GET /api/HouseholdRegistration/migrant-workers/0
```

### 12. Get by Date Range
**GET** `/api/HouseholdRegistration/by-date-range`

#### Query Parameters:
- `fromDate` (DateOnly, optional): Start date (YYYY-MM-DD)
- `toDate` (DateOnly, optional): End date (YYYY-MM-DD)

#### Examples:
```http
GET /api/HouseholdRegistration/by-date-range?fromDate=2024-01-01&toDate=2024-12-31
GET /api/HouseholdRegistration/by-date-range?fromDate=2024-06-01
GET /api/HouseholdRegistration/by-date-range?toDate=2024-06-30
```

### 13. Get Statistics
**GET** `/api/HouseholdRegistration/statistics`

#### Example:
```http
GET /api/HouseholdRegistration/statistics
```

#### Response Format:
```json
{
  "success": true,
  "message": "Success",
  "data": {
    "totalHouseholds": 150,
    "totalAdults": 300,
    "totalChildrenUnder3": 45,
    "totalChildren3to6": 60,
    "totalChildren6to18": 90,
    "totalPregnantWomen": 25,
    "migrantWorkerHouseholds": 30,
    "nonMigrantWorkerHouseholds": 120,
    "byState": [
      { "stateId": 1, "count": 75 },
      { "stateId": 2, "count": 75 }
    ],
    "byReligion": [
      { "religion": 1, "count": 100 },
      { "religion": 2, "count": 50 }
    ],
    "bySocialCategory": [
      { "socialCategory": 1, "count": 80 },
      { "socialCategory": 2, "count": 70 }
    ]
  },
  "statusCode": 200,
  "errors": []
}
```

## Response Format

All endpoints return responses in the following format:

```json
{
  "success": true/false,
  "message": "Success message or error description",
  "data": {}, // Response data (varies by endpoint)
  "statusCode": 200, // HTTP status code
  "errors": [] // Array of validation errors (if any)
}
```

## Error Handling

The API returns appropriate HTTP status codes:
- `200 OK`: Successful request
- `400 Bad Request`: Validation errors or invalid parameters
- `404 Not Found`: Resource not found
- `500 Internal Server Error`: Server error

## Usage Examples

### Basic Filtering
```http
# Get all active households in state 1
GET /api/HouseholdRegistration?stateId=1&isActive=true

# Get first 50 households in district 5
GET /api/HouseholdRegistration?districtId=5&limit=50
```

### Advanced Search with Pagination
```http
# Search for "John" in state 1, page 2, 20 items per page
GET /api/HouseholdRegistration/paginated?searchTerm=John&stateId=1&pageNumber=2&pageSize=20

# Get migrant worker households sorted by visit date
GET /api/HouseholdRegistration/paginated?isMigrantWorker=1&sortBy=VisitDate&sortDirection=asc
```

### Date Range Filtering
```http
# Get households visited in January 2024
GET /api/HouseholdRegistration/paginated?visitDateFrom=2024-01-01&visitDateTo=2024-01-31

# Get households visited after June 1, 2024
GET /api/HouseholdRegistration/search?visitDateFrom=2024-06-01
```

### Complex Filtering
```http
# Get active migrant worker households in specific location with religion filter
GET /api/HouseholdRegistration/paginated?stateId=1&districtId=5&village=25&isMigrantWorker=1&religion=1&isActive=true&pageNumber=1&pageSize=10
```

## Notes

1. All query parameters are optional
2. Date parameters should be in YYYY-MM-DD format
3. Boolean parameters accept true/false or 1/0
4. Pagination starts from page 1
5. Sort direction can be "asc" or "desc"
6. Search is case-insensitive and searches across multiple fields
7. All endpoints include related location data (State, District, Block, Village)
8. Soft delete is implemented - deleted records are marked as deleted but not physically removed
