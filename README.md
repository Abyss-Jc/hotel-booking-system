# Hotel Booking System

## Overview

The Hotel Booking System is an enterprise-grade desktop application developed in **C#** and **.NET 8**. Utilizing **Windows Forms (WinForms)** for the presentation layer, the system provides a comprehensive suite of tools for hotel administration, room reservation management, asset tracking, and guest services. 

The codebase strictly adheres to **Clean Architecture** principles and implements the **Model-View-Presenter (MVP)** design pattern to ensure high maintainability, testability, and a clear separation of concerns.

## Architecture & Technologies

This solution is built using modern .NET development practices:
* **Language:** C# 12
* **Framework:** .NET 8.0
* **Presentation Layer:** Windows Forms (WinForms)
* **Design Pattern:** Model-View-Presenter (MVP)
* **Data Access / ORM:** Entity Framework Core (EF Core)
* **Dependency Injection:** Native .NET `Microsoft.Extensions.DependencyInjection`
* **Testing:** Unit Testing via `xUnit`/`NUnit` (in `HotelBookingSystem.Tests`)

## Key Features

The application provides role-based access control, delivering tailored functionalities for different user types:

### Administrator Module
* **Dashboard Analytics:** Centralized overview of hotel operations.
* **Property Management:** Create and configure multiple hotel branches and floor layouts.
* **Room Configuration:** Define room types, manage room availability, and oversee pricing.
* **Asset Management:** Track hotel inventory and allocate specific amenities (e.g., Minibars, Televisions) to individual rooms.
* **Reservation Oversight:** Monitor, approve, or modify guest bookings system-wide.
* **Food & Beverage Control:** Manage internal dining menus and oversee guest food orders.

### Customer Module
* **Authentication:** Secure user registration and system login.
* **Reservation System:** Search for available rooms, filter by preferences, and securely book accommodations.
* **Guest Services:** Browse hotel dining options and place in-room food orders.
* **Personal Dashboard:** View active reservations, booking history, and current service requests.

## Project Structure

The solution is divided into distinct, decoupled projects to enforce architectural boundaries:

* **`HotelBookingSystem.Domain`**: The core layer containing enterprise logic, business entities (e.g., `Hotel`, `Room`, `Booking`), enums, and custom domain exceptions. This layer has no external dependencies.
* **`HotelBookingSystem.Application`**: The application layer defining the business use cases. It includes service interfaces, Data Transfer Objects (DTOs), and validation logic.
* **`HotelBookingSystem.Infrastructure`**: The data access layer responsible for database interactions. It contains the EF Core `AppDbContext`, database migrations, and concrete implementations of application service interfaces.
* **`HotelBookingSystem.WinForms`**: The presentation layer. It contains the UI components (Forms), View interfaces, and Presenters that orchestrate the interaction between the user interface and the application services.
* **`SeedTool`**: A dedicated utility application designed to populate the database with initial required data (e.g., system roles, default administrator credentials, base room types) to facilitate streamlined deployment and testing.
* **`HotelBookingSystem.Tests`**: The testing suite dedicated to verifying the integrity of the domain rules and application logic.

## Getting Started

### Prerequisites
* Visual Studio 2022 (v17.8+ recommended) or JetBrains Rider
* .NET 8.0 SDK
* SQL Server (or Visual Studio LocalDB)

### Installation & Deployment

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/your-username/hotel-booking-system.git](https://github.com/your-username/hotel-booking-system.git)
   cd hotel-booking-system
   ```

2. **Configure the Database:**
   * Open the solution (`HotelBookingSystem.sln`) in your IDE.
   * Open the **Package Manager Console** (Visual Studio).
   * Ensure the `Default project` is set to `HotelBookingSystem.Infrastructure`.
   * Apply the Entity Framework migrations to generate the database schema:
     ```powershell
     Update-Database
     ```
   *(Note: Database connection strings can be modified in the application configuration or context factory if targeting a specific SQL Server instance).*

3. **Initialize System Data:**
   * Set the `SeedTool` project as your Startup Project.
   * Execute the application once. This will inject essential base data into the newly created database, including default administrative accounts.

4. **Launch the Application:**
   * Change the Startup Project to `HotelBookingSystem.WinForms`.
   * Run the project (`F5`) to start the desktop client.

## Design Patterns & Practices

* **Separation of Concerns:** By isolating the WinForms UI behind View interfaces, the application logic remains entirely contained within Presenters and Application Services.
* **Loose Coupling:** The `Application` layer dictates the contracts (Interfaces), while the `Infrastructure` layer provides the concrete implementations. These are bound together at runtime via Dependency Injection.
* **Entity Framework Migrations:** Database schema versioning is handled purely through EF Core Code-First migrations, ensuring synchronized schema deployments across environments.
