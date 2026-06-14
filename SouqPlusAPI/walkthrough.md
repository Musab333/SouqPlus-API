# SouqPlus API — Codebase Analysis & Architecture Reference

## Project Overview

**SouqPlus** is an E-Commerce marketplace Web API built with **ASP.NET Core 9.0** using a **Clean Architecture** approach. It connects **Vendors** (sellers) with **Customers** (buyers), managed by **Admin** users. The API uses JWT authentication with refresh tokens and a generic repository pattern.

---

## Architecture Summary

```mermaid
graph TD
    A["API Layer<br/>(SouqPlusAPI)"] --> B["Application Layer<br/>(Application)"]
    B --> C["Domain Layer<br/>(Domain)"]
    A --> D["Infrastructure Layer<br/>(Infrastructure)"]
    D --> B
    D --> C
```

| Layer | Project | Responsibility |
|---|---|---|
| **Domain** | `Domain` | Entities, Enums — zero dependencies |
| **Application** | `Application` | Service interfaces, DTOs, Generic DTOs, Repository interfaces |
| **Infrastructure** | `Infrastructure` | DbContext, Repository impl, Service impl, Seed Data, Migrations |
| **API** | `SouqPlusAPI` | Controllers, Program.cs (DI, JWT, CORS, Swagger) |

---

## Domain Layer

### Entities ([Domain/Entittes/](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes))

> [!NOTE]
> The folder is named `Entittes` (typo preserved). The namespace is `Domain.Enitites`.

| Entity | Key | Key Relationships |
|---|---|---|
| [User](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/User.cs) | `UserId` | → Role, Orders, Carts, Addresses |
| [Vendor](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/Vendor.cs) | `VendorId` | → User, Products, CommissionRate |
| [Customer](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/Customer.cs) | `CustomerId` | → User |
| [Product](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/Product.cs) | `ProductId` | → Vendor, Category, Images |
| [Category](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/Category.cs) | `CategoryId` | → Parent (self-ref), Children, Products, CommissionRate |
| [Order](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/Order.cs) | `OrderId` | → User, OrderItems |
| [OrderItem](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/OrderItem.cs) | `OrderItemId` | → Order, Product, Vendor |
| [Cart](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/Cart.cs) | `CartId` | → User, CartItems |
| [CartItem](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/CartItem.cs) | `CartItemId` | → Cart, Product |
| [Payment](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/Payment.cs) | `PaymentId` | → Order |
| [Address](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/Address.cs) | `AddressId` | → User |
| [Role](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/Role.cs) | `RoleId` | → Users |
| [RefershToken](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/RefershToken.cs) | `RefershTokenId` | → User |
| [ProductImage](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/ProductImage.cs) | `ProductImageId` | → Product |
| [CategoryCommissionRate](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Entittes/CategoryCommissionRate.cs) | `CategoryCommissionId` | → Category |

### Enums ([Domain/Enums/](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Enums))

| Enum | Values |
|---|---|
| [SystemRole](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Enums/SystemRole.cs) | `customer=1`, `vendor=2`, `admin=3` |
| [VendorStatusRole](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Enums/VendorStatusRole.cs) | `Pending=1`, `Approved=2`, `Stopped=3` |
| [OrderStatusRole](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Enums/OrderStatusrRole.cs) | `Pending`, `Processing`, `Shipped`, `Delivered` |
| [CategoryCommissionRole](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Domain/Enums/CategoryCommissionRole.cs) | `Low=5`, `Medium=10`, `High=15`, `VeryHigh=20` |

---

## Application Layer

### Repository Interface

[IGenericRrepository\<T\>](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Repositories/IGenericRrepository.cs) — Generic CRUD:
- `GetByIdAsync(int id)` → `Task<T>`
- `GetAll()` → `IQueryable<T>`
- `InsertAsync(T entity)` → `Task`
- `Update(T entity)` → `void`
- `Delete(T entity)` → `void`
- `SaveChangesAsync()` → `Task<int>`

### Generic DTOs

| DTO | Purpose |
|---|---|
| [PaginationRequestDTO](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/GenericDTOs/PaginationRequestDTO.cs) | `PageSize=10`, `PageIndex=0` |
| [PaginationResponseDTO\<T\>](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/GenericDTOs/PaginationResponseDTO.cs) | `Items`, `Count` |

### Services

| Service | Interface | Implementation | Status |
|---|---|---|---|
| **Auth** | [IAuthService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Services/AuthService/IAuthService.cs) | [AuthService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Services/AuthService/AuthService.cs) | ✅ Complete |
| **CurrentUser** | [ICurrentUserService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Services/CurrentUserService/ICurrentUserService.cs) | [CurrentUserService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Infrastructure/Services/CurrentUserService.cs) | ✅ Complete |
| **CustomerUser** | [ICustomerUserService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Services/CustomerUserService/ICustomerUserService.cs) | [CustomerUserService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Services/CustomerUserService/CustomerUserService.cs) | ✅ Complete |
| **VendorUser** | [IVendorUserService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Services/VendorUserService/IVendorUserService.cs) | [VendorUserService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Services/VendorUserService/VendorUserService.cs) | ✅ Complete |
| **Lookup** | [ILookupService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Services/LookupService/ILookupService.cs) | [LookupService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Application/Services/LookupService/LookupService.cs) | ⚠️ Mostly commented out |

---

## Infrastructure Layer

| Component | File |
|---|---|
| **DbContext** | [SouqPlusContext](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Infrastructure/Context/SouqPlusContext.cs) — 14 DbSets, cascade delete globally restricted |
| **Generic Repo** | [GenericRrepository\<T\>](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Infrastructure/Repositories/GenericRrepository.cs) |
| **Seed Data** | [UserSeedData](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Infrastructure/SeedData/UserSeedData.cs) — Seeds Roles + Admin user |
| **CurrentUser** | [CurrentUserService](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/Infrastructure/Services/CurrentUserService.cs) — Extracts claims from JWT |

