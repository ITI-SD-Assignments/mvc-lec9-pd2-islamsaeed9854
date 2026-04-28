# ASP.NET Core MVC: Identity, Routing & External Authentication

This repository contains the continuation of the Trainee Management System (updated with custom authentication and advanced routing) and a new project dedicated to implementing third-party OAuth login providers.

---

## Project 1: Trainee Management System - Advanced (`MVC_8`)

This project builds upon the previous Day 8 assignment by integrating ASP.NET Core Identity for security and applying explicit attribute-based routing.

### 🔑 How the Requirements Were Implemented:

* **ASP.NET Core Identity Integration:** * Reconfigured the `TraineesContext` to inherit from `IdentityDbContext`.
  * Created an `AccountController` utilizing `UserManager` and `SignInManager` to handle secure user authentication, specifically implementing **Register**, **Login**, and **Logout** actions with customized ViewModels (`RegisterViewModel`, `LoginViewModel`).
* **Extending `IdentityUser` (`Client` Class):** * Instead of using the default Identity user, I created a custom `Client` model that inherits from `IdentityUser`.
  * Added the requested custom properties: `FirstName`, `LastName`, `Nationality`, and `EducationLevel`.
  * Ran an Entity Framework migration (`AddIdentityAndClient`) to update the AspNetUsers database table with these new columns.
* **Attribute Routing & Route Prefixes:** * In the `TrackController`, I bypassed standard conventional routing by applying `[Route]` attributes directly to the controller class (acting as a Route Prefix) and its action methods. This explicitly defines the URL structure for Track-related operations.
* **Route Constraints:** * Applied inline route constraints inside the action method routing templates (e.g., specifying `{id:int}` in the route attribute). This ensures that specific routes only fire when the provided URL parameter strictly matches the expected data type (like an integer ID), preventing invalid routing requests before they even hit the method body.

---

## Project 2: External Authentication Providers (`MVC_9`)

A dedicated ASP.NET Core MVC application scaffolded with the "Individual User Accounts" template to demonstrate third-party OAuth logins.

### 🔑 How the Requirements Were Implemented:

* **Individual User Auth Template:** Scaffolded the project using the built-in identity UI to generate standard login and registration pages automatically. Data is managed via `ApplicationDbContext`.
* **Google External Login:** * Installed the `Microsoft.AspNetCore.Authentication.Google` package.
  * In `Program.cs`, I chained the `.AddGoogle()` method to the authentication services. 
  * Configured the `ClientId` and `ClientSecret` (obtained from the Google Cloud Console) to allow users to sign in securely using their Google accounts.
* **Second Provider (Microsoft Account):** * Installed the `Microsoft.AspNetCore.Authentication.MicrosoftAccount` package.
  * Added the `.AddMicrosoftAccount()` service configuration in `Program.cs` alongside Google, allowing users a secondary external provider choice for registration and login.