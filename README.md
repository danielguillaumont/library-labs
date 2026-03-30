# Library Management System

A professional ASP.NET Core MVC web application that simulates a library management system, allowing users to register, log in, browse books, borrow available titles, return borrowed books, and track overdue items.

## Project Overview

This project was developed as a .NET server-side technologies assignment and designed to replicate the core functionality of a real-world library management platform. The application provides a complete user flow starting from account registration and login, through browsing the library catalog, borrowing books, and managing borrowed items.

The system demonstrates full-stack ASP.NET Core MVC development with database integration, model validation, authentication flow, and CRUD-style interactions related to library operations. Unlike the earlier in-memory version, this assignment introduces persistent data storage using a database context, migrations, and database-backed tables for users, books, and borrow records. :contentReference[oaicite:0]{index=0} :contentReference[oaicite:1]{index=1}

## Key Features

- User registration with validation
- User login with credential checking against the database
- Dashboard displaying the logged-in user's information
- Browse all available books in the library
- Filter books by genre or author
- Borrow books when copies are available
- View borrowed books with borrow date and return deadline
- Return borrowed books
- Display overdue borrowing status
- Shared layout across all pages for a consistent UI
- Database integration using `DbContext` and `DbSet` models :contentReference[oaicite:2]{index=2} :contentReference[oaicite:3]{index=3}

## Technologies Used

- **C#**
- **ASP.NET Core MVC**
- **Entity Framework Core**
- **SQL Database**
- **Razor Views**
- **Bootstrap**
- **Data Annotations**

## Architecture and Design

The application follows the MVC architectural pattern:

- **Models** define the structure of users, books, and borrow records
- **Controllers** manage registration, login, dashboard navigation, and book actions
- **Views** provide the user interface through Razor pages
- **Database Context** handles persistent storage and table mappings
- **Repositories** organize application logic related to users, books, and borrowing

This structure keeps the application modular, maintainable, and easy to extend.

## Project Structure

```text
library-labs/
├── Controllers/
│   ├── AccountController.cs
│   ├── BooksController.cs
│   └── HomeController.cs
├── Data/
│   └── LibraryContext.cs
├── Models/
│   ├── Book.cs
│   ├── BorrowRecord.cs
│   ├── User.cs
│   └── ErrorViewModel.cs
├── Repositories/
│   ├── BookRepository.cs
│   ├── BorrowRepository.cs
│   └── UserRepository.cs
├── ViewModels/
│   └── SignUpViewModel.cs
├── Views/
│   ├── Account/
│   ├── Books/
│   ├── Home/
│   └── Shared/
├── Migrations/
├── wwwroot/
├── Program.cs
└── README.md
```
## How the Application Works

When the application starts, users are welcomed on the home page and can choose to either sign up for a new account or log in with existing credentials. During registration, the system validates all required fields, ensures the email is unique, checks that passwords match, and validates the phone number format before saving the user to the database.

After a successful login, the user is redirected to a dashboard displaying their information and navigation links to browse books, view borrowed books, or log out. The browse page displays all books stored in the database, including title, author, ISBN, genre, and availability status. Users can filter books by genre or author and borrow available titles.

The borrowed books page allows users to review the books they currently have checked out, along with borrow dates, return deadlines, and overdue indicators. Users can also return books directly from this page, updating the system accordingly.

## Learning Outcomes Demonstrated

This project demonstrates practical experience in:

- Building a database-driven ASP.NET Core MVC application
- Structuring a project using models, views, controllers, and repositories
- Implementing user registration and login workflows
- Applying server-side validation with data annotations
- Using Entity Framework Core with `DbContext`, migrations, and database updates
- Managing book availability and borrowing logic
- Creating a clean multi-page user experience with consistent navigation
- Designing a more professional and realistic web application

## Database Implementation

This project includes database support through a class inherited from `DbContext` with three `DbSet` properties:

- `Users`
- `Books`
- `BorrowRecords`

The application uses migrations and database update commands to create and manage the schema. The assignment also required populating the database with sample book records to support borrowing and browsing functionality.

## Limitations

This project was built to satisfy assignment requirements and focuses on core ASP.NET Core MVC and database concepts. It is intended as an academic project rather than a production deployment, so some advanced features such as password hashing, role-based authorization, and full admin management are not the main focus.

## Future Improvements

Potential future enhancements could include:

- Adding secure password hashing and stronger authentication
- Creating an administrator panel for managing books and users
- Adding search by title or ISBN
- Improving filtering and sorting options
- Sending reminders for overdue books
- Adding book cover images and richer UI design
- Implementing role-based access control

## Author

**Daniel Guillaumont**

## Notes

This project was created as part of a Sheridan College .NET assignment and is intended to showcase ASP.NET Core MVC development, database integration, validation, and clean application structure in a professional academic project.
