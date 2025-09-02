# On-Air / Off-Air Ticker Management System – NDTV

## 📌 Overview
The **On-Air / Off-Air Ticker Management System** was developed during my internship at **NDTV (Jul 2025, 1 month)**.  
It enables newsroom staff to **add, edit, update, and manage tickers (news text strips)** and seamlessly **transition them between On-Air (Active) and Off-Air (Inactive)** states in real-time.  

---

## 🔧 Prerequisites
- Visual Studio (2019 or later)  
- .NET Framework 4.7+ (for ASP.NET Web Forms)  
- SQL Server (Express/Developer edition)  
- SQL Server Management Studio (SSMS) – optional, for DB management  

---

## 🚀 Features
- **Ticker CRUD Operations**  
  - Add, edit, and delete ticker entries through a web-based dashboard.  

- **On-Air / Off-Air Transition**  
  - One-click movement of tickers between **ON AIR (Active)** and **OFF AIR (Inactive)**.  

- **Real-Time Updates**  
  - SQL Server + GridView integration for live ticker management.  

- **Inline Editing**  
  - Update ticker details directly within the dashboard.  

- **Error Handling & Validation**  
  - Alerts for incomplete fields and database errors.  

---

## 🏆 Business Impact
- Reduced **ticker management errors** during live broadcasts.  
- Improved **editorial speed and reliability** in managing tickers.  
- Delivered a **mission-critical newsroom tool** supporting NDTV’s live operations.  

---

## 🛠 Tech Stack
- ASP.NET Web Forms (C#)  
- SQL Server  
- ADO.NET  
- GridView Controls  

---

## ⚙️ Setup Instructions

### 1. Clone the Repository
```bash
git clone https://github.com/your-username/NDTV-Ticker-Management.git
```
### 2. Database Setup
Run the following script in SQL Server Management Studio (SSMS):
```sql
-- Create Database
CREATE DATABASE TickerDB;
GO
USE TickerDB;
GO

-- ============================
-- 1. ON AIR Table
-- Stores tickers currently live on broadcast
-- ============================
CREATE TABLE ONAIR (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Text1 NVARCHAR(200) NOT NULL,
    Text2 NVARCHAR(200) NOT NULL,
    Text3 NVARCHAR(200) NOT NULL,
    Text4 NVARCHAR(200) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active'
);

-- ============================
-- 2. OFF AIR Table
-- Stores tickers that are not currently live
-- ============================
CREATE TABLE OFFAIR (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Text1 NVARCHAR(200) NOT NULL,
    Text2 NVARCHAR(200) NOT NULL,
    Text3 NVARCHAR(200) NOT NULL,
    Text4 NVARCHAR(200) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Inactive'
);

-- Insert sample tickers
INSERT INTO OFFAIR (Text1, Text2, Text3, Text4, Status)
VALUES ('Breaking News', 'Economy', 'Stock Market', 'Update', 'Inactive');

INSERT INTO ONAIR (Text1, Text2, Text3, Text4, Status)
VALUES ('Sports Update', 'India vs Australia', 'Cricket Match', 'Live Score', 'Active');
GO
```
### 3. Configure Connection String
Update the `Web.config` file with your SQL Server connection details:
```xml
<connectionStrings>
  <add name="FormDBConnection" 
       connectionString="Data Source=.;Initial Catalog=TickerDB;Integrated Security=True" 
       providerName="System.Data.SqlClient" />
       </connectionStrings>
```
### 4. Open in Visual Studio
- Open the solution file (`.sln`) in Visual Studio.
- Build the solution (Ctrl + Shift + B).
- Run the project (F5) to launch the web application.