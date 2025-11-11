# IoT-Device-Management-System

## 🎯 Overview
The IoT Device Management System is a desktop application designed to simulate basic IoT device management operations. It provides a user-friendly interface for adding, updating, deleting and simulate monitoring IoT devices with real-time status updates and action logging.

### Key Capabilities:

* Device CRUD operations (Create, Read, Update, Delete)
* Real-time connectivity status simulation (Online/Offline)
* Comprehensive action logging
* Input validation with duplicate detection
* Clean MVVM architecture for maintainability


## ✨ Features
### Core Functionality
### 1. Device Management

* Add new IoT devices with auto-generated IDs
* Update existing device information
* Delete devices with confirmation dialog
* View all devices in a sortable data grid

### 2. Status Simulation

* Toggle device connectivity status (Online/Offline)
* Visual status indicators (Green = Online, Red = Offline)
* Automatic timestamp updates on status changes

### 3. Input Validation

* Automatic whitespace trimming
* Duplicate device name detection (case-insensitive)
* Minimum/maximum length validation
* Excessive spacing detection
* Empty input prevention

### 4. Action Logging

* Real-time logging of all operations
* Timestamped entries with action details
* Automatic log rotation (keeps last 50 entries)
* Formatted display in dedicated log viewer

### 5. User Interface

* Responsive data grid with column sorting
* Color-coded status display
* Intuitive form-based input
* Visual command buttons with clear states
* GridSplitter for adjustable layout

## 🚀 Setup Instructions
### Installation Steps

### Clone from Repository
```
// Clone the repository
git clone https://github.com/brlkf/IoTDeviceManager.git

// Navigate to project directory
cd IoTDeviceManager

// Open solution in Visual Studio
start SASB_SI_ASSESSMENT_IOT.sln
```

## 🔨 Build Instructions
### Using Visual Studio IDE

Open Solution
```
   File → Open → Project/Solution → Select SASB_SI_ASSESSMENT_IOT.sln
```

Run Application
```
   Debug → Start Debugging (F5)
   OR
   Debug → Start Without Debugging (Ctrl + F5)
```

## 🛠️ Tools & Libraries Used
### Development Tools
* Visual Studio 2022
* C#
* XAML
  
### Core Libraries & Frameworks
#### Built-in .NET Libraries
```
using System;                           // Core functionality
using System.Collections.Generic;       // Generic collections
using System.Collections.ObjectModel;   // ObservableCollection
using System.ComponentModel;            // INotifyPropertyChanged
using System.Linq;                      // LINQ queries
using System.Windows;                   // WPF core classes
using System.Windows.Input;             // ICommand interface
using System.Windows.Controls;          // UI controls (Button, TextBox, etc.)
using System.Windows.Data;              // Data binding infrastructure
```
