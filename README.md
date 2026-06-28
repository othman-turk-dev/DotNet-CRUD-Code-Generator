# CRUD Code Generator (C# .NET Console Tool)

A C# console application that automatically generates a complete CRUD infrastructure for SQL Server applications based on a simple table schema definition.

The tool eliminates repetitive development work by generating:
- Data Access Layer (ADO.NET)
- Business Logic Layer (OOP Pattern)
- SQL Stored Procedures

from a simple console-based schema definition.

---

## 🚀 Features

### 📊 Code Generation
- Full CRUD operations generation automatically
- Primary Key detection support
- SQL Server Stored Procedures generation
- Automatic C# ↔ SQL type mapping

---

### 🗄 Data Access Layer (DAL)
- Insert, Update, Delete, GetByID, GetAll, Exists
- ADO.NET implementation with parameterized queries
- Safe connection handling using `using` statements
- Returns inserted identity value after insert

---

### 🧩 Business Layer (BLL)
- Object-oriented class generation
- AddNew / Update state management pattern
- Save() method handling insert/update automatically
- Find / GetAll / Delete / Exists methods
- Clean separation from DAL layer

---

### 🧾 Stored Procedures Generator
- Auto-generates SQL Server stored procedures
- Supports:
  - Insert, Update,Delete  operations
  - Get by ID
  - Get all records
  - Exists check
- Built-in SQL type mapping from C# types

---

### 🧑‍💻 Console Input System
- Interactive schema builder
- Define:
  - Table name
  - Class name
  - Columns with types
  - Primary key marking (PK)

Input format:
*`ColumnName:Type (PK)`*

---

## 🛠 Technologies Used

- C#
- .NET Framework 9.0 Console Application
- SQL Server
- ADO.NET
- Object-Oriented Programming (OOP)
- StringBuilder Code Generation

---

## 🎯 Purpose

This project was created as part of a software engineering learning journey focused on:

- Database Design
- Code Generation
- Clean Architecture
- Enterprise Application Structure
- Automating repetitive CRUD development tasks
- Understanding real-world scaffolding tools used in production systems

The goal of this tool is to simulate how enterprise-level systems generate boilerplate code automatically, improving productivity and enforcing consistent architecture across projects.

---

## 💡 Notes

- Designed as an extensible code generation engine
- Can be upgraded into GUI tool (WinForms/WPF)
- Can be extended into Visual Studio extension
- Suitable for learning architecture and scaffolding concepts
