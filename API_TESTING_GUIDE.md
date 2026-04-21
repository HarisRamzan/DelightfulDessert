# API Testing Guide

This document provides sample API requests for testing the Delightful Dessert E-Commerce API using tools like Postman, cURL, or any HTTP client.

## Base URL
```
http://localhost:5000/api
```

---

## 1. Authentication

### 1.1 Register New User
```http
POST /auth/register
Content-Type: application/json

{
  "name": "Jane Doe",
  "email": "jane@example.com",
  "password": "SecurePass123"
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Registration successful",
  "data": {
    "id": 3,
    "name": "Jane Doe",
    "email": "jane@example.com",
    "role": "User"
  }
}
```

### 1.2 Login
```http
POST /auth/login
Content-Type: application/json

{
  "email": "admin@delightfuldessert.com",
  "password": "Admin@123"
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "xYz123ABC..."
  }
}
```

### 1.3 Google Login
```http
POST /auth/google-login
Content-Type: application/json

{
  "googleToken": "google_oauth_token_here"
}
```

### 1.4 Refresh Token
```http
POST /auth/refresh-token
Content-Type: application/json

{
  "token": "expired_jwt_token",
  "refreshToken": "xYz123ABC..."
}
```

---

## 2. Categories

### 2.1 Get All Categories
```http
GET /categories
```

**Response (200 OK):**
```json
{
  "success": true,
  "data": [
    {
      "id": 1,
      "name": "Cakes",
      "description": "Delicious cakes for all occasions",
      "imageUrl": "/images/categories/cakes.jpg",
      "isActive": true,
      "subCategories": [
        {
          "id": 1,
          "name": "Chocolate Cakes",
          "description": "Rich chocolate cakes",
          "categoryId": 1,
          "isActive": true
        }
      ]
    }
  ]
}
```

### 2.2 Get Category by ID
```http
GET /categories/1
```

### 2.3 Create Category (Admin Only)
```http
POST /categories
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "name": "Pies",
  "description": "Homemade pies with fresh ingredients"
}
```

### 2.4 Update Category (Admin Only)
```http
PUT /categories/1
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "id": 1,
  "name": "Premium Cakes",
  "description": "Updated description",
  "isActive": true
}
```

### 2.5 Upload Category Image (Admin Only)
```http
POST /categories/1/upload-image
Authorization: Bearer {admin_token}
Content-Type: multipart/form-data

file: [select image file]
```

### 2.6 Delete Category (Admin Only)
```http
DELETE /categories/1
Authorization: Bearer {admin_token}
```

---

## 3. SubCategories

### 3.1 Get All SubCategories
```http
GET /subcategories
```

### 3.2 Get SubCategories by Category
```http
GET /subcategories?categoryId=1
```

### 3.3 Create SubCategory (Admin Only)
```http
POST /subcategories
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "name": "Fruit Cakes",
  "description": "Cakes with fresh fruits",
  "categoryId": 1
}
```

### 3.4 Update SubCategory (Admin Only)
```http
PUT /subcategories/1
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "id": 1,
  "name": "Updated SubCategory",
  "description": "Updated description",
  "categoryId": 1,
  "isActive": true
}
```

---

## 4. Products

### 4.1 Get All Products (with filters)
```http
GET /products?pageNumber=1&pageSize=10&categoryId=1&minPrice=10&maxPrice=100&sortBy=price_asc&searchTerm=chocolate
```

**Query Parameters:**
- `pageNumber` (default: 1)
- `pageSize` (default: 10)
- `categoryId` (optional)
- `subCategoryId` (optional)
- `minPrice` (optional)
- `maxPrice` (optional)
- `searchTerm` (optional)
- `sortBy` (optional): `price_asc`, `price_desc`, `name`, `newest`, `popular`
- `isActive` (optional): `true` or `false`

