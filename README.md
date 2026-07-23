# CurrencyConverter

```markdown
# 🪙 Enterprise Currency Converter

A decoupled, enterprise-grade .NET web application that converts numerical monetary amounts (e.g., `123.45`) into formatted English words (e.g., `"ONE HUNDRED AND TWENTY-THREE DOLLARS AND FORTY-FIVE CENTS"`).

Built following modern C# practices, Dependency Injection, clean architecture principles, and robust unit testing.

---

## 🛠️ Features & Architecture

* **Decoupled Architecture:** Separates validation, numerical string parsing, and currency formatting into distinct, single-responsibility services.
* **Strategy Pattern:** Uses a factory pattern (`CurrencyFormatterFactory`) for currency formatting, allowing seamless extension for other international currencies (EUR, GBP, JPY) in the future.
* **Modern Web API:** Lightweight ASP.NET Core API with full Swagger documentation and standardized HTTP error responses.
* **Interactive Frontend:** Responsive web UI built with HTML5, CSS3, and modern JavaScript featuring inline validation, loading states, dynamic status badges, and 1-click clipboard copying.
* **Comprehensive MSTest Suite:** Parameterized unit tests (`[DataTestMethod]`) covering edge cases, single/plural unit boundaries, maximum scales, and input error scenarios.

---

## 📂 Solution Structure

```text
CurrencyConverter/
├── CurrencyConverter.Core/         # Core Domain Logic
│   ├── Constants/                  # Centralized limits, labels, and error messages
│   ├── Formatters/                 # Currency formatting strategies (USD)
│   ├── Interfaces/                 # Core domain service contracts
│   └── Services/                   # Validation & Number-to-Words conversion logic
├── CurrencyConverter.Api/          # Web API & UI
│   ├── Controllers/                # REST endpoints
│   └── wwwroot/                    # HTML, CSS, JS frontend app
└── CurrencyConverter.Tests/        # MSTest Unit Test Suite

```

---

## 📋 Prerequisites

Before running the application locally, ensure you have the following installed:

* **[.NET 8 SDK or .NET 10 SDK](https://dotnet.microsoft.com/download)**
* **Visual Studio 2022** (with *.NET desktop development* and *ASP.NET and web development* workloads) OR **Visual Studio Code**
* A modern web browser (Chrome, Edge, Firefox, or Safari)

---

## 🚀 How to Run Locally

### Option 1: Using Visual Studio 2022

1. **Open Solution:**
Double-click `CurrencyConverter.sln` to open the solution in Visual Studio.
2. **Set Startup Project:**
In the *Solution Explorer*, right-click `CurrencyConverter.Api` and select **Set as Startup Project**.
3. **Run Application:**
Press **`F5`** (with debugging) or **`Ctrl + F5`** (without debugging).
4. **Access the App:**
* **Web UI:** Navigates automatically to `http://localhost:<port>/index.html` (or `https://localhost:<port>/index.html`).
* **Swagger Docs:** Navigate to `http://localhost:<port>/swagger` to test the API directly.



---

### Option 2: Using .NET CLI / Terminal

1. **Navigate to the API folder:**
```bash
cd path/to/CurrencyConverter/CurrencyConverter.Api

```


2. **Restore dependencies & build:**
```bash
dotnet build

```


3. **Run the API server:**
```bash
dotnet run

```


4. **Open in Browser:**
Open your browser and navigate to the local URL displayed in your console output (typically `http://localhost:5000` or `https://localhost:7001`).

---

## 🧪 Running Unit Tests

To run the MSTest suite and verify that all currency formatting rules pass:

### Via Visual Studio

* Go to the top menu: **Test $\rightarrow$ Run All Tests** (or press **`Ctrl + R, A`**).

### Via .NET CLI

Run the following command from the root solution folder:

```bash
dotnet test

```

---

## 🔗 API Endpoint Example

### `GET /api/convert`

Converts a raw string numeric value into currency words.

#### Request Query Parameters:

| Parameter | Type | Required | Example | Description |
| --- | --- | --- | --- | --- |
| `input` | `string` | Yes | `123.45` | Numerical value up to 2 decimal places. |

#### Example Call:

```http
GET /api/convert?input=123.45

```

#### Example Response (`200 OK`):

```json
{
  "result": "ONE HUNDRED AND TWENTY-THREE DOLLARS AND FORTY-FIVE CENTS"
}

```

```

```
