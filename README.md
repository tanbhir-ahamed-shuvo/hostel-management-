Hostel Management System (Desktop Application)

A comprehensive desktop application built with C# and the .NET Framework to manage all operations of a university or residential hostel. This system is designed to automate and streamline processes, replacing manual paperwork with an efficient, multi-role digital solution.

This project was developed as a part of my academic coursework, focusing on object-oriented programming, database management, and building a secure, multi-user GUI application.

Key Features

This application provides different functionality based on the user's role (Student, Supervisor, Meal Manager, or Administrator).

For All Users:

Secure Authentication: A secure login system for all user types.

Student Dashboard:

Seat Requests: Students can apply for a hostel seat and track the status of their application (Pending, Approved, or Denied).

Leave Applications: A module for students to apply for leave. This system automatically communicates with the meal management module.

Complaint & Feedback: A dedicated system for students to submit complaints or feedback to the administration.

View Menu & Costs: Students can view the monthly meal menu and a breakdown of their expenses.

Supervisor & Admin Dashboard:

Role-Based Approval: Supervisors can review and approve or deny pending seat and leave applications.

User Management: A full admin panel with CRUD (Create, Read, Update, Delete) functionality to manage all user data.

Financial Management: View and manage student payments and automated cost calculations.

Manage Complaints: A central hub to review and resolve student-submitted complaints.

Meal Management:

Menu Updates: Meal Managers can set and update the daily or weekly meal menu.

Automated Cost Deduction: The system automatically calculates monthly meal costs for each student, correctly deducting for any approved leaves.

System Features:

Digital Notice Board: An admin-controlled panel to post important events and announcements for all users to see.

Data Integrity: Built with a relational database to ensure that all data (user info, payments, leave records) is consistent and secure.

Tech Stack

Language: C#

Framework: .NET Framework

Platform: Windows Forms (WinForms) Desktop Application

IDE: Visual Studio

Database: SQL Server (or similar relational database)

Setup and Installation

To run this project locally, you will need:

Visual Studio: Visual Studio 2019 or newer is recommended.

.NET Desktop Development Workload: Ensure you have the ".NET desktop development" workload installed via the Visual Studio Installer.

Database: A local instance of SQL Server.

Steps to Run:

Clone the repository:

git clone [https://github.com/tanbhir-ahamed-shuvo/hostel-management-system.git](https://github.com/tanbhir-ahamed-shuvo/hostel-management-system.git)


Database Setup:

Find the database script file (e.g., database.sql) in the repository.

Run this script in your local SQL Server to create the necessary tables.

Open the project in Visual Studio and find the connection string (usually in the App.config file).

Update the connection string to point to your local SQL Server instance.

Build and Run:

Open the solution (.sln) file in Visual Studio.

Build the solution (F6 or Build > Build Solution) to restore all packages.

Click the "Start" button (F5) to run the application.

Author

Tanbhir Ahamed Shuvo

https://github.com/tanbhir-ahamed-shuvo

