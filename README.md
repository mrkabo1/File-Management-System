# 🗂️ File Management System (GUI Edition)

**Team Name:** Debuggers Team

A modern, user-friendly desktop application built with **C# and Windows Forms (WinForms)**. This project serves as a visually appealing alternative to the default Windows File Explorer, providing a robust and interactive interface to manage your operating system's files and directories efficiently.

### 📄 [Click Here to Download the Full Project Report (PDF)](https://github.com/mrkabo1/File-Management-System/blob/f82b18057deb0058efd776402873873b097e31e6/OS%20Report.pdf)

---

## 👥 Team Members

| Name | ID |
| :--- | :--- |
| Youssef Mohamed Gomaa | 192400176 |
| Abdullah Mohamed | 192400156 |
| Ali Mohamed Ali | 192400175 |
| Seif Eldeen Mohamed | 192400173 |
| Mohamed Nasser | 192400139 |
| Ahmed Hamdy | 192400143 |
| Mazen Essam Abdelhakim | 192400152 |
| Eyad Rashad Eid | 192400170 |

---

## 📖 Project Overview
The GUI File Management System is a desktop application that allows users to interact with the operating system's file system through a sleek, dark-themed graphical interface. Unlike standard console applications, this project utilizes event-driven programming and a `DataGridView` to make file operations intuitive and visually engaging.

## ✨ Key Features
The application supports all core file management operations:
*   **Directory Navigation:** Browse folders, go back to the parent directory, or manually type a path to jump to a specific location.
*   **File Operations:** Create new text files, create new folders, and delete files or directories (with confirmation prompts).
*   **Transfer Operations:** Copy and move files and folders. The system handles renaming during the transfer or moving items directly into existing folders.
*   **File Execution:** Double-clicking a file opens it using the computer's default application (e.g., opening a `.txt` file in Notepad).
*   **Detailed Information:** A dedicated "Info" button displays the exact size, type, creation date, and modification date of the selected item.

---

## ⚙️ Technical Implementation & Architecture

The project is contained within a single `MainForm.cs` file to ensure simplicity and ease of access, but it follows a highly structured internal logic. 

### A. User Interface (UI) Design
*   The UI is built dynamically in code using a **Dark Theme** color palette (`Color.FromArgb(30, 30, 30)`).
*   It uses a **`DataGridView`** to display files and folders in a structured table with columns for Name, Type, Size, and Date Modified.
*   A custom **`Prompt`** form was created dynamically to handle user inputs (like renaming a file or typing a destination path) without relying on external libraries.

### B. File System Logic (`System.IO`)
The application heavily utilizes the `System.IO` namespace to interact with the operating system:
*   **`DirectoryInfo`** and **`FileInfo`** are used to read file properties and metadata.
*   **`File.Create()`**, **`File.Delete()`**, and **`Directory.Delete()`** handle file manipulation.
*   **Opening Files:** The application uses `System.Diagnostics.Process.Start()` with `UseShellExecute = true` to launch external applications (like Notepad or Word) for the selected files.

### C. Overcoming Technical Challenges
During development, several edge cases and technical challenges were addressed to ensure the application is robust:
1.  **The "Hidden Path" Technique:** Instead of trying to parse the text displayed in the grid (which can break if a file name contains emojis), the program stores the absolute, real file path in the `Tag` property of each row. This guarantees 100% accuracy when moving or deleting files.
2.  **Cross-Drive File Transfers:** Windows does not allow `Directory.Move()` to transfer files between different hard drives (e.g., from C: to D:). To fix this, the code uses a `try-catch` block; if a direct move fails, it triggers a recursive copy function (`CopyDirectory`) and then deletes the original source.
3.  **Safety Checks:** The application includes logic to prevent users from copying or moving a folder inside of itself, which would cause an infinite loop and crash the system. It also includes safe overwrite confirmations.

---

## 🚀 How to Use the Application

1.  When the program launches, it opens in the directory where the executable is located.
2.  Use the top bar to navigate: Click **"⬆ Up"** to go back, or type a path (e.g., `C:\Users\Name\Desktop`) and click **"Go"**.
3.  Click on any file or folder in the list to select it.
4.  Use the bottom action buttons to perform operations. 
    *   *Note:* If you select "Move" or "Copy", you can either type a new name (e.g., `newFile.txt`) or type the name of an existing folder (e.g., `TestFolder`) to move the file inside it.

### 🛠️ How to Run the Source Code
1. Clone the repository: 
   ```bash
   git clone https://github.com/mrkabo1/File-Management-System.git
