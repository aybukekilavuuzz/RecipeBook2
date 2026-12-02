
# 🍽️ RecipeBook – Personal Recipe Book

RecipeBook is a C# Windows Forms desktop application designed to help users create, organize, manage, and personalize their own recipe collections.

With an intuitive graphical user interface, users can easily add recipes, explore food categories, save their favorite dishes, and manage recipe images.

## ✨ Features

- **Recipe Management:** Add, edit, and delete recipes.
- **Category Organization:** Browse recipes by food categories.
- **Favorites:** Mark recipes as favorites for quick access.
- **Search & Filtering:** Find recipes using search and filtering options.
- **Recipe Details:** View ingredients, preparation steps, cooking time, and difficulty level.
- **Image Support:** Add cover images and step-by-step cooking images.
- **JSON Data Storage:** Save recipe information locally using JSON.
- **Portable Image Storage:** Store images within the application's dedicated Images directory.

## 🥗 Recipe Categories

- Soups
- Main Courses
- Breakfast
- Snacks & Appetizers
- Salads & Mezes
- Beverages
- Desserts

## 🛠️ Technologies

- **Language:** C#
- **Framework:** .NET Windows Forms
- **Data Storage:** JSON
- **Development Environment:** Visual Studio / Visual Studio Code
- **Version Control:** Git & GitHub

## 📂 Project Structure

```text
RecipeBookApp/
│
├── Controls/
├── Interfaces/
├── Models/
├── Services/
├── Utilities/
├── Data/
├── Images/
├── MainForm.cs
└── Program.cs
```

## 🚀 Getting Started

### Prerequisites

- Windows operating system
- Compatible .NET SDK

### Installation

1. Clone this repository:

```bash
git clone https://github.com/aybukekilavuuzz/RecipeBook2
```

2. Navigate to the project directory:

```bash
cd RecipeBookApp
```

3. Restore dependencies:

```bash
dotnet restore
```

4. Build the project:

```bash
dotnet build
```

5. Run the application:

```bash
dotnet run
```

## 💾 Data and Image Storage

RecipeBook uses JSON-based local storage to preserve recipe information.

Recipe images are stored in the application's Images directory instead of relying on absolute file paths tied to a specific computer.

To preserve recipes and images when transferring the application, the corresponding Data and Images directories should be kept together.

## 🎯 Project Objectives

This project was developed as part of an Object-Oriented Programming course.

The main objectives are:

- Applying Object-Oriented Programming (OOP) principles.
- Developing desktop applications using C#.
- Designing user-friendly graphical interfaces.
- Implementing JSON-based data persistence.
- Practicing modular software architecture.
- Improving file and image management skills.

## 👩‍💻 Contributors

Developed as a team academic project.

---

**RecipeBook – Your recipes, organized in one place!** 🍳