**Response (200 OK):**
```json
{
  "success": true,
  "data": [
    {
      "id": 1,
      "name": "Dark Chocolate Fudge Cake",
      "description": "Rich and moist dark chocolate cake",
      "price": 45.99,
      "discountPrice": 39.99,
      "sku": "CAKE-CHOC-001",
      "stock": 20,
      "categoryId": 1,
      "categoryName": "Cakes",
      "subCategoryId": 1,
      "subCategoryName": "Chocolate Cakes",
      "isActive": true,
      "viewCount": 150,
      "images": [
        "/images/products/dark-chocolate-cake-1.jpg",
        "/images/products/dark-chocolate-cake-2.jpg"
      ],
      "createdAt": "2024-01-15T10:30:00Z"
    }
  ],
  "pageNumber": 1,
  "totalPages": 3,
  "totalCount": 25,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

### 4.2 Get Product by ID
```http
GET /products/1
```

### 4.3 Create Product (Admin Only)
```http
POST /products
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "name": "Strawberry Cheesecake",
  "description": "Creamy cheesecake topped with fresh strawberries",
  "price": 35.99,
  "discountPrice": 29.99,
  "sku": "CAKE-CHEESE-001",
  "stock": 15,
  "categoryId": 1,
  "subCategoryId": null
}
```

### 4.4 Update Product (Admin Only)
```http
PUT /products/1
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "id": 1,
  "name": "Dark Chocolate Fudge Cake - Premium",
  "description": "Updated description",
  "price": 49.99,
  "discountPrice": 44.99,
  "sku": "CAKE-CHOC-001",
  "stock": 25,
  "categoryId": 1,
  "subCategoryId": 1,
  "isActive": true
}
```

### 4.5 Upload Product Images (Admin Only)
```http
POST /products/1/upload-images
Authorization: Bearer {admin_token}
Content-Type: multipart/form-data

files: [select multiple image files]
```

### 4.6 Delete Product (Admin Only)
```http
DELETE /products/1
Authorization: Bearer {admin_token}
```

---

## 5. Orders

### 5.1 Get All Orders
```http
GET /orders?pageNumber=1&pageSize=10&status=Pending
Authorization: Bearer {user_token}
```

**Query Parameters (Admin can use all):**
- `status` (optional): Pending, Processed, Shipped, Delivered, Overdue, Cancelled
- `userId` (optional, admin only)
- `fromDate` (optional): ISO 8601 format
- `toDate` (optional): ISO 8601 format
- `pageNumber` (default: 1)
- `pageSize` (default: 10)

### 5.2 Get Order by ID
```http
GET /orders/1
Authorization: Bearer {user_token}
```

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "id": 1,
    "userId": 2,
    "userName": "John Doe",
    "status": "Shipped",
    "totalAmount": 85.98,
    "trackingId": "TRK123456789",
    "shippingAddress": "123 Main St",
    "shippingCity": "New York",
    "shippingState": "NY",
    "shippingZipCode": "10001",
    "shippingCountry": "USA",
    "phoneNumber": "+1234567890",
    "createdAt": "2024-01-20T14:30:00Z",
    "shippedAt": "2024-01-21T10:00:00Z",
    "deliveredAt": null,
    "items": [
      {
        "id": 1,
        "productId": 1,
        "productName": "Dark Chocolate Fudge Cake",
        "quantity": 2,
        "price": 45.99,
        "discountPrice": 39.99
      }
    ]
  }
}
```

### 5.3 Create Order
```http
POST /orders
Authorization: Bearer {user_token}
Content-Type: application/json

{
  "shippingAddress": "123 Main Street",
  "shippingCity": "New York",
  "shippingState": "NY",
  "shippingZipCode": "10001",
  "shippingCountry": "USA",
  "phoneNumber": "+1234567890",
  "items": [
    {
      "productId": 1,
      "quantity": 2
    },
    {
      "productId": 3,
      "quantity": 1
    }
  ]
}
```

### 5.4 Update Order Status (Admin Only)
```http
PUT /orders/1/status
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "status": "Shipped",
  "trackingId": "TRK123456789"
}
```

