# Console Login & User Management System

A C# console application that demonstrates user authentication logic, basic security concepts, and state management using clean architecture principles.

This project was built to practice real-world application logic such as registration, login, validation, and session handling.

---

## Features

- Register new users
- Login with username and password
- Password hashing (SHA256)
- Menu access restricted to authenticated users
- Logout functionality
- In-memory storage (with optional JSON persistence)

---

##  Concepts Demonstrated

- Object-Oriented Programming (OOP)
- Separation of concerns (Models / Services)
- State handling
- Basic security practices (password hashing)
- Validation and defensive coding

---

## Project Structure

AuthSystem/
│
├── Models/
│ └── User.cs
│
├── Services/
│ └── AuthService.cs
│
├── Program.cs
├── AuthSystem.csproj
└── README.md