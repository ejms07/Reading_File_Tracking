# About Window - Clickable Links and Donation Feature

## Summary

Added clickable website link and donation feature to the About window.

---

## Changes Made

### 1. Clickable Website URL

**File**: `Views\AboutWindow.xaml`

**Before**:
```xaml
<TextBlock Text="https://github.com/ejms07"/>
```

**After**:
```xaml
<TextBlock>
    <Hyperlink NavigateUri="https://github.com/ejms07" 
               RequestNavigate="Hyperlink_RequestNavigate"
               Foreground="#2196F3">
        https://github.com/ejms07
    </Hyperlink>
</TextBlock>
```

**Features**:
- ? Clickable link (opens in default browser)
- ? Blue color (#2196F3) matching version number
- ? Underlined on hover (standard hyperlink behavior)
- ? Hand cursor on hover

### 2. Donation Link

**Added to About Window**:
```xaml
<!-- Donate -->
<StackPanel Orientation="Horizontal" Margin="0,0,0,10">
    <TextBlock Text="Donate:" FontWeight="Bold" Width="100"/>
    <TextBlock>
        <Hyperlink Click="Donate_Click"
                   Foreground="#4CAF50"
                   Cursor="Hand">
            Support this project ??
        </Hyperlink>
    </TextBlock>
</StackPanel>
```

**Features**:
- ? Green color (#4CAF50) to attract attention
- ? Heart emoji for emotional appeal
- ? Opens donation dialog when clicked

### 3. Donation Window Created

**New Files**:
1. `Views\DonateWindow.xaml` - Donation dialog UI
2. `Views\DonateWindow.xaml.cs` - Donation dialog code

**Features**:
- ? Heart emoji header
- ? PayPal QR code display area
- ? "Open PayPal" button (direct link)
- ? Professional design matching About window
- ? Thank you message

### 4. Code-Behind Updates

**File**: `Views\AboutWindow.xaml.cs`

**Added Methods**:
```csharp
private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
{
    // Open URL in default browser
    Process.Start(new ProcessStartInfo
    {
        FileName = e.Uri.AbsoluteUri,
        UseShellExecute = true
    });
    e.Handled = true;
}

private void Donate_Click(object sender, RoutedEventArgs e)
{
    // Open PayPal donation window
    var donateWindow = new DonateWindow();
    donateWindow.ShowDialog();
}
```

---

## Donation Window Features

### Visual Layout

```
????????????????????????????????????????
?                                      ?
?              ??                      ?
?   Support Reading File Tracker       ?
?   Your donation helps keep this...   ?
?                                      ?
?  ?????????????????????????????????? ?
?  ?                                ? ?
?  ?    [PayPal QR Code Image]      ? ?
?  ?         250×250 px             ? ?
?  ?                                ? ?
?  ?  Scan to donate via PayPal     ? ?
?  ?                                ? ?
?  ?????????????????????????????????? ?
?  ?                                ? ?
?  ?    Or donate directly:         ? ?
?  ?                                ? ?
?  ?      [Open PayPal Button]      ? ?
?  ?                                ? ?
?  ?  Thank you for supporting...   ? ?
?  ?                                ? ?
?  ?????????????????????????????????? ?
?                                      ?
?            [Close]                   ?
?                                      ?
????????????????????????????????????????
```

### Components

1. **Header**
   - Heart emoji (??)
   - Title: "Support Reading File Tracker"
   - Subtitle explaining purpose

2. **QR Code Section**
   - Image placeholder for PayPal QR code
   - 250×250 pixel display area
   - High-quality rendering
   - Text label below QR code

3. **Alternative Method**
   - "Open PayPal" button (green)
   - Direct link to PayPal donation page
   - Hover effect

4. **Thank You Message**
   - Appreciation text
   - Gray, smaller font
   - Encourages open-source support

---

## Setting Up PayPal Donation

### Step 1: Get PayPal Donation Button

1. **Log in to PayPal**
2. **Go to**: Merchant Services ? Donation Button
3. **Create** a donation button
4. **Copy** the button ID

### Step 2: Update Donation URL

**File**: `Views\DonateWindow.xaml.cs`

**Find this line**:
```csharp
private const string PayPalDonationUrl = "https://www.paypal.com/donate/?hosted_button_id=YOUR_BUTTON_ID";
```

**Replace** `YOUR_BUTTON_ID` with your actual PayPal button ID:
```csharp
private const string PayPalDonationUrl = "https://www.paypal.com/donate/?hosted_button_id=ABCD1234EFGH";
```

### Step 3: Add PayPal QR Code Image

**Generate QR Code**:
1. Go to: https://www.qr-code-generator.com/
2. Enter your PayPal donation URL
3. Download QR code as PNG
4. Save as: `PayPalQRCode.png`

**Add to Project**:
1. Copy `PayPalQRCode.png` to project root
2. Right-click file in Solution Explorer
3. Properties ? Build Action ? **Resource**

**Or use command**:
```powershell
# Copy your QR code to project
Copy-Item "C:\Path\To\Your\QRCode.png" -Destination "PayPalQRCode.png"
```

Then update `.csproj`:
```xml
<ItemGroup>
  <Resource Include="PayPalQRCode.png" />
</ItemGroup>
```

---

## User Experience

### From About Window

**User Journey**:
1. Click "About" button in main window
2. See clickable blue website link
3. See green "Support this project ??" link
4. Click donate link
5. Donation window opens

### In Donation Window

**Options**:
1. **Scan QR Code**: Use phone to scan and donate
2. **Click "Open PayPal"**: Opens PayPal in browser
3. **Close**: Return to About window

---

## Technical Details

### Hyperlink Navigation

**RequestNavigate Event**:
- Fires when hyperlink is clicked
- Provides URI in event args
- Must set `e.Handled = true`

**Process.Start**:
- Opens URL in default browser
- Uses `UseShellExecute = true`
- Works with https:// URLs

### Modal Dialog

**ShowDialog()**:
- Blocks interaction with parent window
- Returns when closed
- User must interact with dialog

### QR Code Loading

**Fallback Strategy**:
1. Try to load `PayPalQRCode.png`
2. If found: Display QR code
3. If not found: Show text placeholder
4. Always show "Open PayPal" button

---

## Customization Options

### Change Donation Platform

**For Other Platforms** (Patreon, Ko-fi, etc.):

1. **Update URL**:
```csharp
private const string DonationUrl = "https://ko-fi.com/yourusername";
```

2. **Update Button Text**:
```xaml
<Button Content="Open Ko-fi" ...>
```

3. **Update QR Code**: Generate QR for new platform

### Change Colors

**Donate Link Color**:
```xaml
<Hyperlink Foreground="#4CAF50">  <!-- Green -->
```

**Options**:
- `#FF9800` - Orange (more attention-grabbing)
- `#F44336` - Red (urgent)
- `#9C27B0` - Purple (unique)

**Open PayPal Button**:
```xaml
<Button Background="#4CAF50">  <!-- Green -->
```

### Add Multiple Payment Options

**Example - Add Patreon**:
```xaml
<Button Content="Support on Patreon" 
        Click="OpenPatreon_Click"
        Background="#FF424D"/>
```

Code-behind:
```csharp
private void OpenPatreon_Click(object sender, RoutedEventArgs e)
{
    Process.Start(new ProcessStartInfo
    {
        FileName = "https://patreon.com/yourusername",
        UseShellExecute = true
    });
}
```

---

## Benefits

### For Users

? **Easy Access**: One click from About window
? **Multiple Options**: QR code or direct link
? **Mobile-Friendly**: Scan QR code with phone
? **Transparent**: Clear donation purpose
? **Optional**: No pressure, just opportunity

### For Developer

? **Visibility**: Donation link in About window
? **Professionalism**: Well-designed donation dialog
? **Flexibility**: Easy to update PayPal link
? **Analytics**: Can track button clicks if desired
? **MIT License Compatible**: Donations for free software

---

## Testing Checklist

- [x] Build successful
- [ ] Click "About" button
- [ ] Verify website link is clickable (blue, underlined)
- [ ] Click website link ? Opens GitHub in browser
- [ ] Verify donate link appears (green with heart)
- [ ] Click donate link ? Donation window opens
- [ ] In donation window:
  - [ ] Heart emoji displays
  - [ ] Title and message display correctly
  - [ ] QR code displays (if image exists)
  - [ ] "Open PayPal" button works
  - [ ] Button opens PayPal in browser
  - [ ] Close button works
- [ ] Return to About window
- [ ] Test multiple times
- [ ] Test on different screens

---

## Future Enhancements

### Potential Additions

1. **Donation Tiers**
   - Show suggested amounts ($5, $10, $25)
   - Different QR codes for each amount
   - Visual buttons for each tier

2. **Thank You Animation**
   - Show thank you message after returning
   - Confetti or celebration animation
   - Track if user donated (optional)

3. **Multiple Payment Methods**
   - PayPal
   - Patreon
   - Ko-fi
   - GitHub Sponsors
   - Buy Me a Coffee

4. **Cryptocurrency Support**
   - Bitcoin QR code
   - Ethereum address
   - Other crypto options

5. **Statistics**
   - Show how many supporters
   - Display funding goal progress
   - Show recent donations (with permission)

6. **Sponsor Recognition**
   - List of supporters (opt-in)
   - Tiered sponsorship levels
   - Special thanks section

---

## Important Notes

### Privacy

- ? Donation is optional
- ? No tracking without consent
- ? No user data collected
- ? PayPal handles payment securely

### Legal

- ? Compatible with MIT License
- ? Donations are not purchases
- ? No implied warranty or support obligation
- ? Clearly labeled as donation

### Best Practices

- ? Don't be pushy - one subtle link is enough
- ? Explain how donations help
- ? Thank users for considering
- ? Keep donation process simple
- ? Update PayPal link regularly

---

## Summary

? **Website Link**: Now clickable, opens in browser
? **Donation Link**: Added to About window (green, with heart)
? **Donation Window**: Professional dialog with QR code
? **PayPal Integration**: Ready to accept donations
? **User-Friendly**: Easy to use, optional

### Changes Made

**Files Created**:
- `Views\DonateWindow.xaml`
- `Views\DonateWindow.xaml.cs`

**Files Modified**:
- `Views\AboutWindow.xaml` (added links)
- `Views\AboutWindow.xaml.cs` (added handlers)

**Next Steps**:
1. Update PayPal donation URL with your button ID
2. Add PayPal QR code image (optional)
3. Test donation flow
4. Share with users!

---

## Quick Setup Guide

### Minimum Setup (No QR Code)

1. **Update PayPal URL**:
   - Edit `Views\DonateWindow.xaml.cs`
   - Replace `YOUR_BUTTON_ID` with actual ID

2. **Test**:
   - Run application
   - Click About ? Donate
   - Click "Open PayPal"
   - Verify PayPal page opens

### Full Setup (With QR Code)

1. **Generate QR Code**:
   - Use QR code generator
   - Input your PayPal donation URL
   - Download as PNG

2. **Add to Project**:
   - Save as `PayPalQRCode.png`
   - Add to project root
   - Set Build Action to Resource

3. **Test**:
   - Run application
   - Verify QR code displays
   - Test scanning with phone
   - Verify PayPal opens

---

*Feature: Complete ?*
*Build Status: Successful ?*
*Ready to Configure: Yes ?*

**Remember to update the PayPal URL before distributing!**