### 5.5 Track Order by Tracking ID (Public)
```http
GET /orders/tracking/TRK123456789
```

---

## 6. Payments

### 6.1 Create Payment Intent
```http
POST /payments/create-intent
Authorization: Bearer {user_token}
Content-Type: application/json

{
  "orderId": 1,
  "amount": 85.98
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "clientSecret": "pi_1234567890_secret_abcdefghijk",
    "paymentIntentId": "pi_1234567890"
  }
}
```

### 6.2 Confirm Payment
```http
POST /payments/confirm
Authorization: Bearer {user_token}
Content-Type: application/json

{
  "paymentIntentId": "pi_1234567890"
}
```

### 6.3 Cancel Payment
```http
POST /payments/pi_1234567890/cancel
Authorization: Bearer {user_token}
```

### 6.4 Refund Payment (Admin Only)
```http
POST /payments/pi_1234567890/refund
Authorization: Bearer {admin_token}
```

---

## 7. Users (Admin Only)

### 7.1 Get All Users
```http
GET /users?pageNumber=1&pageSize=10
Authorization: Bearer {admin_token}
```

### 7.2 Get User by ID
```http
GET /users/2
Authorization: Bearer {admin_token}
```

### 7.3 Update User Status
```http
PUT /users/2/status
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "isActive": false
}
```

### 7.4 Get User Statistics
```http
GET /users/statistics
Authorization: Bearer {admin_token}
```

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "totalUsers": 150,
    "activeUsers": 142,
    "inactiveUsers": 8,
    "adminUsers": 3
  }
}
```

---

## 8. Dashboard (Admin Only)

### 8.1 Get Dashboard Statistics
```http
GET /dashboard/statistics
Authorization: Bearer {admin_token}
```

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "totalProducts": 45,
    "totalCategories": 6,
    "totalOrders": 230,
    "totalUsers": 150,
    "orders": {
      "pending": 12,
      "processed": 35,
      "shipped": 28,
      "delivered": 145,
      "overdue": 5
    },
    "revenue": {
      "total": 15750.50,
      "monthly": 3250.00
    },
    "alerts": {
      "lowStockProducts": 8
    }
  }
}
```

### 8.2 Get Recent Orders
```http
GET /dashboard/recent-orders?count=10
Authorization: Bearer {admin_token}
```

### 8.3 Get Top Products
```http
GET /dashboard/top-products?count=10
Authorization: Bearer {admin_token}
```

### 8.4 Get Revenue Chart Data
```http
GET /dashboard/revenue-chart?months=6
Authorization: Bearer {admin_token}
```

**Response (200 OK):**
```json
{
  "success": true,
  "data": [
    {
      "year": 2024,
      "month": 1,
      "revenue": 5250.00,
      "orderCount": 45
    },
    {
      "year": 2024,
      "month": 2,
      "revenue": 6100.50,
      "orderCount": 52
    }
  ]
}
```

---

## Error Responses

### Validation Error (400 Bad Request)
```json
{
  "success": false,
  "message": "Validation failed",
  "errors": [
    "Email is required",
    "Password must be at least 6 characters"
  ]
}
```

### Unauthorized (401)
```json
{
  "success": false,
  "message": "User not authenticated"
}
```

### Forbidden (403)
```json
{
  "success": false,
  "message": "Insufficient permissions"
}
```

### Not Found (404)
```json
{
  "success": false,
  "message": "Product not found"
}
```

### Server Error (500)
```json
{
  "success": false,
  "message": "An error occurred processing your request",
  "errors": ["Detailed error message"]
}
```

---

## Postman Collection

You can import this collection into Postman by:
1. Creating a new collection
2. Adding these endpoints manually
3. Setting up environment variables:
   - `base_url`: `http://localhost:5000/api`
   - `admin_token`: (obtained from login)
   - `user_token`: (obtained from login)

### Environment Variables Setup
```
base_url = http://localhost:5000/api
admin_token = Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
user_token = Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

Then use `{{base_url}}` and `{{admin_token}}` in your requests.
