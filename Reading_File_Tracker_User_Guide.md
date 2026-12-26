# 📚 Reading File Tracker - User Guide

> **A Modern Solution for Crew Member Reading Compliance Management**

---

## 🚀 Quick Start

### What is Reading File Tracker?

Reading File Tracker is a modern desktop application designed to help you manage and monitor crew member reading compliance. Track reading progress, manage documents, and generate compliance reports—all with an intuitive, user-friendly interface.

### System Requirements

- **OS**: Windows 10 or later (64-bit)
- **RAM**: 512 MB minimum (1 GB recommended)
- **Disk Space**: 100 MB
- **Display**: 1024×768 or higher

✅ **No additional software required!** The app includes everything you need.

---

## 📖 Table of Contents

1. [Installation](#installation)
2. [Getting Started](#getting-started)
3. [Main Window](#main-window)
4. [Crew View](#crew-view)
5. [Admin Panel](#admin-panel)
6. [File Management](#file-management)
7. [Reports](#reports)
8. [Troubleshooting](#troubleshooting)

---

## 🔧 Installation

### Step 1: Download and extract

1. Open the [latest GitHub Release](https://github.com/ejms07/Reading_File_Tracking/releases/latest)
2. Download the ZIP for your architecture (`win-x64` or `win-arm64`)
3. Extract all files into a writable folder
4. Run `Reading_File_Tracking.exe` from that folder

The database is stored next to the executable as `ReadingTracker.db`. Before updating, back it up and close the app; replace the application files without deleting the database. Push builds are also available as artifacts in their GitHub Actions run. Existing releases are unchanged and may contain installers instead of ZIPs.

### Step 2: First Launch

On first run:
- ✓ Database (`ReadingTracker.db`) is created automatically
- ✓ Home screen appears
- ✓ You're ready to get started!

---

## 🎯 Getting Started

### Default Admin Password

⚠️ **Default Password**: `admin123`

**IMPORTANT**: Change this password immediately after first login!

### Home Screen Navigation

The main window offers two options:

| Button | Purpose |
|--------|---------|
| 👥 **Crew View** | View and track crew member reading progress |
| ⚙️ **Admin Panel** | Manage crew members, files, and settings |

### Checking for updates

On the home screen, open **About** and select **Check for updates**. The app compares its version with the latest published GitHub release, not push builds. If an update is available, you can open the release page and download the ZIP; updates are not installed automatically. The check requires an internet connection.

---

## 👥 Crew View

### Purpose

The Crew View displays all crew members and their reading file status.

### Interface Overview

**Left Panel - Crew Members**
- 📋 List of all crew members
- 🟢 Green dot = All files read
- 🔴 Red dot = Unread files pending
- 🔄 "Refresh Status" button to update status

**Right Panel - Reading Files**

Three tabs organize files by category:

#### 📋 New Info
- Files that remain unread until marked
- **Red background** = Unread
- **Green background** = Read

#### 📅 Quarterly Info
- Files that reset quarterly (Jan 1, Apr 1, Jul 1, Oct 1)
- Reset to unread automatically on quarterly dates
- Track compliance each quarter

#### 📌 Permanent Info
- Permanent reading files
- Remain available until manually removed

### How to Mark Files as Read

1. Select a crew member from the left panel
2. Locate the unread file (red background)
3. Click the file card or button to mark as read
4. File background turns green
5. Status updates automatically

### Quick Tips

- 🔄 Click "Refresh Status" to sync latest changes
- 📂 Click "📂 Open" button to view the actual file
- 💾 All changes save automatically

---

## ⚙️ Admin Panel

### Accessing Admin Panel

1. From Main Window: Click **⚙️ Admin Panel**
2. Enter admin password when prompted
3. You're now in Admin Panel

### Admin Panel Features

#### 👥 Crew Members Section

**Add Crew Member**
- Type member name in text field
- Click "➕ Add Member"
- Member appears in list

**Remove Crew Member**
- Select member from list
- Click "❌ Remove"
- All associated records deleted

#### 📄 Reading Files Section

Three tabs for file management:

##### 📋 New Info Files

**Purpose**: Files for ongoing training or information

**Add Files**:
1. Click "📁 Add Files" to select individual files
2. Click "📂 Folder" to add entire folder
3. Files appear in list

**Remove Files**:
1. Select file from list
2. Click "❌ Remove"
3. File removed from all crew members

##### 📅 Quarterly Info Files

**Purpose**: Files that reset every quarter

**Reset Schedule**:
- January 1
- April 1
- July 1
- October 1

On these dates, all crew members' read status resets to unread for these files.

**Add/Remove**: Same as New Info Files

##### 📌 Permanent Info Files

**Purpose**: Required reading that stays active long-term

**Add/Remove**: Same as New Info Files

---

## 📁 File Management

### Supported File Types

- 📄 PDF documents
- 📊 Excel spreadsheets
- 📝 Word documents
- 🖼️ Images
- 📹 Videos
- Any file format your system can open

### How Files Work

1. **Admin adds files** via Admin Panel
2. **System auto-assigns** to all crew members
3. **Crew members access** via Crew View
4. **Clicking "Open"** launches the file in default program
5. **Status tracked** automatically

### File Organization

| Category | Behavior | Use Case |
|----------|----------|----------|
| **New Info** | Never resets | New policies, training materials |
| **Quarterly** | Resets quarterly | Seasonal compliance, quarterly reviews |
| **Permanent** | Always available | Core procedures, standards |

---

## 📊 Reports

### Generating Reports

1. Go to **Admin Panel**
2. Scroll to bottom → **"Reports"** section
3. Click **"📋 Generate Delinquent Report"**
4. Report displays crew members with unread files

### Report Information

- 👤 Crew member names
- 📄 Unread file count
- 📅 Days overdue (if applicable)
- 🎯 Priority status

### Using Report Data

- Follow up with crew members on unread materials
- Track compliance metrics
- Identify training gaps
- Document attendance for audits

---

## 🔐 Security & Passwords

### Changing Admin Password

1. Go to **Admin Panel**
2. Scroll to bottom → **"Change Admin Password"** section
3. Enter new password
4. Click **"✓ Update"**
5. New password takes effect immediately

### Password Best Practices

- ✅ Use a strong password (12+ characters)
- ✅ Mix uppercase, lowercase, numbers, symbols
- ✅ Avoid dictionary words
- ✅ Store securely (password manager recommended)
- ✅ Don't share with unauthorized users

### Password Reset

If you forget the password:

1. **Option 1**: Contact your system administrator
2. **Option 2**: Delete `ReadingTracker.db` and restart (loses all data)
3. **Option 3**: Restore from backup

---

## 🎨 Understanding the Interface

### Color Indicators

| Color | Meaning |
|-------|---------|
| 🔵 Blue | Primary actions, links |
| 🟢 Green | Positive, success, read files |
| 🔴 Red | Danger, unread files, remove |
| ⚠️ Yellow | Warnings, important info |

### Status Indicators

| Indicator | Meaning |
|-----------|---------|
| 🟢 Green dot | All files read |
| 🔴 Red dot | Unread files pending |
| ✓ Checkmark | Confirmed/completed |
| ⚠️ Warning icon | Requires attention |

### Buttons & Actions

| Icon | Action |
|------|--------|
| 📁 | Add files |
| 📂 | Add folder |
| ❌ | Delete/remove |
| ✓ | Confirm/update |
| 🔄 | Refresh/reload |
| 📂 Open | View file |

---

## ❓ Frequently Asked Questions

### Q: How often does the database save?
**A**: Automatically after every action. No manual save needed.

### Q: Can I backup my data?
**A**: Yes! Copy `ReadingTracker.db` to a backup location regularly.

### Q: What happens if I delete a crew member?
**A**: All their reading records are deleted. This action cannot be undone.

### Q: Can multiple people use the app?
**A**: Yes, but not simultaneously. Share admin access carefully.

### Q: How do I export data?
**A**: Currently, data is stored in SQLite. Use DB tools to export as needed.

### Q: Can I recover deleted files?
**A**: Only if you have a database backup. Delete carefully!

### Q: What if the app crashes?
**A**: Restart the application. Database is protected and auto-saves.

### Q: How do I move the database to another computer?
**A**: Copy `ReadingTracker.db` to the new computer's application folder.

---

## 🆘 Troubleshooting

### "Cannot see text I'm typing in fields"

**Solution**:
1. Ensure you're using the latest version
2. Check screen contrast settings
3. Try running in Compatibility Mode
4. Rebuild the database

### "Admin password not working"

**Solution**:
1. Verify Caps Lock is OFF
2. Ensure you're using correct password
3. Try default password: `admin123`
4. Delete database and restart to reset

### "Files not appearing in list"

**Solution**:
1. Click "Refresh Status" button
2. Verify files were added via Admin Panel
3. Check file paths are valid
4. Restart the application

### "Cannot login to Admin Panel"

**Solution**:
1. Verify admin password is correct
2. Press Enter instead of clicking button
3. Delete `ReadingTracker.db` to reset (loses data)
4. Contact system administrator

### "Database file missing or corrupted"

**Solution**:
1. Restore from backup if available
2. Delete corrupted `ReadingTracker.db`
3. Restart application (new database created)
4. Re-add crew members and files

### "Slow performance"

**Solution**:
1. Reduce number of files (archive old ones)
2. Delete inactive crew members
3. Restart the application
4. Check available disk space (min 100 MB free)

### "Cannot add files"

**Solution**:
1. Check file format is supported
2. Verify file path exists
3. Check file isn't in use by another program
4. Use Admin Panel "📁 Add Files" instead of Folder option

---

## 📝 Common Workflows

### Adding a New Crew Member

```
1. Go to Admin Panel
2. Enter crew member name in text field
3. Click "➕ Add Member"
4. Member automatically assigned to all existing files
5. Ready to track their progress
```

### Setting Up New Training Materials

```
1. Go to Admin Panel
2. Scroll to "📄 Reading Files" section
3. Select "📋 New Info" tab
4. Click "📁 Add Files"
5. Select training documents
6. All crew members notified
```

### Preparing Quarterly Review

```
1. Gather files for the quarter
2. Add to "📅 Quarterly Info" tab
3. On quarterly date (Jan/Apr/Jul/Oct 1), files auto-reset
4. Generate Delinquent Report
5. Follow up with crew members
```

### Generating Compliance Report

```
1. Go to Admin Panel
2. Scroll to "📊 Reports" section
3. Click "📋 Generate Delinquent Report"
4. Review crew with unread files
5. Export or print as needed
```

---

## 💡 Tips & Best Practices

### Organization
- ✅ Use clear, descriptive file names
- ✅ Keep file count reasonable (best < 50 per category)
- ✅ Archive completed trainings regularly
- ✅ Use consistent naming conventions

### Security
- ✅ Change default password immediately
- ✅ Use strong, unique passwords
- ✅ Backup database weekly
- ✅ Limit admin access

### Performance
- ✅ Keep database file in fast storage (SSD preferred)
- ✅ Regular backups prevent data loss
- ✅ Archive old crew members and files
- ✅ Run on computer with 1+ GB RAM

### Compliance
- ✅ Generate reports regularly
- ✅ Document review dates
- ✅ Keep backups for audit trail
- ✅ Update passwords quarterly

---

## 📞 Support & Documentation

### Getting Help

- 📖 Read this User Guide
- 🔍 Use Search functionality (Ctrl+F)
- 💬 Check FAQ section above
- 🆘 Review Troubleshooting guide

### Contact Information

For issues or questions:
- 👤 Contact your system administrator
- 📧 Check application About window for support info
- 🐙 Visit GitHub repository for latest updates

---

## 📋 Version Information

| Component | Details |
|-----------|---------|
| **App Name** | Reading File Tracker |
| **Version** | 2.2.1 |
| **Platform** | Windows 10+ (64-bit) |
| **Framework** | .NET 8 |
| **Database** | SQLite |
| **License** | MIT |

---

## 🎓 Advanced Topics

### Database Location

The database file `ReadingTracker.db` is stored in the same folder as the application.

**Backup Path Examples**:
```
C:\Reading_File_Tracker\ReadingTracker.db
C:\Users\[YourName]\Documents\ReadingTracker.db
```

### Database Maintenance

- Backup weekly or after major changes
- Store backups in separate location
- Test restore procedures quarterly
- Document backup locations

### Multi-User Setup

For shared use:
1. Install application on shared network drive
2. One person designated as admin
3. Share admin password securely
4. Document who has access
5. Maintain access logs

---

## 🚀 Future Updates

This application is actively maintained. Check for updates:
- 🔄 Automatic update checking
- 📢 Feature request support
- 🐛 Bug fixes and improvements
- 🎨 UI/UX enhancements

---

## 📄 License & Legal

**License**: MIT License

**Usage**: This software is provided as-is for organizational use.

**Data Privacy**: All data stored locally on your computer. No cloud sync or external sharing.

**Liability**: Use at your own risk. Maintain regular backups.

---

## ✅ Checklist - Getting Started

- [ ] Install application
- [ ] Launch application
- [ ] Change default admin password
- [ ] Add crew members
- [ ] Add reading files
- [ ] Verify crew view shows files
- [ ] Generate first report
- [ ] Backup database
- [ ] Test file opening
- [ ] Review this guide

---

## 📚 Additional Resources

### File Format Recommendations

- **PDFs**: Best for documents
- **XLSX**: Best for spreadsheets
- **DOCX**: Best for procedures
- **MP4**: Best for videos
- **PNG/JPG**: Best for images

### Naming Conventions

```
✅ Good Examples:
- 2025_Q1_Safety_Training.pdf
- Crew_Procedures_v2.docx
- Monthly_Review_January.xlsx

❌ Avoid:
- File1.pdf
- Document.docx
- New_File_Final_FINAL.xlsx
```

---

**Last Updated**: December 2026  
**Created for**: Reading File Tracker v2.2.1
**Maintained by**: Ernst Martinez

---

🎉 **You're all set!** Start tracking reading compliance with confidence.

For questions or feedback, please refer to the troubleshooting section or contact your administrator.
