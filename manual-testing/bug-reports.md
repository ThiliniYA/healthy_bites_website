# Healthy Bites – Bug Reports

Below are the real bugs identified during manual testing of the Healthy Bites website.

## 🐞 Bug 001 – Email Field Accepts Invalid Email Format Without Error Message

**Severity:** Medium
**Priority:** High
**Page:** `register.html`

### Description
The registration form does not show a custom validation error for invalid email formats. Some clearly invalid values (e.g. `abc`, `user@com`) are only caught by the browser's built-in email check, with no page-level message explaining what's wrong. There is no custom validation logic for the email field at all.

### Steps to Reproduce
1. Navigate to `register.html`
2. Enter an invalid email format, e.g. `abc` or `user@com`
3. Fill in the remaining fields with valid data
4. Click Submit

### Expected Result
The form should display a clear, page-level error message and prevent submission.

### Actual Result
No custom error message appears anywhere on the page. The form relies solely on the browser's native validation, which blocks submission silently (via a small browser tooltip) rather than informing the user through the page itself.

---

## 🐞 Bug 002 – Embedded YouTube Video Does Not Load

**Severity:** High
**Priority:** High
**Page:** `index.html`

### Description
The home page embeds a YouTube video via an `<iframe>` in the "Quick Healthy Meal Ideas" section. The video does not load/play as expected.

### Steps to Reproduce
1. Navigate to `index.html`
2. Scroll to the "Quick Healthy Meal Ideas" section
3. Observe the embedded video area

### Expected Result
The embedded YouTube video should load and be playable directly on the page.

### Actual Result
The video does not load correctly in the embedded player.

---

## 🐞 Bug 003 – Password Field Allows Any Characters

**Severity:** Low
**Priority:** Medium
**Page:** `register.html`

### Description
The password field allows any characters or numbers without restrictions.
If the requirement is "minimum 6 characters," this is acceptable.
If stricter validation is expected, this is a bug.

### Steps to Reproduce
1. Navigate to `register.html`
2. Enter any characters
3. Submit the form

### Expected Result
The password should meet the defined criteria.

### Actual Result
Password accepts any characters.

---

## 🐞 Bug 004 – Menu Text Has Low Contrast on Recipes and Register Pages

**Severity:** Medium
**Priority:** Medium
**Page:** `recipes.html`, `register.html`
**Status:** Fixed and retested (see TC-031)

### Description
The menu bar uses a see-through background colour (`#8b892281`). On the Home page, there is a dark photo behind it, so the white text is easy to read. On Recipes and Register the background behind it is white, so the menu bar looks pale and the white text is hard to read. Lighthouse reported: "Background and foreground colors do not have a sufficient contrast ratio."

### Steps to Reproduce
1. Open `recipes.html` in Chrome
2. Open DevTools and go to the Lighthouse tab
3. Select Accessibility and Mobile, then click "Analyse page load"

### Expected Result
No contrast warnings. Menu text is easy to read on every page.

### Actual Result
Accessibility score was 96 on both pages, with a contrast warning for the menu text.

### Fix
Added a solid, darker menu background on every page except Home (`body: not(.homepage) .navbar`). After the fix, the retest scored 100 on all 3 pages.

### Evidence
Before and after screenshots are in the `Screenshots` folder.

---

## 🐞 Bug 005 – Menu Is Cut Off and Covers Page Titles on Mobile

**Severity:** High
**Priority:** High
**Page:** All pages (mobile view)
**Status:** Fixed and retested (see TC-028 and TC-030)

### Description
On small screens, the menu bar is wider than the screen. The "Register" link is pushed off the screen, so mobile users cannot reach the Register page from the menu. The logo also wraps onto two lines. On Recipes and Register, the menu covers the page title.

### Steps to Reproduce
1. Open the site in Chrome
2. Open DevTools and turn on the device toolbar
3. Select iPhone SE (375 x 667)
4. Look at the menu on each page

### Expected Result
The logo and all 3 menu links are visible. Page titles are not covered.

### Actual Result
Only "Home" and "Recipes" are visible. "Register" is cut off. The logo wraps, and the menu covers the titles on Recipes and Register.

### Fix
Added a CSS media query for screens up to 600px wide. The logo now sits above the links, with smaller padding and gaps. The menu takes up its own space on Recipes and Register, so it no longer covers the titles. Retested in DevTools and on an iPhone 14 Pro Max.

### Evidence
Before and after screenshots are in the `Screenshots` folder.

---

## Summary
This bug list includes only the issues confirmed during testing.



