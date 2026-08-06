# Retro Games Store POS System

## 🎮 Project Overview

**Retro Games Store** is a Point of Sale (POS) web application built with **ASP.NET Core MVC**. It's designed to help a neighborhood retro gaming store manage customer purchases, inventory, and transaction records.

The application features a **themed storefront** with a retro/arcade aesthetic, complete with product browsing, shopping cart management, secure checkout, and transaction history tracking.

### Store Theme: Retro Video Games & Gaming Hardware

This POS system is customized for a **Retro Video Games Store** featuring classic gaming consoles, games, and accessories from the 1980s-2000s era.

---

## 📋 Features Implemented

### US-01: Product Browsing ✅
- View all available products in a grid layout
- Display product name, price, and stock quantity
- Visual indicators for out-of-stock items (greyed out)
- Real-time inventory display

### US-02: Shopping Cart ✅
- Add products to cart with quantity input
- Prevent adding quantities exceeding stock
- Update cart if product already exists (no duplicates)
- Server-side validation using `AddToCartDTO`

### US-03: Quantity Management ✅
- View cart with all items, unit prices, and line totals
- Update item quantities directly from cart
- Validate stock availability on updates
- Real-time grand total calculation

### US-04: Item Removal ✅
- Remove individual items from cart
- Automatic grand total recalculation
- Quick cart review before checkout

### US-05: Checkout & Payment ✅
- Customer name input (required)
- Optional customer email
- Server-side validation using `CheckoutFormDTO`
- Transaction creation with unique ID and timestamp
- Stock deduction from inventory
- Cart clearing after successful purchase

### US-06: Transaction History ✅
- View all completed transactions
- Transaction list displays ID, date, customer name, and total
- Detailed view of each transaction with purchased items
- Transaction history persists during application runtime

---

## 🏗️ Architecture

### Project Structure

```
RetroGamesStore/
├── Models/
│   ├── Product.cs                    # Product entity
│   ├── CartItem.cs                   # Shopping cart item
│   ├── ShoppingCart.cs               # Shopping cart aggregate
│   └── Transaction.cs                # Transaction record
├── DTOs/
│   ├── AddToCartDTO.cs               # DTO for adding items to cart
│   ├── UpdateCartDTO.cs              # DTO for updating quantities
│   └── CheckoutFormDTO.cs            # DTO for checkout form
├── Repositories/
│   ├── ProductRepository.cs          # Static product storage
│   ├── ShoppingCartRepository.cs     # Active cart management
│   └── TransactionRepository.cs      # Transaction history storage
├── Controllers/
│   ├── ProductController.cs          # Product browsing
│   ├── CartController.cs             # Cart operations
│   └── CheckoutController.cs         # Checkout & transactions
├── Views/
│   ├── Product/
│   │   └── Index.cshtml              # Product catalog
│   ├── Cart/
│   │   └── Index.cshtml              # Shopping cart
│   ├── Checkout/
│   │   ├── Checkout.cshtml           # Checkout form
│   │   ├── Confirmation.cshtml       # Payment confirmation
│   │   ├── TransactionHistory.cshtml # Transaction list
│   │   └── TransactionDetails.cshtml # Transaction details
│   └── Shared/
│       └── _Layout.cshtml            # Master layout (retro themed)
├── Program.cs                        # Application entry point
├── appsettings.json                  # Configuration
└── RetroGamesStore.csproj           # Project file
```

### Design Patterns Used

1. **MVC Architecture**: Clean separation of Models, Views, and Controllers
2. **DTO Pattern**: Data Transfer Objects for form submissions (AddToCartDTO, UpdateCartDTO, CheckoutFormDTO)
3. **Repository Pattern**: Static in-memory repositories for data access
4. **Separation of Concerns**: Business logic in repositories/models, UI in views, routing in controllers

### Technology Stack

- **Framework**: ASP.NET Core MVC (.NET 8.0)
- **UI Framework**: Bootstrap 5
- **Data Storage**: In-memory static repositories (no database)
- **Validation**: Data Annotations on DTOs
- **View Engine**: Razor

---

## 📦 Seeded Product Data

The application comes pre-loaded with 10 retro gaming products:

1. **Nintendo NES Classic** - $59.99 (5 in stock)
2. **Sega Genesis Mini** - $79.99 (8 in stock)
3. **Super Mario Bros. (NES)** - $44.99 (12 in stock)
4. **The Legend of Zelda (NES)** - $49.99 (7 in stock)
5. **Pac-Man Arcade Machine** - $299.99 (2 in stock)
6. **Retro Gaming Controller** - $24.99 (15 in stock)
7. **Atari 2600 Console** - $129.99 (4 in stock)
8. **Game Boy Handheld** - $89.99 (6 in stock)
9. **Sonic the Hedgehog (Genesis)** - $34.99 (9 in stock)
10. **Retro Gaming T-Shirt** - $19.99 (OUT OF STOCK)

---

## 🎨 UI/Branding

The application features a **custom retro arcade theme** with:

- **Color Scheme**: Dark background with neon accents (Orange, Cyan, Purple)
- **Typography**: Bold, retro-style fonts with text shadows
- **Navigation**: Clean header bar with links to Products, Cart, and History
- **Product Cards**: Bordered cards with hover effects and stock indicators
- **Forms**: Dark-themed input fields with validation messages
- **Alerts**: Custom styled success/error/info messages
- **Footer**: Branding and copyright information

