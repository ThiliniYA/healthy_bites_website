# Healthy Bites – Manual Test Plan

## 1. Project Overview
Healthy Bites is a simple web application designed to help users browse healthy recipes, register an account, and access nutrition‑focused content.  
This test plan outlines the manual testing approach to ensure the website is functional, usable, and stable.

---

## 2. Scope of Testing

### In Scope
- UI testing  
- Functional testing  
- Navigation testing  
- Form validation  
- Content verification  
- Cross‑browser testing (Chrome, Edge)  
- Responsive testing (desktop, Chrome DevTools phone view, and a real iPhone 14 Pro Max)
- Accessibility testing (Lighthouse, keyboard)

### Out of Scope
- Android devices and other iPhone models.
- Performance testing  
- Security testing  
- Backend/API testing (no backend available)

---

## 3. Test Objectives
- Verify all pages load correctly  
- Ensure navigation links work  
- Validate form fields on the Register page  
- Confirm images and content display correctly  
- Check error messages appear when expected  
- Ensure user experience is consistent across pages
- Check the layout works on small screens (375px wide)
- Check the site is usable with a keyboard and a screen reader

---

## 4. Test Items
Pages included in testing:
- `index.html`  
- `recipes.html`  
- `register.html`  
- CSS, JS, and image assets

---

## 5. Test Approach
- Manual exploratory testing  
- Structured test cases  
- Positive and negative testing  
- Boundary value testing (for form fields)  
- Visual inspection for layout issues
- Accessibility audit with Lighthouse
- Regression testing after each fix

---

## 6. Test Environment
- **OS:** Windows 10 / Windows 11
- **Browsers:** Chrome (latest), Edge (latest)
- **Mobile:** iPhone 14 Pro Max, Safari (iOS)
- **Tools:** Chrome DevTools (device toolbar), Lighthouse, GitHub

---

## 7. Risks & Assumptions

### Risks
- No backend → limited functional testing  
- No authentication → limited security testing  
- Static website → no dynamic data validation

### Assumptions
- All content is static  
- No server‑side validation  
- No database integration

---

## 8. Deliverables
- Test Plan  
- Test Cases  
- Bug Reports  
- Screenshots  
- Automation (Selenium C#)
- Test summary

---

## 9. Approval
Prepared by: **Thilini Amarasekara (Junior QA – personal project)**

