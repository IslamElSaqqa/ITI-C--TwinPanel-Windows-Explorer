# 🗂️ **TwinPanel-Windows-Explorer-C#**

A lightweight Windows Explorer–style **Two-Pane File Manager** built with **C# WinForms** to demonstrate real-world file system operations, Windows API integration, and event-driven desktop design.

---

## 📌 Overview

**TwinPanel-Explorer** mimics the workflow of classic dual-pane tools:

* Start browsing from a virtual **"This PC"** root
* Navigate drives, folders, and files interactively
* Copy / Move items between panes
* Create, delete, and manage files & directories
* Display **real Windows icons** using Shell API

## 🎯 What I Learned

* Working with the Windows file system (`Directory`, `File`, `Path`)
* Event-driven desktop development with **WinForms**
* Recursive folder copy and real file management logic
* Handling permissions and cross-drive behavior
* Calling native Windows APIs using **P/Invoke**
* Custom drawing UI elements like a real file explorer

---

## 🧠 Key Features

### 🔹 Virtual Root ("This PC")

Loads available drives dynamically:

```csharp
DriveInfo.GetDrives()
```

---

### 🔹 Two-Pane File Management

Each pane works independently — enabling fast copy/move workflows like professional tools.

---

### 🔹 File Operations

* Move → `File.Move`, `Directory.Move`
* Copy → Recursive directory cloning
* Delete → Permanent removal
* New → Create files or folders instantly

---

### 🔹 Recursive Directory Copy

Fully recreates folder trees, not just top-level files.

---

### 🔹 Native Windows Icons

Uses `SHGetFileInfo` from the Windows Shell to display the **actual system icons**.

---

### 🔹 Permission-Safe Execution

Gracefully handles restricted locations to avoid crashes.

---

## ▶️ How to Run

1. Open in **Visual Studio**
2. Ensure `.NET Desktop Development` workload is installed
3. Build & Run
4. Start browsing from **This PC**

---

## 🚀 Future Improvements

* Drag & Drop support
* Async operations for large files
* File size/date columns
* Search functionality
* Progress bars

---

## ✅ Summary

**TwinPanel-Explorer** is a systems-focused desktop project combining:

> UI Engineering + OS File System Access + Windows API Integration

It’s designed to simulate how real file managers actually work behind the scenes.
