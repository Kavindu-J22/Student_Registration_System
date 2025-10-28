# Student Registration System

A comprehensive web-based application for educational institutes to manage student registrations and subject enrollments efficiently.

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-9.0-blue)
![MySQL](https://img.shields.io/badge/MySQL-8.0-orange)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-purple)
![License](https://img.shields.io/badge/License-MIT-green)

## 📋 Table of Contents
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Configuration](#configuration)
- [Running the Application](#running-the-application)
- [Project Structure](#project-structure)
- [Database Schema](#database-schema)
- [Documentation](#documentation)
- [Screenshots](#screenshots)
- [Contributing](#contributing)
- [License](#license)

## ✨ Features

### Student Management
- ✅ Register new students with comprehensive information
- ✅ View, edit, and delete student records
- ✅ Track student status (Active/Inactive)
- ✅ Unique email validation
- ✅ Complete address management

### Subject Management
- ✅ Create and manage course subjects
- ✅ Define subject codes, credits, and descriptions
- ✅ Assign instructors and departments
- ✅ Track subject status

### Enrollment Management
- ✅ Enroll students in multiple subjects
- ✅ View enrollment history
- ✅ Track enrollment dates and status
- ✅ Calculate total credits
- ✅ Unenroll students from subjects

### Dashboard & Analytics
- ✅ Real-time statistics (Total Students, Active Students, Total Subjects, Total Enrollments)
- ✅ Recently registered students
- ✅ Quick action buttons
- ✅ Intuitive navigation

### User Interface
- ✅ Professional and modern design
- ✅ Responsive layout (mobile, tablet, desktop)
- ✅ Bootstrap 5 styling
- ✅ Font Awesome icons
- ✅ Gradient color schemes
- ✅ Smooth animations and transitions

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 9.0 MVC
- **Language**: C# 12
- **ORM**: Entity Framework Core 9.0.10
- **Database Provider**: Pomelo.EntityFrameworkCore.MySql 9.0.0

### Frontend
- **Template Engine**: Razor Views
- **CSS Framework**: Bootstrap 5.3
- **Icons**: Font Awesome 6.4.0
- **JavaScript**: Vanilla JS

### Database
- **DBMS**: MySQL 8.0+
- **Connection**: ADO.NET via Entity Framework Core

### Development Tools
- **IDE**: Visual Studio Code / Visual Studio 2022
- **Version Control**: Git
- **Package Manager**: NuGet
- **Migration Tool**: dotnet-ef CLI

## 📦 Prerequisites

Before you begin, ensure you have the following installed:

1. **.NET SDK 9.0 or later**
   - Download from: https://dotnet.microsoft.com/download
   - Verify installation: `dotnet --version`

2. **MySQL Server 8.0 or later**
   - Download from: https://dev.mysql.com/downloads/mysql/
   - Ensure MySQL service is running

3. **Git** (optional, for cloning)
   - Download from: https://git-scm.com/downloads

4. **Code Editor**
   - Visual Studio 2022 (recommended)
   - OR Visual Studio Code with C# extension

## 🚀 Installation

### Step 1: Clone or Download the Project

```bash
# Clone the repository
git clone <repository-url>
cd Student_Registration_System

# OR download and extract the ZIP file
```

### Step 2: Install .NET EF Tools

```bash
dotnet tool install --global dotnet-ef
```

### Step 3: Restore NuGet Packages

```bash
cd StudentRegistrationSystem
dotnet restore
```

## ⚙️ Configuration

### Step 1: Configure Database Connection

1. Open `appsettings.json` in the `StudentRegistrationSystem` folder
2. Update the connection string with your MySQL credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StudentRegistrationDB;User=root;Password=YOUR_PASSWORD;Port=3306;"
  }
}
```

Replace `YOUR_PASSWORD` with your MySQL root password.

### Step 2: Create Database and Apply Migrations

```bash
# Create the database and tables
dotnet ef database update
```

This will:
- Create the `StudentRegistrationDB` database
- Create tables: `Students`, `Subjects`, `StudentSubjects`
- Seed initial data (5 sample subjects)

## ▶️ Running the Application

### Development Mode

```bash
# Navigate to project directory
cd StudentRegistrationSystem

# Run the application
dotnet run
```

The application will start and display:
```
Now listening on: http://localhost:5216
```

Open your browser and navigate to: **http://localhost:5216**

### Production Mode

```bash
# Build the application
dotnet build --configuration Release

# Run in production mode
dotnet run --configuration Release
```

## 📁 Project Structure

```
Student_Registration_System/
├── StudentRegistrationSystem/
│   ├── Controllers/
│   │   ├── HomeController.cs          # Dashboard controller
│   │   ├── StudentsController.cs      # Student CRUD operations
│   │   └── SubjectsController.cs      # Subject CRUD operations
│   ├── Data/
│   │   └── ApplicationDbContext.cs    # Database context
│   ├── Models/
│   │   ├── Student.cs                 # Student entity
│   │   ├── Subject.cs                 # Subject entity
│   │   └── StudentSubject.cs          # Enrollment entity
│   ├── Views/
│   │   ├── Home/
│   │   │   └── Index.cshtml           # Dashboard view
│   │   ├── Students/
│   │   │   ├── Index.cshtml           # Student list
│   │   │   ├── Create.cshtml          # Register student
│   │   │   ├── Edit.cshtml            # Edit student
│   │   │   ├── Details.cshtml         # Student details
│   │   │   ├── Delete.cshtml          # Delete confirmation
│   │   │   └── EnrollSubjects.cshtml  # Manage enrollments
│   │   ├── Subjects/
│   │   │   ├── Index.cshtml           # Subject list
│   │   │   ├── Create.cshtml          # Create subject
│   │   │   ├── Edit.cshtml            # Edit subject
│   │   │   ├── Details.cshtml         # Subject details
│   │   │   └── Delete.cshtml          # Delete confirmation
│   │   └── Shared/
│   │       └── _Layout.cshtml         # Main layout template
│   ├── wwwroot/
│   │   └── css/
│   │       └── site.css               # Custom styles
│   ├── Migrations/                    # EF Core migrations
│   ├── appsettings.json               # Configuration
│   ├── Program.cs                     # Application entry point
│   └── StudentRegistrationSystem.csproj
├── Documentation/
│   ├── Software_Engineering_Documentation.md
│   └── User_Manual.md
└── README.md
```

## 🗄️ Database Schema

### Students Table
- `StudentId` (PK, Auto-increment)
- `FirstName`, `LastName`, `Email` (Unique), `PhoneNumber`
- `DateOfBirth`, `Address`, `City`, `Country`, `PostalCode`
- `RegistrationDate`, `IsActive`

### Subjects Table
- `SubjectId` (PK, Auto-increment)
- `SubjectCode` (Unique), `SubjectName`, `Description`
- `Credits`, `Department`, `Instructor`, `IsActive`

### StudentSubjects Table (Junction)
- `StudentSubjectId` (PK, Auto-increment)
- `StudentId` (FK), `SubjectId` (FK)
- `EnrollmentDate`, `Status`

**Relationships**: Many-to-Many (Student ↔ Subject)

## 📚 Documentation

Comprehensive documentation is available in the `Documentation/` folder:

1. **Software Engineering Documentation** (`Software_Engineering_Documentation.md`)
   - SDLC methodology (Interactive Waterfall Model)
   - Software design methods and techniques
   - Use case diagrams
   - Entity-Relationship diagrams
   - System architecture
   - Technology stack details

2. **User Manual** (`User_Manual.md`)
   - Getting started guide
   - Feature walkthroughs
   - Step-by-step instructions
   - Troubleshooting guide
   - Best practices

## 🖼️ Screenshots

### Dashboard
- Real-time statistics cards
- Quick action buttons
- Recently registered students list

### Student Management
- Comprehensive student list with search and filters
- Detailed student registration form
- Student details with enrolled subjects
- Enrollment management interface

### Subject Management
- Subject list with department and instructor info
- Subject creation form with validation
- Subject details with enrolled students

## 🧪 Testing

### Manual Testing Checklist

- [ ] Register a new student
- [ ] Edit student information
- [ ] View student details
- [ ] Create a new subject
- [ ] Edit subject information
- [ ] Enroll student in subjects
- [ ] Unenroll student from subjects
- [ ] View dashboard statistics
- [ ] Delete student (with cascade)
- [ ] Delete subject (with cascade)
- [ ] Test form validation
- [ ] Test responsive design on mobile

### Database Testing

```bash
# Connect to MySQL
mysql -u root -p

# Use the database
USE StudentRegistrationDB;

# Check tables
SHOW TABLES;

# View data
SELECT * FROM Students;
SELECT * FROM Subjects;
SELECT * FROM StudentSubjects;
```

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👥 Authors

- **Developer**: [Your Name]
- **Organization**: Education Institute

## 🙏 Acknowledgments

- ASP.NET Core Team for the excellent framework
- Bootstrap Team for the responsive CSS framework
- Font Awesome for the icon library
- MySQL Team for the robust database system

## 📞 Support

For support, please contact:
- Email: support@example.com
- Documentation: See `Documentation/` folder
- Issues: Create an issue in the repository

---

**Built with ❤️ using ASP.NET Core 9.0 and MySQL**

