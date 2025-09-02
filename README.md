# WebStore - Technology E-commerce Platform

A modern e-commerce platform for technology products built with Angular and ASP.NET Core.

## Project Structure

- `WebStore.API/` - Backend ASP.NET Core Web API project
- `WebStore.Client/` - Frontend Angular application

## Technologies Used

### Backend
- ASP.NET Core 9.0
- Entity Framework Core
- SQL Server

### Frontend
- Angular 17.3
- Angular Material
- Angular JWT

## Getting Started

### Prerequisites
- .NET SDK 9.0
- Node.js 20.18.0
- npm 10.8.2
- Angular CLI 17.3.11

### Running the Backend
1. Navigate to the WebStore.API directory:
```bash
cd WebStore.API
```

2. Run the API:
```bash
dotnet run
```
The API will be available at https://localhost:5001

### Running the Frontend
1. Navigate to the WebStore.Client directory:
```bash
cd WebStore.Client
```

2. Install dependencies:
```bash
npm install
```

3. Start the development server:
```bash
ng serve
```
The application will be available at http://localhost:4200

## Features (Planned)
- User authentication and authorization
- Product catalog with categories
- Shopping cart functionality
- Order management
- User profile management
- Admin dashboard
- Product search and filtering
- Responsive design
