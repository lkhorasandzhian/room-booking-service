# Room Booking Service Architecture

This document provides an overview of the architecture for the room-booking service.

## System Architecture

```mermaid
graph TB
    Client["Client Application"]
    
    subgraph API["API Layer"]
        Router["Router"]
        Auth["Authentication Handler"]
        RoleMiddleware["Role-Based Access Control"]
    end
    
    subgraph Business["Business Logic Layer"]
        RoomService["Room Service"]
        BookingService["Booking Service"]
        SlotService["Slot Service"]
        UserService["User Service"]
    end
    
    subgraph Data["Data Access Layer"]
        Repository["Repository Pattern"]
        DB["Database"]
    end
    
    subgraph Security["Security"]
        JWT["JWT Token Manager"]
        RBAC["Role-Based Authorization"]
    end
    
    Client -->|HTTP Requests| Router
    Router --> Auth
    Auth -->|Verify Token| JWT
    JWT -->|Token Valid| RoleMiddleware
    RoleMiddleware -->|Check Permissions| RBAC
    
    RBAC -->|Authorized| RoomService
    RBAC -->|Authorized| BookingService
    RBAC -->|Authorized| SlotService
    RBAC -->|Authorized| UserService
    
    RoomService --> Repository
    BookingService --> Repository
    SlotService --> Repository
    UserService --> Repository
    
    Repository -->|Query/Update| DB
    
    style API fill:#e1f5ff
    style Business fill:#f3e5f5
    style Data fill:#e8f5e9
    style Security fill:#fff3e0
```

## Components

### API Layer
- **Router**: Handles incoming HTTP requests and routes them to appropriate handlers
- **Authentication Handler**: Validates user credentials and issues JWT tokens
- **Role-Based Access Control Middleware**: Enforces authorization based on user roles

### Business Logic Layer
- **Room Service**: Manages conference room operations and availability
- **Booking Service**: Handles room booking creation and management
- **Slot Service**: Manages time slots and scheduling
- **User Service**: Manages user accounts and profiles

### Data Access Layer
- **Repository Pattern**: Abstracts database operations
- **Database**: Persists all application data

### Security
- **JWT Token Manager**: Creates and validates JWT tokens for stateless authentication
- **Role-Based Authorization**: Enforces access control based on user roles and permissions

## Key Features

- 🔐 JWT-based authentication for secure, stateless operations
- 👥 Role-based access control (RBAC) for permission management
- 🏢 Conference room management with availability tracking
- 📅 Time slot-based booking system
- 🏗️ Clean architecture with separation of concerns
- 🐳 Docker support for containerized deployment
