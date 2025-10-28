# 📝 Tasks-Management-App


A simple and efficient **Task Management Application** built with **ASP.NET Core MVC** and **SQL Server**.  
This app allows users to create, update, filter, and delete tasks with category and status management.

---

## 🚀 Features

- ✅ Add, Edit, and Delete Tasks  
- 📂 Organize tasks by **Category** and **Status**  
- 🔍 Filter tasks (by due date, category, or completion status)  
- 🗓️ Set and manage due dates  
- 🧭 MVC architecture with Razor views  
- 🔐 Entity Framework Core for data persistence  
- 💾 SQL Server database integration

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-------------|
| **Frontend** | Razor Pages, Bootstrap, HTML, CSS |
| **Backend** | ASP.NET Core MVC (.NET 8 / .NET 7) |
| **Database** | Microsoft SQL Server |
| **ORM** | Entity Framework Core |
| **IDE** | Visual Studio / VS Code |

---

## 🧩 Project Structure

TodoApp/
│
├── Controllers/
│ ├── HomeController.cs
│ ├── TodoController.cs
│
├── Models/
│ ├── TodoItem.cs
│ ├── Category.cs
│ ├── Status.cs
│ ├── Filters.cs
│
├── Data/
│ └── TodoContext.cs
│
├── Views/
│ ├── Todo/
│ ├── Shared/
│
├── wwwroot/
│ ├── css/
│ ├── js/
│
├── appsettings.json
├── Program.cs
├── TodoApp.csproj
└── README.md


### 1️⃣ Prerequisites
Make sure you have the following installed:
- [.NET SDK 8.0 or 7.0](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server)
- [Visual Studio](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

---

### 2️⃣ Clone the Repository

```bash
git clone https://github.com/yourusername/TodoApp.git
cd TodoApp
