# ASP.NET Core MVC Solutions

This repository contains two ASP.NET Core MVC projects (`MVC_8` and `MVC_8_2`) built to fulfill specific architectural and UI requirements, including the Repository pattern, Dependency Injection, ViewModels, and Partial Views.

## Project 1: Trainee Management System (`MVC_8`)
This project manages Trainees, Tracks, and Courses, focusing on clean architecture, client-side optimization, and structured data access.

### How the Requirements Were Implemented:
* **EF Core Code First:** Implemented a `TraineesContext` inheriting from `DbContext`. The database schema (including the `1:M` Track-Trainee and `M:M` Trainee-Course relationships) was generated using Code-First migrations, which can be found in the `Migrations` folder.
* **Repositories & Custom Service Injection:** * Created a specific `RepoServices` folder.
  * Extracted data access logic into interfaces (e.g., `ITraineeRepository`, `ITrackRepository`, `ICourseRepository`).
  * Implemented these interfaces in service classes (e.g., `TraineeRepoService`) to keep the Controllers extremely clean.
  * Registered these services in `Program.cs` to utilize ASP.NET Core's built-in Dependency Injection container.
* **Bundling & Minification:** Added a `bundleconfig.json` file to bundle and minify CSS and JavaScript assets, improving the application's load time and performance.
* **TagHelpers:** Utilized built-in ASP.NET TagHelpers throughout the Views. Specifically, the `<environment>` tag helper is used (typically in `_Layout.cshtml`) to serve different scripts based on the environment (Development vs. Production), and `<partial>` is used to render shared components.
* **Client-Side Validation:** Utilized `jquery.validate` and `jquery.validate.unobtrusive` libraries. Included the `_ValidationScriptsPartial.cshtml` in the Create and Edit views to ensure user inputs are validated in the browser before hitting the server, combined with Data Annotations on the Models.

---

## Project 2: Customer & Product Management (`MVC_8_2`)
This project focuses on data presentation, reusability, and efficient data transfer between the controller and the view.

### How the Requirements Were Implemented:
* **Partial Views for Reusability (`_CardPartial`):** * Instead of duplicating the complex HTML/Bootstrap code for product cards, I created a reusable partial view at `Views/Shared/_CardPartial.cshtml`.
  * In `Product/Index.cshtml`, `Details.cshtml`, and `Delete.cshtml`, this partial view is invoked (e.g., `<partial name="_CardPartial" model="item" />`), making the UI code DRY (Don't Repeat Yourself) and easy to maintain.
* **Data Transfer using ViewModels:** * Created a dedicated `ViewModels` folder containing the `Product_Cust_ViewModel.cs` class.
  * **The Problem Solved:** The `Customer/Details` view needed to display both Customer specific info (ID, Name) AND a list of all products belonging to them. Passing two different models natively isn't possible.
  * **The Solution:** The `Product_Cust_ViewModel` acts as a wrapper. In the `CustomerController`, the `Details` action queries the database, populates this ViewModel with the Customer's data and their associated `List<Product>`, and passes this single, strongly-typed object to the View.