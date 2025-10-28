# Student Registration System - Quick Start Guide

## 🚀 Get Started in 5 Minutes!

This guide will help you get the Student Registration System up and running quickly.

---

## Prerequisites Checklist

Before you begin, make sure you have:

- [ ] **.NET SDK 9.0** installed ([Download](https://dotnet.microsoft.com/download))
- [ ] **MySQL Server 8.0+** installed and running ([Download](https://dev.mysql.com/downloads/mysql/))
- [ ] **MySQL root password** ready
- [ ] **Code editor** (Visual Studio Code or Visual Studio 2022)

---

## Step 1: Install .NET EF Tools (1 minute)

Open a terminal/command prompt and run:

```bash
dotnet tool install --global dotnet-ef
```

**Verify installation**:
```bash
dotnet ef --version
```

You should see: `Entity Framework Core .NET Command-line Tools 9.0.x`

---

## Step 2: Configure Database Connection (2 minutes)

1. Navigate to the project folder:
   ```
   Student_Registration_System/StudentRegistrationSystem/
   ```

2. Open `appsettings.json` in your code editor

3. Update the MySQL password in the connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=StudentRegistrationDB;User=root;Password=YOUR_PASSWORD_HERE;Port=3306;"
     }
   }
   ```

4. Replace `YOUR_PASSWORD_HERE` with your MySQL root password

5. Save the file

---

## Step 3: Create Database (1 minute)

Open a terminal in the `StudentRegistrationSystem` folder and run:

```bash
dotnet ef database update
```

**What this does**:
- ✅ Creates the `StudentRegistrationDB` database
- ✅ Creates 3 tables: Students, Subjects, StudentSubjects
- ✅ Adds 5 sample subjects (CS101, MATH201, ENG101, PHY101, CHEM101)

**Expected output**:
```
Build started...
Build succeeded.
Done.
```

---

## Step 4: Run the Application (1 minute)

In the same terminal, run:

```bash
dotnet run
```

**Expected output**:
```
Now listening on: http://localhost:5216
Application started. Press Ctrl+C to shut down.
```

---

## Step 5: Open in Browser

Open your web browser and navigate to:

```
http://localhost:5216
```

**You should see the Dashboard with**:
- 📊 Statistics cards (Total Students, Active Students, Total Subjects, Total Enrollments)
- 🎯 Quick action buttons
- 📋 Recently registered students section

---

## 🎉 Congratulations!

Your Student Registration System is now running!

---

## What to Do Next?

### Try These Features:

#### 1. Register Your First Student
1. Click **"Register New Student"** button on the dashboard
2. Fill in the form:
   - First Name: John
   - Last Name: Doe
   - Email: john.doe@example.com
   - Phone: +1234567890
   - Date of Birth: 2000-01-01
   - Address: 123 Main Street
   - City: New York
   - Country: USA
   - Postal Code: 10001
3. Click **"Register Student"**
4. ✅ Success! You'll see a confirmation message

#### 2. View Available Subjects
1. Click **"Subjects"** in the navigation menu
2. You'll see 5 pre-loaded subjects:
   - CS101 - Introduction to Computer Science (3 credits)
   - MATH201 - Calculus II (4 credits)
   - ENG101 - English Composition (3 credits)
   - PHY101 - Physics I (4 credits)
   - CHEM101 - General Chemistry (4 credits)

#### 3. Enroll Student in Subjects
1. Go to **Students** → Click the **book icon** (📚) next to John Doe
2. On the right panel, you'll see available subjects
3. Click **"Enroll"** next to CS101
4. Click **"Enroll"** next to MATH201
5. ✅ John is now enrolled in 2 subjects (7 total credits)!

#### 4. View Student Details
1. Go to **Students** → Click the **eye icon** (👁️) next to John Doe
2. You'll see:
   - Personal information
   - Address details
   - Enrolled subjects with total credits

---

## Common Commands

### Start the Application
```bash
cd StudentRegistrationSystem
dotnet run
```

### Stop the Application
Press `Ctrl + C` in the terminal

### Rebuild the Application
```bash
dotnet build
```

### Reset the Database (⚠️ Deletes all data)
```bash
dotnet ef database drop --force
dotnet ef database update
```

### View Database Migrations
```bash
dotnet ef migrations list
```

---

## Troubleshooting

### Problem: "Cannot connect to MySQL server"
**Solution**:
1. Check if MySQL service is running:
   - Windows: Open Services → Find MySQL80 → Ensure it's "Running"
   - Mac/Linux: `sudo systemctl status mysql`
2. Verify your password in `appsettings.json`
3. Verify MySQL is running on port 3306

### Problem: "dotnet ef command not found"
**Solution**:
```bash
dotnet tool install --global dotnet-ef
```

### Problem: "Build failed"
**Solution**:
```bash
dotnet restore
dotnet build
```

### Problem: "Port 5216 already in use"
**Solution**:
1. Stop any other instance of the application
2. Or change the port in `Properties/launchSettings.json`

### Problem: "Email already exists" when registering student
**Solution**: Each student must have a unique email. Use a different email address.

---

## Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| Stop application | `Ctrl + C` |
| Refresh browser | `F5` |
| Open browser DevTools | `F12` |
| Find on page | `Ctrl + F` |

---

## Default Data

After running `dotnet ef database update`, you'll have:

### Subjects (5 pre-loaded)
1. **CS101** - Introduction to Computer Science (3 credits, Computer Science Dept, Dr. Smith)
2. **MATH201** - Calculus II (4 credits, Mathematics Dept, Prof. Johnson)
3. **ENG101** - English Composition (3 credits, English Dept, Dr. Williams)
4. **PHY101** - Physics I (4 credits, Physics Dept, Dr. Brown)
5. **CHEM101** - General Chemistry (4 credits, Chemistry Dept, Prof. Davis)

### Students
- None (you'll add your own)

### Enrollments
- None (you'll create your own)

---

## File Locations

| File | Location | Purpose |
|------|----------|---------|
| Configuration | `appsettings.json` | Database connection string |
| Database Context | `Data/ApplicationDbContext.cs` | Database configuration |
| Student Model | `Models/Student.cs` | Student entity definition |
| Subject Model | `Models/Subject.cs` | Subject entity definition |
| Student Controller | `Controllers/StudentsController.cs` | Student business logic |
| Subject Controller | `Controllers/SubjectsController.cs` | Subject business logic |
| Custom Styles | `wwwroot/css/site.css` | Custom CSS styling |

---

## URLs Reference

| Page | URL |
|------|-----|
| Dashboard | http://localhost:5216/ |
| Students List | http://localhost:5216/Students |
| Register Student | http://localhost:5216/Students/Create |
| Subjects List | http://localhost:5216/Subjects |
| Add Subject | http://localhost:5216/Subjects/Create |

---

## Next Steps

### Learn More
- 📖 Read the **User Manual** (`Documentation/User_Manual.md`)
- 📚 Review **Software Engineering Documentation** (`Documentation/Software_Engineering_Documentation.md`)
- 🧪 Check **Testing Report** (`Documentation/Testing_Report.md`)

### Customize the System
1. **Change Colors**: Edit `wwwroot/css/site.css`
2. **Add Fields**: Modify models in `Models/` folder
3. **Change Layout**: Edit `Views/Shared/_Layout.cshtml`
4. **Add Features**: Create new controllers and views

### Deploy to Production
1. Update `appsettings.json` with production database
2. Build in Release mode: `dotnet build --configuration Release`
3. Publish: `dotnet publish --configuration Release`
4. Deploy to your web server (IIS, Azure, AWS, etc.)

---

## Support & Resources

### Documentation
- 📁 All documentation in `Documentation/` folder
- 📄 README.md in project root

### Get Help
- Check the **User Manual** for detailed instructions
- Review the **Troubleshooting** section above
- Check application logs in the terminal

### Report Issues
- Document the error message
- Note the steps to reproduce
- Check the terminal output for detailed error logs

---

## System Requirements Summary

| Component | Requirement |
|-----------|-------------|
| .NET SDK | 9.0 or later |
| MySQL | 8.0 or later |
| Browser | Chrome, Firefox, Edge, Safari (latest) |
| RAM | 4GB minimum, 8GB recommended |
| Disk Space | 500MB for application + database |
| OS | Windows 10/11, macOS 10.15+, Linux |

---

## Quick Reference Card

### Essential Commands
```bash
# Navigate to project
cd StudentRegistrationSystem

# Run application
dotnet run

# Stop application
Ctrl + C

# Update database
dotnet ef database update

# Build project
dotnet build
```

### Essential URLs
- Dashboard: http://localhost:5216
- Students: http://localhost:5216/Students
- Subjects: http://localhost:5216/Subjects

### Database Info
- Database Name: `StudentRegistrationDB`
- Server: `localhost:3306`
- User: `root`
- Tables: `Students`, `Subjects`, `StudentSubjects`

---

## 🎓 You're All Set!

The Student Registration System is now ready to use. Enjoy managing your students and subjects!

For detailed information, refer to the comprehensive documentation in the `Documentation/` folder.

**Happy Learning! 📚**