### Key Styling Features
- Out-of-stock items are visually greyed out
- Hover effects on product cards for interactivity
- Consistent color palette throughout the application
- Responsive design for mobile and desktop

---

## ✅ Validation Requirements

All forms implement server-side validation using Data Annotations:

### AddToCartDTO
- ✅ Product ID is required
- ✅ Quantity is required and must be > 0
- ✅ Stock validation (cannot exceed available stock)

### UpdateCartDTO
- ✅ Product ID is required
- ✅ Quantity is required and must be > 0
- ✅ Stock validation (cannot exceed available stock)

### CheckoutFormDTO
- ✅ Customer Name is required (max 100 characters)
- ✅ Customer Email is optional but must be valid if provided
- ✅ Cart must not be empty for checkout

All validation errors are displayed clearly in views using `asp-validation-for` and `asp-validation-summary` tag helpers.

---

## 🔧 How to Run

### Prerequisites
- .NET 8.0 SDK or later installed
- Visual Studio 2022 or Visual Studio Code with C# extension
- Git

### Setup Instructions

1. **Clone the repository**:
   ```bash
   git clone https://github.com/justin3435-324234/idk.git
   cd idk
   ```

2. **Open the solution**:
   - **Visual Studio**: Double-click `RetroGamesStore.sln`
   - **VS Code**: Open the folder and open terminal

3. **Restore NuGet packages**:
   ```bash
   dotnet restore
   ```

4. **Run the application**:
   ```bash
   dotnet run
   ```
   Or in Visual Studio, press `F5` or click "Start".

5. **Open in browser**:
   - Navigate to `https://localhost:5001` (or the URL shown in the terminal)
   - You'll see the Retro Games Store homepage with all products

### First Time Use
1. Browse the product catalog
2. Add items to your cart (try different quantities)
3. Update quantities or remove items from the cart
4. Proceed to checkout
5. Enter customer details and complete the purchase
6. View the transaction confirmation
7. Check the transaction history

---

## 🌿 Git Workflow

The project uses professional git branching:

```
main (production-ready)
├── feature/shopping-cart (US-01 to US-04)
└── feature/checkout (US-05 and US-06)
```

### Branch Details

**main**
- Contains production-ready, stable code
- Project configuration files
- README documentation

**feature/shopping-cart**
- Product browsing functionality
- Shopping cart management
- Quantity updates and item removal
- Complete cart UI

**feature/checkout**
- Checkout process
- Payment processing
- Transaction recording
- Transaction history and details

---

## 📝 Key Implementation Details

### Static Repositories
The application uses static in-memory repositories instead of a database:

- **ProductRepository**: Holds all products and manages inventory
- **ShoppingCartRepository**: Manages the single active shopping cart
- **TransactionRepository**: Stores completed transactions

Data persists during the application lifetime but is lost on restart (as specified in requirements).

### Entities vs DTOs

**Entities** (used internally):
- `Product`: Core product information
- `CartItem`: Items in the cart
- `ShoppingCart`: Active cart container
- `Transaction`: Completed sale record

**DTOs** (used for form submissions):
- `AddToCartDTO`: Binds the "Add to Cart" form
- `UpdateCartDTO`: Binds the "Update Quantity" form
- `CheckoutFormDTO`: Binds the "Checkout" form

Entities are **never** directly bound to Views for input; DTOs handle all form submissions.

### Business Logic Flow

1. **Browse Products** → ProductController displays all products
2. **Add to Cart** → CartController validates via AddToCartDTO and checks stock
3. **Update Cart** → CartController validates via UpdateCartDTO and checks stock
4. **Remove Item** → CartController removes item from ShoppingCartRepository
5. **Checkout** → CheckoutController validates via CheckoutFormDTO
6. **Process Payment** → Creates Transaction, deducts stock, clears cart
7. **View History** → CheckoutController displays all transactions

---

## 🐛 Troubleshooting

### Port Already in Use
If port 5001 is in use, the application will use another available port. Check the terminal output for the actual URL.

### SSL Certificate Issues
On first run, you may need to accept the HTTPS certificate. Follow the prompts or run:
```bash
dotnet dev-certs https --trust
```

### NuGet Package Errors
Try clearing the NuGet cache:
```bash
dotnet nuget locals all --clear
dotnet restore
```

---

## 📄 Assignment Compliance

This project meets all requirements specified in the IT Elective 2 Midterm assignment:

✅ ASP.NET Core MVC application
✅ Proper MVC architecture
✅ Domain models vs DTOs implemented
✅ Form submissions with model binding
✅ Server-side validation
✅ Static in-memory repositories (no database)
✅ Separation of concerns
✅ All 6 user stories implemented with acceptance criteria
✅ All domain entities defined
✅ All required DTOs implemented
✅ Professional git workflow with feature branches
✅ Retro-themed UI customization
✅ 10 seeded products
✅ No Entity Framework or SQL database
✅ No client-side business logic
✅ Comprehensive README with instructions

---

## 📞 Support

For issues or questions about the implementation, review:
- The inline code comments
- User story acceptance criteria in this README
- The architectural notes above

---

**Happy Gaming! 🎮**