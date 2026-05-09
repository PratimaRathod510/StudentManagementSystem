# 🎓 Student Management System

A Full Stack Student Management System built with **ASP.NET Core Web API (.NET 8)** and **React JS**.

---

## 🛠️ Tech Stack

### Backend
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core 8
- SQL Server
- JWT Authentication
- Serilog Logging
- Swagger UI (OpenAPI)

### Frontend
- React JS
- Axios
- CSS3

---

## 📁 Project Structure

```
StudentManagementSystem/
│
├── 📁 Controllers/
│   ├── AuthController.cs           # Login & JWT Token
│   └── StudentsController.cs       # CRUD APIs
│
├── 📁 Services/
│   ├── IStudentService.cs          # Service Interface
│   └── StudentService.cs           # Business Logic
│
├── 📁 Repositories/
│   ├── IStudentRepository.cs       # Repository Interface
│   └── StudentRepository.cs        # Database Queries
│
├── 📁 Models/
│   └── Student.cs                  # Student Entity
│
├── 📁 DTOs/
│   └── StudentDto.cs               # Data Transfer Objects
│
├── 📁 Data/
│   └── AppDbContext.cs             # Entity Framework DbContext
│
├── 📁 Middleware/
│   └── ExceptionMiddleware.cs      # Global Exception Handling
│
├── 📄 Program.cs                   # App Configuration
└── 📄 appsettings.json             # App Settings

student-ui/
│
├── 📁 src/
│   ├── 📁 components/
│   │   ├── Login.js                # Login Page
│   │   ├── Login.css
│   │   ├── StudentList.js          # Students Table
│   │   ├── StudentList.css
│   │   ├── StudentForm.js          # Add/Edit Form
│   │   └── StudentForm.css
│   │
│   ├── 📁 services/
│   │   └── api.js                  # API Calls (Axios)
│   │
│   ├── App.js                      # Main App Component
│   ├── App.css
│   └── index.js
│
└── 📄 package.json
```

---

## ⚙️ Prerequisites

Make sure you have the following installed:

| Tool | Version |
|------|---------|
| Visual Studio 2022 | Latest |
| .NET SDK | 8.0 |
| SQL Server | Express / Developer |
| SSMS | Latest |
| Node.js | v18+ |
| Git | Latest |

---

## 🚀 Setup Instructions

### 1️⃣ Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/StudentManagementSystem.git
cd StudentManagementSystem
```

---

### 2️⃣ Backend Setup

#### Step 1 — Update `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "YourSuperSecretKey1234567890ABCDEF",
    "Issuer": "StudentAPI",
    "Audience": "StudentClient"
  },
  "AllowedHosts": "*"
}
```

#### Step 2 — Run Database Migrations

Open **Package Manager Console** in Visual Studio and run:

```bash
Add-Migration InitialCreate
Update-Database
```

#### Step 3 — Run Backend

Press **F5** in Visual Studio

- Backend URL: `https://localhost:7140`
- Swagger UI: `https://localhost:7140/swagger`

---

### 3️⃣ Frontend Setup

#### Step 1 — Go to student-ui folder

```bash
cd student-ui
```

#### Step 2 — Install Dependencies

```bash
npm install
```

#### Step 3 — Start React App

```bash
npm start
```

- Frontend URL: `http://localhost:3000`

---

## 🔐 API Endpoints

### Auth Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/login` | Login & get JWT token | ❌ No |

### Student Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/students` | Get all students | ✅ Yes |
| GET | `/api/students/{id}` | Get student by ID | ✅ Yes |
| POST | `/api/students` | Add new student | ✅ Yes |
| PUT | `/api/students/{id}` | Update student | ✅ Yes |
| DELETE | `/api/students/{id}` | Delete student | ✅ Yes |

---

## 🔑 Login Credentials

```
Username: admin
Password: admin123
```

---

## 🧪 How to Test APIs in Swagger

1. Open `https://localhost:7140/swagger`
2. Go to **POST /api/auth/login**
3. Click **Try it out**
4. Enter credentials:
```json
{
  "username": "admin",
  "password": "admin123"
}
```
5. Copy the token from response
6. Click **Authorize** button at top
7. Enter: `Bearer YOUR_TOKEN`
8. Now test any Student API

---

## ✅ Features

- 🔐 **JWT Authentication** — Secure all API endpoints
- 🛡️ **Global Exception Handling** — Middleware catches all errors
- 📝 **Serilog Logging** — Console logging for all operations
- 📖 **Swagger UI** — Interactive API documentation
- 🏗️ **Layered Architecture** — Controller → Service → Repository
- ⚛️ **React UI** — Login, List, Add, Edit, Delete students
- ✅ **Form Validation** — Client side validation with error messages
- 🌐 **CORS Configured** — React and API communicate properly

---

## 🗄️ Database Schema

```sql
CREATE TABLE Students (
    Id          INT PRIMARY KEY IDENTITY(1,1),
    Name        NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(100) NOT NULL,
    Age         INT,
    Course      NVARCHAR(100),
    CreatedDate DATETIME DEFAULT GETDATE()
);
```

---

## 📸 Pages

| Page | Description |
|------|-------------|
| Login | JWT based login page |
| Students List | Table with all students, Edit & Delete buttons |
| Add Student | Form to add new student with validation |
| Edit Student | Pre-filled form to update student |

---

## 👨‍💻 Author

Developed as part of **Zest India IT Pvt Ltd** Technical Assignment for Full Stack Developer position.

---

## 📃 License

This project is for assignment purposes only.