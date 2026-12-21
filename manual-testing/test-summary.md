# Healthy Bites – Test Summary

## 1. Overview
This document summarises the results of the manual testing completed for the Healthy Bites website.
The goal was to check basic functionality, navigation, layout, and form behaviour across all pages.
Testing was carried out on Windows 10/11 using Chrome and Edge.

## 2. Testing Completed
The following areas were covered:
- Page loading and basic functionality
- Navigation between pages
- Layout and styling checks
- Content and image verification
- Form validation on the Register page
- Positive and negative test scenarios

## 3. Overall Result
The website is functional and stable for desktop use.
All pages load correctly, and navigation works as expected.
Content displays properly, and the layout remains consistent across tested browsers.

## 4. Key Findings

**Passed**
- All pages load without errors
- Navigation links work correctly
- Images and text display as expected
- Layout is consistent across Chrome and Edge
- Positive form submissions behave correctly (see Bug 002 note below regarding the embedded video)

**Failed / Issues Found**
- Email field does not show a clear validation error for invalid formats (Bug 001)
- Embedded YouTube video on the home page does not load (Bug 002)
- Password field has no character restrictions beyond length (Bug 003)

All issues are documented in `bug-reports.md`.

> Note: The site has no backend, so form submissions are not saved or processed server-side. This is expected behaviour per the project scope (see Test Plan, Section 2 & 7) and is not counted as a defect.

## 5. Defect Summary
- Total defects found: 5 
- High severity: 2 (Bug 002, Bug 005)
- Medium severity: 2 (Bug 001, Bug 004)
- Low severity: 1 (Bug 003)
- Fixed and retested: 2 (Bug 004, Bug 005)
- Open: 3 (Bug 001, Bug 002, Bug 003)

## 6. Recommendations
- Add client-side validation with a clear, visible error message for invalid email formats
- Investigate and fix the embedded YouTube video on the home page
- Define and enforce stricter password composition rules if required
- Add backend support if future features require data storage

## 7. Conclusion
Healthy Bites works well as a simple static website.
The core pages behave as expected, and the user experience is smooth for basic browsing.
The issues found are minor and well understood.
Manual testing is complete, and the project has since been extended with automated regression tests covering navigation and Register form validation (see `automation/` folder).

## 8. Testing Mobile & Accessibility

**What I tested**
- Mobile layout in Chrome DevTools (iPhone SE) and on a real iPhone 14 Pro Max (Safari)
- Accessibility with Lighthouse and keyboard-only testing
- Test cases TC-027 to TC-032

**What I found**
- The menu was cut off on phones, and it covered page titles (Bug 005)
- Low contrast on the menu text on Recipes and Register. Lighthouse score was 96 (Bug 004)

**What I did**
- Fixed both bugs with CSS, then retested all 3 pages
- Checked that the fixes did not break the Home page (regression testing)

**Result**
- All round 2 test cases pass
- Lighthouse accessibility score is 100 on all 3 pages
