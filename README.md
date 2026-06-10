# TaskApp# TaskApp 🚀

A simple and efficient Web API for managing tasks and processes, built with C# and .NET Minimal APIs.

> *"FAÇA A GESTÃO DE SEUS PROCESSOS, SEJA MAIS EFICIENTE E PRODUTIVO."*

---

## 🛠️ Tech Stack

* **C# / .NET** (Minimal APIs)
* **Dependency Injection** (Singleton pattern)
* **In-Memory Repository** (Quick testing without a database)

---

## 🚀 How to Run the Project

### Prerequisites
Make sure you have the **.NET SDK** installed on your machine.

### Step-by-Step

1. **Clone the repository:**
   ```bash
   git clone https://github.com
   ```

2. **Navigate to the project folder:**
   ```bash
   cd TaskApp
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

The API will start running and will be ready to accept requests!

---

## 🛣️ API Endpoints

You can test these routes using tools like Postman, Insomnia, or the VS Code HTTP Client extension:

### 🏠 Home / Welcome
* **Method:** `GET`
* **Route:** `/`
* **Response:** Returns the application's welcome message.

### ➕ Create a Task
* **Method:** `POST`
* **Route:** `/Task`
* **Request Body (JSON Example):**
  ```json
  {
    "title": "Finish homework",
    "description": "Complete math exercises"
  }
  ```

### 📋 Get All Tasks (with Optional Filter)
* **Method:** `GET`
* **Route:** `/Tasks`
* **Filter by Title (Optional Query):** `/Tasks?title=homework`

### 🔍 Get Task by ID
* **Method:** `GET`
* **Route:** `/Task/{id}` *(Replace `{id}` with the actual Task Guid)*

### 📝 Update a Task
* **Method:** `PUT`
* **Route:** `/Task/{id}`
* **Request Body (JSON Example):**
  ```json
  {
    "title": "Updated Title",
    "description": "Updated Description",
    "isCompleted": true
  }
  ```

### ❌ Delete a Task
* **Method:** `DELETE`
* **Route:** `/Task/{id}`

---
Developed with ❤️ by [Erivaldo-dev14](https://github.com).
