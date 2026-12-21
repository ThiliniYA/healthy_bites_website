# Healthy Bites – QA Portfolio Project
[![Selenium Tests](https://github.com/ThiliniYA/healthy_bites_website/actions/workflows/tests.yml/badge.svg)](https://github.com/ThiliniYA/healthy_bites_website/actions/workflows/tests.yml)

**Live demo:** [thiliniya.github.io/healthy_bites_website](https://thiliniya.github.io/healthy_bites_website/)

**Tech used:** HTML, CSS, JavaScript, C#, Selenium WebDriver, NUnit, .NET 8

I built the Healthy Bites website during my diploma to practise coding (HTML, CSS and JavaScript).

Outside my diploma work, I also used it to practise QA on my own. This work includes:
- Test plan and test cases
- Manual testing and bug reports
- Selenium C# automation tests

I am a beginner learning automation, and I use this project to keep building my skills.



---
## 🖼️ Preview

| Home | Recipes | Register |
|---|---|---|
| ![Home page](docs/readme-screenshots/Home.png) | ![Recipes page](docs/readme-screenshots/Recipes.png) | ![Register page](docs/readme-screenshots/Register.png) |

---

## 🌱 What This Project Shows

- Manual testing on a real website  
- Clear test cases  
- Bug reports with steps and expected results  
- A simple test plan  
- A test summary  
- Basic automation (Selenium C#)
- Mobile and accessibility testing (Lighthouse score 100 on all pages) 
- Clean project structure  
- My ability to learn and improve

---

## 📄 Manual Testing Documents

All manual testing work is inside the **manual-testing** folder:

- **test-plan.md** – how I planned the testing  
- **test-cases.md** – positive, negative, UI, and cross‑browser cases  
- **bug-reports.md** – real bugs found during testing  
- **test-summary.md** – final results and recommendations  

These documents show how I think as a QA and how I test a simple website.

---

## 🐞 Bugs Found

I found **5 bugs**. **2 are fixed and retested**, and 3 are still open.

| Bug | Problem | Status |
|---|---|---|
| 001 | Invalid email has no clear error message | Open |
| 002 | YouTube video on Home page does not load | Open |
| 003 | Password allows any characters | Open |
| 004 | Menu text has low contrast (Lighthouse 96) | Fixed and retested |
| 005 | Menu cut off and covers titles on mobile | Fixed and retested |

Full details are in [bug-reports.md](manual-testing/bug-reports.md).

**Bug 004: before and after the fix**

| Before | After |
|---|---|
| ![Before fix](manual-testing/Screenshots/Recipe_before_Fix.png) | ![After fix](manual-testing/Screenshots/Recipe_After_Fix.png) |
| ![Before fix](manual-testing/Screenshots/Register_before_Fix.png) | ![After fix](manual-testing/Screenshots/Register_After_Fix.png) |
---

## 🧪 Automation

The **automation** folder has 11 Selenium C# tests that I wrote myself.

- Built with C#, Selenium WebDriver and NUnit
- Uses the Page Object Model (each page has its own class)
- Test names match the manual test case IDs, for example `TC001_VerifyHomePageLoads`

### How to run the tests

You need the .NET 8 SDK and Google Chrome installed. Then run:

```
cd automation
dotnet test
```

The tests open the local HTML files, so you don't need a web server. See [automation/README.md](automation/README.md) for more details.

---

## 🖥️ What the Website Includes

Healthy Bites is a static website with:

- Home page  
- Recipes page  
- Register page  
- Images, CSS, and JavaScript files  

I used this website to practise testing navigation, layout, form validation, and content.

---

## 🎯 Why I Built This Project

I built Healthy Bites to:

- practise real QA work  
- show my manual testing experience  
- learn automation step by step  
- create a clean project for my GitHub portfolio  
- demonstrate how I learn and improve  

---

## 👩‍💻 About Me

I am a junior QA with real manual testing experience.  
I am learning automation and enjoy improving my skills through small projects like this.

This project is part of my QA portfolio to help me grow into a QA Automation role.


