# 📚 Reading File Tracker

> **A Modern Solution for Crew Member Reading Compliance Management**

[![Windows](https://img.shields.io/badge/Windows-10+-0078D4?logo=windows&logoColor=white)](https://www.microsoft.com/windows)
[![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Version](https://img.shields.io/badge/Version-2.2.1-green)](https://github.com/ejms07/Reading_File_Tracking/releases/latest)

---

## 📖 Table of Contents

- [About](#about)
- [Features](#features)
- [System Requirements](#system-requirements)
- [Installation](#installation)
- [Quick Start](#quick-start)
- [Usage](#usage)
- [Documentation](#documentation)
- [Tech Stack](#tech-stack)
- [License](#license)
- [Author](#author)

---

## 🎯 About

**Reading File Tracker** is a modern desktop application for Windows that helps organizations manage and monitor crew member reading compliance. Track reading progress, manage documents, assign materials by category, and generate compliance reports—all with an intuitive, modern user interface.

Perfect for:
- ✅ Organizations with crew/team compliance requirements
- ✅ Training departments managing learning materials
- ✅ Maritime, aviation, and transportation industries
- ✅ Any organization needing reading compliance tracking

---

## ✨ Features

### 📊 Three-Category File Organization
- **📋 New Info**: Current/temporary documents
- **📅 Quarterly Info**: Files that reset every quarter (Jan 1, Apr 1, Jul 1, Oct 1)
- **📌 Permanent Info**: Permanent reference documents

### 👥 Crew Management
- Add/remove crew members instantly
- Real-time reading progress tracking
- Color-coded status indicators (🟢 Read / 🔴 Unread)
- Automatic status updates

### 📈 Reporting
- Generate delinquent reports showing unread files
- Track compliance metrics
- Identify crew members requiring follow-up
- Export data for audits

### 🔐 Security
- Admin password protection
- Secure SQLite database
- Encrypted sensitive settings
- Audit-ready documentation

### 🎨 Modern Interface
- Fluent Design system
- Smooth animations and transitions
- Emoji icons for visual clarity
- Responsive layout
- Dark-friendly color scheme

### ⚡ Performance
- Lightweight (~100 MB footprint)
- Fast startup and response times
- Minimal resource consumption
- Runs smoothly on modest hardware

---

## 💻 System Requirements

| Requirement | Specification |
|-------------|---|
| **OS** | Windows 10 (Version 1607) or later |
| **Architecture** | 64-bit (x64) |
| **RAM** | 512 MB minimum (1 GB recommended) |
| **Disk Space** | 100 MB for application + database |
| **Display** | 1024×768 or higher |
| **.NET Runtime** | Included (self-contained) |

✅ **No additional software required!** Application is fully self-contained.

---

## 🚀 Installation

To check for updates, open **About** on the home screen and select **Check for updates**. Internet access is required and updates are installed manually. Versioned releases are compared by version; rolling `portable-master` builds are compared by build ID. Older builds without an ID require a manual check. Versioned release tags use `vMAJOR.MINOR.PATCH`.

### Option 1: Portable ZIP (Recommended)

1. Download the ZIP for your Windows architecture (`win-x64` or `win-arm64`) from the [latest release](https://github.com/ejms07/Reading_File_Tracking/releases/latest).
2. Extract all files into a writable folder, such as `C:\Reading_File_Tracker`.
3. Run `Reading_File_Tracking.exe` from that folder.

No installation wizard or .NET runtime installation is needed. The database is stored as `ReadingTracker.db` next to the executable. When updating, back up that database, close the app, and replace the extracted application files without deleting the database.

Every branch push also produces both ZIPs as artifacts in the corresponding GitHub Actions run. Download the artifact and extract it to access its ZIP. Master builds include a build ID for comparison with the rolling release; other branch builds may require a manual check. New tagged releases publish ZIP assets; existing releases are unchanged and may contain installers instead.

### Option 2: From Repository

```bash
git clone https://github.com/yourusername/Reading_File_Tracker.git
cd Reading_File_Tracker
dotnet publish -c Release -r win-x64 --self-contained
```

### First Run

- ✓ Database created automatically
- ✓ Default admin password: `admin123`
- ✓ Ready to configure crew members and files

⚠️ **Important**: Change default admin password immediately!

---

## ⚡ Quick Start

### 1️⃣ Add Crew Members

```
1. Click "⚙️ Admin Panel"
2. Enter admin password (default: admin123)
3. Type crew member name
4. Click "➕ Add Member"
```

### 2️⃣ Add Reading Files

```
1. In Admin Panel → "📄 Reading Files" section
2. Select category (New Info / Quarterly / Permanent)
3. Click "📁 Add Files" to select documents
4. Files auto-assigned to all crew members
```

### 3️⃣ Monitor Progress

```
1. Click "👥 Crew View" from home screen
2. Select crew member from list
3. View their reading status across categories
4. Files show: 🟢 Read or 🔴 Unread
```

### 4️⃣ Generate Reports

```
1. Go to Admin Panel
2. Scroll to "📊 Reports" section
3. Click "📋 Generate Delinquent Report"
4. View crew with unread files
```

---

## 📚 Usage

### For Crew Members

1. **Launch** application → Click **"👥 Crew View"**
2. **Select your name** from crew member list
3. **Review your files** across three categories
4. **Click "📂 Open"** to read a document
5. **File automatically marked as read** when opened
6. **Track your status** via color indicator

### For Administrators

1. **Launch** application → Click **"⚙️ Admin Panel"**
2. **Manage crew**: Add/remove members, track status
3. **Manage files**: Add documents by category, assign to crew
4. **Monitor compliance**: Generate reports, follow up on delinquencies
5. **Secure system**: Change admin password regularly

### Category-Specific Workflows

#### New Info (Always Active)
```
Use for: Announcements, project updates, new procedures
Add files once → Crew members read → Files stay until removed
No automatic reset
```

#### Quarterly Info (Resets Quarterly)
```
Use for: Safety procedures, seasonal reviews, regulatory training
Resets on: Jan 1, Apr 1, Jul 1, Oct 1
All crew status resets to "unread" on these dates
Perfect for compliance cycles
```

#### Permanent Info (Always Available)
```
Use for: Employee handbook, core policies, legal documents
Once read, stays read (no reset)
Always available for reference
```

---

## 🗂️ Project Structure

```
Reading_File_Tracking/
├── Views/
│   ├── AdminPage.xaml              # Admin panel interface
│   ├── AdminLoginWindow.xaml       # Admin login dialog
│   ├── CrewPage.xaml               # Crew member view
│   ├── AboutWindow.xaml            # About dialog
│   └── DonateWindow.xaml           # Donation window
├── Models/
│   ├── CrewMember.cs               # Crew data model
│   ├── ReadingFile.cs              # File data model
│   └── FileReading.cs              # Reading record model
├── Services/
│   └── DatabaseService.cs          # SQLite database operations
├── App.xaml                        # Global application styles
├── App.xaml.cs                     # Application startup
├── MainWindow.xaml                 # Home/navigation screen
├── MainWindow.xaml.cs              # Home screen code-behind
├── Reading_File_Tracking.csproj    # Project file
└── Reading_File_Tracker_User_Guide.md # User documentation
```

---

## 🔧 Tech Stack

| Technology | Purpose | Version |
|-----------|---------|---------|
| **C#** | Programming language | .NET 8 |
| **.NET** | Runtime & Framework | 8.0 |
| **WPF** | UI Framework | .NET 8 |
| **XAML** | UI Markup Language | Standard |
| **SQLite** | Database | Latest |
| **Microsoft.Data.Sqlite** | Database Driver | Latest |

### Architecture

- **MVVM-inspired**: Separation of concerns with code-behind
- **Fluent Design**: Modern Microsoft design system
- **Self-contained**: No external dependencies required
- **Cross-platform**: Windows 10+ support

---

## 📋 Features in Detail

### Admin Panel Features

#### 👥 Crew Management
- Add crew members with simple name input
- Remove members (cascades to all records)
- View all crew members in searchable list
- Refresh status colors on demand

#### 📄 File Management (3 Categories)
- **New Info**: Add/remove current documents
- **Quarterly Info**: Manage files that reset quarterly
- **Permanent Info**: Handle permanent reference materials
- Bulk add files from folder
- Individual file removal
- Support for all file types (PDF, DOCX, XLSX, etc.)

#### 📊 Reporting
- Generate delinquent reading reports
- Export to text/clipboard
- View crew members with unread files
- Identify compliance gaps

#### 🔐 Security
- Change admin password with validation
- Password must be entered twice for confirmation
- Secure database storage
- Session-based access control

### Crew View Features

#### Reading Tracking
- View personal reading progress
- Three-category organization
- Color-coded file status
- Date/time stamps for completed readings

#### File Access
- Open files directly from application
- File launches in system default application
- Auto-marks as read on open
- Supports all file types

#### Status Indicators
- Individual file status (read/unread)
- Overall crew status (all completed/pending)
- Visual feedback with colors and icons

---

## 🎨 Design System

### Fluent Design Colors

```
Primary Blue:    #0078D4  → Main actions, links, headers
Success Green:   #107C10  → Positive actions, completion
Danger Red:      #D13438  → Delete, warnings, unread
Warning Yellow:  #FFB900  → Important notices
Neutral Gray:    #616161  → Secondary text, dividers
Dark Text:       #242424  → Primary text
Light Background: #F5F5F5 → Section backgrounds
Card White:      #FFFFFF  → Cards, input fields
```

### Component Styling

- **Buttons**: Rounded (4-8px), hover effects, shadow on hover
- **TextBox**: Border 1px, padding 8px, 4px corner radius
- **Cards**: 6px corner radius, subtle shadow, white background
- **Icons**: Emoji integrated for visual clarity
- **Typography**: Font sizes scaled for hierarchy (28pt headers, 13pt body)

---

## 📖 Documentation

Complete user guide available in: **`Reading_File_Tracker_User_Guide.md`**

The guide includes:
- ✅ System requirements & installation
- ✅ Step-by-step tutorials for all features
- ✅ Common workflows and best practices
- ✅ Troubleshooting guide
- ✅ FAQ section
- ✅ Keyboard shortcuts
- ✅ Database management

---

## 🔄 Database Management

### Database Location

```
C:\Reading_File_Tracker\ReadingTracker.db
```

### Tables

| Table | Purpose |
|-------|---------|
| `CrewMembers` | Crew member records |
| `ReadingFiles` | Document metadata |
| `FileReadings` | Reading completion records |
| `AdminSettings` | Admin password hash |
| `QuarterlyResetLog` | Quarterly reset timestamps |

### Backup & Restore

```powershell
# Backup database
Copy-Item ReadingTracker.db ReadingTracker_Backup_$(Get-Date -Format 'yyyy-MM-dd').db

# Restore database
Copy-Item ReadingTracker_Backup.db ReadingTracker.db
```

### Reset Database

To reset database (loses all data):
1. Delete `ReadingTracker.db`
2. Restart application
3. New database created automatically

---

## 🛠️ Development

### Prerequisites

- Visual Studio 2022 or later
- .NET 8 SDK
- Windows 10+ development environment

### Building from Source

```bash
# Clone repository
git clone https://github.com/yourusername/Reading_File_Tracker.git
cd Reading_File_Tracker

# Restore packages
dotnet restore

# Build
dotnet build -c Release

# Publish
dotnet publish -c Release -r win-x64 --self-contained
```

### Running in Debug

```bash
dotnet run
```

---

## 🐛 Troubleshooting

### Common Issues

**Text not visible in input fields?**
- Ensure latest version installed
- Check Windows display settings contrast
- Restart application

**Admin password not working?**
- Verify Caps Lock is OFF
- Reset password via command line: `app.exe --reset-password`
- Check default password: `admin123`

**Database corrupted?**
- Delete `ReadingTracker.db` and restart
- Restore from backup if available

**Performance issues?**
- Ensure 1+ GB free disk space
- Archive old crew members and files
- Restart application

**For more help**: See `Reading_File_Tracker_User_Guide.md`

---

## 📝 License

This project is licensed under the **MIT License**.

```
MIT License

Copyright (c) 2026 Ernesto J. Martinez-Santiago

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
```

See `LICENSE` file for full details.

---

## 👤 Author

**Ernesto J. Martinez-Santiago**

- 🐙 GitHub: [@yourusername](https://github.com/yourusername)
- 📧 Email: your.email@example.com
- 💼 LinkedIn: [Your Profile](https://linkedin.com/in/yourprofile)

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/AmazingFeature`)
3. **Commit** your changes (`git commit -m 'Add AmazingFeature'`)
4. **Push** to branch (`git push origin feature/AmazingFeature`)
5. **Open** a Pull Request

---

## 📞 Support

### Getting Help

- 📖 Read the **User Guide** (`Reading_File_Tracker_User_Guide.md`)
- ❓ Check **FAQ** section in documentation
- 🆘 Review **Troubleshooting** guide
- 💬 Open an issue on GitHub

### Reporting Bugs

When reporting bugs, please include:
- ✅ Windows version and architecture
- ✅ Application version
- ✅ Steps to reproduce
- ✅ Error message (if any)
- ✅ Database size (approximate)
- ✅ System specifications

---

## 🎉 Changelog

### Version 2.1 (January 2026)
- ✨ Modernized User Guide with improved structure
- 🎨 Modern Fluent Design system throughout
- 🐛 Fixed text visibility in input fields
- ⚡ Performance optimizations
- 📚 Enhanced documentation

### Version 2.0 (December 2025)
- 🎨 Complete UI modernization
- 🆕 Added AboutWindow with app info
- ⚙️ Improved admin panel
- 🐛 Various bug fixes
- 📖 User guide updates

---

## 🚀 Future Roadmap

### Planned Features
- [ ] Dark mode support
- [ ] Multi-language support (Spanish, French, etc.)
- [ ] Cloud sync option
- [ ] Advanced analytics dashboard
- [ ] Mobile companion app
- [ ] Bulk import/export
- [ ] Email notifications
- [ ] Custom report templates

### Under Consideration
- Data migration tools
- Plugin system
- Advanced scheduling
- Integration APIs

---

## 📊 Statistics

| Metric | Value |
|--------|-------|
| **Lines of Code** | ~2,000+ |
| **XAML Views** | 6 |
| **C# Classes** | 8+ |
| **Database Tables** | 5 |
| **Supported File Types** | All (system default) |
| **Setup Time** | < 5 minutes |

---

## ⭐ Show Your Support

If you find this project helpful, please consider:
- ⭐ Starring the repository
- 🍴 Forking for personal use
- 🐛 Reporting issues
- 💡 Suggesting improvements
- 📣 Sharing with colleagues

---

## 📄 Additional Files

| File | Purpose |
|------|---------|
| `LICENSE` | MIT License details |
| `Reading_File_Tracker_User_Guide.md` | Complete user documentation |
| `CHANGELOG.md` | Version history and updates |
| `CONTRIBUTING.md` | Contribution guidelines |

---

## 🔐 Security Notice

### Data Privacy
- ✅ All data stored **locally** on your computer
- ✅ No cloud sync or external data sharing
- ✅ No telemetry or usage tracking
- ✅ No internet connection required
- ✅ Complete data ownership

### Security Best Practices
- ✅ Change default admin password immediately
- ✅ Use strong, unique passwords (12+ characters)
- ✅ Backup database regularly
- ✅ Restrict admin access
- ✅ Keep Windows updated

---

## 📞 Contact & Support

- **Issues & Bugs**: [GitHub Issues](https://github.com/yourusername/Reading_File_Tracker/issues)
- **Feature Requests**: [GitHub Discussions](https://github.com/yourusername/Reading_File_Tracker/discussions)
- **Email**: your.email@example.com

---

<div align="center">

**Made with ❤️ by Ernesto J. Martinez-Santiago**

*Reading File Tracker v2.2.1 - Modern Compliance Management*

[⬆ back to top](#-reading-file-tracker)

</div>
