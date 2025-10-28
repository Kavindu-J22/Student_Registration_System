# Student Registration System - User Manual

## Table of Contents
1. [Introduction](#introduction)
2. [Getting Started](#getting-started)
3. [Dashboard](#dashboard)
4. [Student Management](#student-management)
5. [Subject Management](#subject-management)
6. [Enrollment Management](#enrollment-management)
7. [Troubleshooting](#troubleshooting)

---

## Introduction

### Welcome
Welcome to the Student Registration System! This application helps educational institutes manage student registrations and subject enrollments efficiently.

### System Requirements
- **Web Browser**: Chrome, Firefox, Edge, or Safari (latest versions)
- **Internet Connection**: Required for accessing the system
- **Screen Resolution**: Minimum 1024x768 (responsive design supports mobile devices)

### Key Features
- ✅ Register and manage students
- ✅ Create and manage subjects
- ✅ Enroll students in subjects
- ✅ View real-time statistics
- ✅ Track enrollment history
- ✅ Professional and intuitive interface

---

## Getting Started

### Accessing the System
1. Open your web browser
2. Navigate to: `http://localhost:5216` (or your configured URL)
3. The Dashboard will be displayed automatically

### Navigation
The system has a simple navigation menu at the top:
- **Dashboard**: Home page with statistics and quick actions
- **Students**: Manage student records
- **Subjects**: Manage course subjects

---

## Dashboard

### Overview
The Dashboard provides a quick overview of your system's current state.

### Statistics Cards
The dashboard displays four key metrics:

1. **Total Students**: Total number of registered students
2. **Active Students**: Number of currently active students
3. **Total Subjects**: Total number of available subjects
4. **Total Enrollments**: Total number of student-subject enrollments

### Quick Actions
The dashboard provides quick access to common tasks:
- **Register New Student**: Opens the student registration form
- **Add New Subject**: Opens the subject creation form
- **View All Students**: Displays the complete student list
- **View All Subjects**: Displays the complete subject list

### Recently Registered Students
The dashboard shows the 5 most recently registered students with:
- Student name
- Email address
- Phone number
- Registration date

Click on any student to view their full details.

---

## Student Management

### Viewing Students

#### Student List
1. Click **"Students"** in the navigation menu
2. The system displays all registered students in a table with:
   - Student ID
   - Full Name
   - Email
   - Phone Number
   - Registration Date
   - Status (Active/Inactive)
   - Action buttons

#### Student Details
1. From the student list, click the **eye icon** (👁️) next to a student
2. The system displays:
   - **Personal Information**: Name, email, phone, date of birth, registration date, status
   - **Address Information**: Street address, city, country, postal code
   - **Enrolled Subjects**: List of subjects the student is enrolled in with credits

### Registering a New Student

1. Click **"Students"** → **"Register New Student"** (or use Dashboard quick action)
2. Fill in the required information:

   **Personal Information**:
   - First Name (required, max 50 characters)
   - Last Name (required, max 50 characters)
   - Email (required, must be valid email format, unique)
   - Phone Number (required, max 20 characters)
   - Date of Birth (required)

   **Address Information**:
   - Address (required, max 200 characters)
   - City (optional, max 50 characters)
   - Country (optional, max 50 characters)
   - Postal Code (optional, max 20 characters)

   **Status**:
   - Is Active (checkbox, checked by default)

3. Click **"Register Student"** to save
4. The system validates the data and displays:
   - Success message if registration is successful
   - Error messages if validation fails

5. You will be redirected to the student list

### Editing Student Information

1. From the student list, click the **edit icon** (✏️) next to a student
2. The system displays the edit form with current information
3. Modify the desired fields
4. Click **"Save Changes"** to update
5. Click **"Cancel"** to discard changes

**Note**: Student ID and Registration Date cannot be modified.

### Deleting a Student

1. From the student list, click the **delete icon** (🗑️) next to a student
2. The system displays a confirmation page with student details
3. Review the warning: "This action cannot be undone. All enrollment records for this student will also be deleted."
4. Click **"Delete Student"** to confirm deletion
5. Click **"Cancel"** to abort the operation

**Warning**: Deleting a student will permanently remove:
- Student record
- All enrollment records for that student

---

## Subject Management

### Viewing Subjects

#### Subject List
1. Click **"Subjects"** in the navigation menu
2. The system displays all subjects in a table with:
   - Subject Code
   - Subject Name
   - Department
   - Instructor
   - Credits
   - Status (Active/Inactive)
   - Action buttons

#### Subject Details
1. From the subject list, click the **eye icon** (👁️) next to a subject
2. The system displays:
   - **Subject Information**: Code, name, description, credits, department, instructor, status
   - **Enrolled Students**: List of students enrolled in this subject

### Creating a New Subject

1. Click **"Subjects"** → **"Add New Subject"** (or use Dashboard quick action)
2. Fill in the required information:

   **Subject Information**:
   - Subject Code (required, max 20 characters, unique, e.g., "CS101")
   - Subject Name (required, max 100 characters)
   - Description (optional, text area)
   - Credits (required, number between 1-10)
   - Department (optional, max 100 characters, e.g., "Computer Science")
   - Instructor (optional, max 100 characters, e.g., "Dr. Smith")

   **Status**:
   - Is Active (checkbox, checked by default)

3. Click **"Create Subject"** to save
4. The system validates the data and displays:
   - Success message if creation is successful
   - Error messages if validation fails

5. You will be redirected to the subject list

### Editing Subject Information

1. From the subject list, click the **edit icon** (✏️) next to a subject
2. The system displays the edit form with current information
3. Modify the desired fields
4. Click **"Save Changes"** to update
5. Click **"Cancel"** to discard changes

**Note**: Subject ID cannot be modified.

### Deleting a Subject

1. From the subject list, click the **delete icon** (🗑️) next to a subject
2. The system displays a confirmation page with subject details
3. Review the warning: "This action cannot be undone. All enrollment records for this subject will also be deleted."
4. Click **"Delete Subject"** to confirm deletion
5. Click **"Cancel"** to abort the operation

**Warning**: Deleting a subject will permanently remove:
- Subject record
- All enrollment records for that subject

---

## Enrollment Management

### Enrolling Students in Subjects

#### Method 1: From Student Details
1. Navigate to **Students** → Click **eye icon** on a student
2. In the "Enrolled Subjects" section, click **"Enroll More"**
3. The system displays two panels:
   - **Left Panel**: Currently enrolled subjects with unenroll buttons
   - **Right Panel**: Available subjects with enroll buttons
4. Click **"Enroll"** button next to any available subject
5. The subject is immediately added to the enrolled list
6. The system displays a success message

#### Method 2: From Student List
1. Navigate to **Students**
2. Click the **book icon** (📚) next to a student
3. Follow steps 3-6 from Method 1

### Viewing Enrolled Subjects

#### From Student Details
1. Navigate to **Students** → Click **eye icon** on a student
2. Scroll to the "Enrolled Subjects" section
3. The table displays:
   - Subject Code
   - Subject Name
   - Credits
   - Enrollment Date
   - Status

#### From Subject Details
1. Navigate to **Subjects** → Click **eye icon** on a subject
2. The "Enrolled Students" section displays:
   - Student ID
   - Student Name
   - Email
   - Enrollment Date
   - Status

### Unenrolling Students from Subjects

1. Navigate to the student's enrollment management page:
   - **Students** → Click **book icon** (📚) on a student
2. In the "Enrolled Subjects" panel (left side), find the subject
3. Click the **red X button** next to the subject
4. Confirm the action in the popup: "Are you sure you want to unenroll from this subject?"
5. Click **OK** to confirm
6. The subject is removed from the enrolled list
7. The system displays a success message

### Viewing Total Credits

When viewing a student's enrolled subjects, the system automatically calculates and displays the total credits at the bottom of the enrolled subjects list.

---

## Troubleshooting

### Common Issues and Solutions

#### Issue: "Email already exists" error when registering a student
**Solution**: Each student must have a unique email address. Check if the email is already registered or use a different email.

#### Issue: "Subject code already exists" error when creating a subject
**Solution**: Each subject must have a unique subject code. Choose a different code or check existing subjects.

#### Issue: Cannot enroll student in a subject
**Possible Causes**:
- Student is already enrolled in that subject
- Subject is inactive
**Solution**: Check the student's current enrollments and subject status.

#### Issue: Page not loading or displaying errors
**Solution**:
1. Refresh the page (F5 or Ctrl+R)
2. Clear browser cache
3. Check internet connection
4. Contact system administrator if issue persists

#### Issue: Validation errors when submitting forms
**Solution**:
- Check that all required fields (marked with *) are filled
- Ensure email format is correct (e.g., user@example.com)
- Ensure numeric fields contain valid numbers
- Check character limits for text fields

#### Issue: Cannot delete student or subject
**Possible Cause**: Database connection issue
**Solution**: Contact system administrator

### Best Practices

1. **Data Entry**:
   - Always double-check email addresses before saving
   - Use consistent naming conventions for subjects (e.g., CS101, MATH201)
   - Keep student information up-to-date

2. **Enrollment Management**:
   - Review student's current enrollments before adding new ones
   - Monitor total credits to ensure students don't overload
   - Regularly update enrollment status

3. **System Maintenance**:
   - Regularly review and update inactive students/subjects
   - Keep subject information current (instructor, department)
   - Archive old records as needed

### Getting Help

If you encounter issues not covered in this manual:
1. Check the system documentation
2. Contact your system administrator
3. Report bugs or request features through the appropriate channels

---

## Appendix

### Keyboard Shortcuts
- **Ctrl + Click** on links: Open in new tab
- **F5**: Refresh page
- **Ctrl + F**: Find on page
- **Tab**: Navigate between form fields
- **Enter**: Submit form (when in form field)

### Status Indicators
- 🟢 **Green Badge (Active)**: Student/Subject is currently active
- ⚫ **Gray Badge (Inactive)**: Student/Subject is inactive
- 🔵 **Blue Badge (Enrolled)**: Current enrollment status

### Field Validation Rules
- **Email**: Must be in format user@domain.com
- **Phone**: Max 20 characters, can include +, -, (), and spaces
- **Credits**: Must be between 1 and 10
- **Text Fields**: Respect maximum character limits
- **Required Fields**: Cannot be left empty

### System Limits
- **Student Name**: 50 characters each (first and last)
- **Email**: 100 characters
- **Phone**: 20 characters
- **Address**: 200 characters
- **Subject Code**: 20 characters
- **Subject Name**: 100 characters
- **Credits**: 1-10 range

---

**Version**: 1.0  
**Last Updated**: October 2025  
**System**: Student Registration System  
**Technology**: ASP.NET Core 9.0 MVC with MySQL