---

## API Layer

### Controllers

| Controller | Route | Auth | Operations |
|---|---|---|---|
| [AuthenticationController](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/SouqPlusAPI/Controllers/AuthenticationController.cs) | `api/Authentication` | Mixed | Login, RefreshToken, ChangePassword, ResetPasswordByAdmin |
| [CustomerController](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/SouqPlusAPI/Controllers/CustomerController.cs) | `api/Customer` | Mixed | Register, MyAccount, UpdateMyAccount, GetAllCustomers(Admin) |
| [VendorController](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/SouqPlusAPI/Controllers/VendorController.cs) | `api/Vendor` | Mixed | Register, GetMyAccount, UpdateMyAccount, GetAll(Admin), GetById(Admin), Delete(Admin) |
| [UserController](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/SouqPlusAPI/Controllers/UserController.cs) | `api/User` | — | Empty shell |

### DI Registrations ([Program.cs](file:///c:/Users/Mu$aB/Desktop/Projects/SouqPlusAPI/SouqPlusAPI/Program.cs))

```csharp
builder.Services.AddScoped(typeof(IGenericRrepository<>), typeof(GenericRrepository<>));
builder.Services.AddScoped(typeof(ICurrentUserService), typeof(CurrentUserService));
builder.Services.AddScoped(typeof(IAuthService), typeof(AuthService));
builder.Services.AddScoped(typeof(ICustomerUserService), typeof(CustomerUserService));
builder.Services.AddScoped(typeof(IVendorUserService), typeof(VendorUserService));
```

---

## Established Patterns & Conventions

### Naming
- **DTOs**: Suffixed with `TDO` (not `DTO`), e.g. `VendorUserRegistrationRequestTDO`
- **Entities**: PK named `{EntityName}Id`, e.g. `UserId`, `VendorId`
- **Namespace**: `Domain.Enitites` (typo preserved), `Domain.Enums`
- **DTO Namespace**: `Application.Services.{ServiceName}.DTOs`
- **Service folder**: Each service lives in `Application/Services/{ServiceName}/` with its own `DTOs/` subfolder

### Service Pattern
- Interface in `Application/Services/{Name}/I{Name}Service.cs`
- Implementation in same folder (Application layer, not Infrastructure — except CurrentUserService)
- Constructor injection of `IGenericRrepository<T>` and `ICurrentUserService`
- Manual object mapping (no AutoMapper)
- Inline validation via `throw new Exception("...")`
- No Result pattern / no wrapper response object

### Repository Pattern
- Single generic repo `IGenericRrepository<T>` for all entities
- `GetAll()` returns `IQueryable<T>` for composable queries
- Eager loading done with `.Include()` at the service level
- `SaveChangesAsync()` called explicitly after mutations

### Authentication
- JWT Bearer tokens (15-min access + 7-day refresh)
- Claims: `NameIdentifier`, `Name`, `Email`, `MobilePhone`, `Role`, `VendorId`/`CustomerId`
- Role-based authorization via `[Authorize(Roles = "Admin")]` etc.
- Password hashing with `PasswordHasher<User>`

### Database
- SQL Server via `UseSqlServer`
- Cascade delete globally **Restricted**
- Data annotations on entities for validation (`[Required]`, `[MaxLength]`, `[StringLength]`)

---

## Features NOT Yet Implemented (Stubs/TODOs Found)

| Feature | Evidence |
|---|---|
| **File Upload Service** | `IFileService` commented out in VendorUserService & CustomerUserService |
| **Product Management** | Entities exist, no service/controller |
| **Category Management** | Entities exist, no service/controller |
| **Cart Management** | Entities exist, no service/controller |
| **Order Management** | Entities exist, no service/controller |
| **Payment Processing** | Entity exists, no service/controller |
| **Address Management** | Entity exists, no service/controller |
| **Firebase Notifications** | Commented out in AuthService |
| **Lookup Service** | Interface exists, implementation commented out |

---

## Entity Relationship Diagram

```mermaid
erDiagram
    User ||--o{ Order : places
    User ||--o{ Cart : has
    User ||--o{ Address : has
    User }o--|| Role : has
    User ||--o| Vendor : "is a"
    User ||--o| Customer : "is a"
    User ||--o{ RefershToken : has
    Vendor ||--o{ Product : sells
    Vendor }o--|| CategoryCommissionRate : "commission"
    Product }o--|| Category : "belongs to"
    Product ||--o{ ProductImage : has
    Category ||--o{ Category : "parent-child"
    Category }o--|| CategoryCommissionRate : has
    Order ||--o{ OrderItem : contains
    OrderItem }o--|| Product : references
    OrderItem }o--|| Vendor : "fulfilled by"
    Cart ||--o{ CartItem : contains
    CartItem }o--|| Product : references
    Payment }o--|| Order : "pays for"
```

---

## Ready for Development

I have fully internalized:
- ✅ All 15 domain entities and their relationships
- ✅ All 4 enums
- ✅ The generic repository pattern
- ✅ The service layer pattern (interface + implementation + DTOs folder)
- ✅ Controller conventions (routing, authorization, `[FromBody]`/`[FromForm]`)
- ✅ DI registration style
- ✅ Pagination pattern (`PaginationRequestDTO` / `PaginationResponseDTO<T>`)
- ✅ Naming conventions (`TDO` suffix, namespace structure)
- ✅ Authentication & authorization flow
- ✅ Database configuration (cascade restrict, SQL Server)

**Tell me what feature to build next**, and I will follow the exact architecture, patterns, and coding style of this project.
