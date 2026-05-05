# 🎮 Game Zone

Game Zone is a simple and clean **ASP.NET Core MVC web application** for managing and browsing video games.  
It allows users to create, edit, view, and delete games with details like category, supported devices, description, and cover image.

---

## 🚀 Features

- 🎮 Add new games with full details
- ✏️ Edit existing games
- 🗑️ Delete games
- 📄 View game details page
- 🖼️ Upload and display game cover images
- 🏷️ Categories management (Sports, Action, Adventure, etc.)
- 💻 Supported devices (PC, PlayStation, Xbox, Nintendo Switch)
- 🔗 Many-to-many relationship between Games and Devices
- ⚡ Clean MVC architecture (Services, Controllers, ViewModels)

---

## 🏗️ Tech Stack

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server
- Bootstrap 5
- jQuery Validation
- HTML / CSS / JavaScript

---

## 🧠 Project Architecture

The project follows a clean layered architecture:

- **Controllers** → Handle HTTP requests
- **Services** → Business logic layer
- **Data Layer** → EF Core DbContext
- **Models** → Database entities
- **ViewModels** → Data transfer between UI and backend
- **Views** → Razor pages for UI

---

## 📂 Main Entities

- Game
- Category
- Device
- GameDevice (Many-to-Many relation)

---


