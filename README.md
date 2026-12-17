# Green Lawn Care Business Management System – Demo

CSCI 213 Final Project (ASP.NET Core Blazor, .NET 8)

## Run it
1. Install the .NET 8 SDK.
2. Open a terminal in this folder and run: `dotnet run`
3. Open http://localhost:5080 in a browser.

## Demo accounts (Log In page)
| Account | Role | What to show |
|---|---|---|
| Sarah Johnson | Residential Customer | Book a service, change/cancel (48-hour rule), pay invoice, review, report problem, message the crew |
| Fargo Mall | Commercial Customer | Multiple properties, add a property |
| Olivia Martin | Office Staff | Respond to quote requests, edit customer records, reschedule or cancel visits |
| Mike Anderson | Manager | Assign crews, resolve the open service claim (plus everything Office Staff can do) |
| Alex Lee | Administrator | Change prices, activate/deactivate users |
| Chris Brown | Crew Member | Start job, add photos, mark complete (creates invoice), message the customer |
| Taylor Davis | Technician | Treatment jobs with safety notice |

Data is stored in memory and resets each time the app restarts.

## Requirements covered
REQ-1 accounts and properties · REQ-2 quotes · REQ-3 booking and plans · REQ-4 scheduling, 48-hour rule, crew assignment ·
REQ-5 crew jobs and photos · REQ-6 admin services/prices/users · REQ-7 invoices and payments · REQ-8 reviews, claims, and messages between customers and their crew (UC-14)

## Testing Performed
- Submitted a quote to request Chicago as the city in which an error was shown because it was outside of the area
- Changed requested city to Fargo and it was successful
- Logged in as residential customer to show booking a service
- Checked the "My Service Schedule" to show that the booking was confirmed and showed the 48 hour rule
- Showed that appointments more than 48 hours away were able to be changed and cancelled
- Logged in as office staff and responded to the Fargo quote request under "Quote Requests" by entering a price and a note
- Checked "Customer Records" to show that office staff can edit and update customer information
- Rescheduled a visit under "Service Schedule" to show that office staff can move appointments
- Logged in as a manager and assigned a crew member to the Weed Control booking under "Service Schedule"
- Opened "Service Claims" and clicked "Redo" on the open claim for the missed strip of grass
- Logged in as a technician and located the Fertilization job under "My Jobs"
- Started the job and added before and after photos to record that photos were taken
- Marked the job as complete and confirmed completion

## Reed Krueger – Individual Contributions

- **Requirements:** Researched competing lawn care applications and completed Section 2 (General Description) of the SRS.
- **User Stories:** Supported US-1, US-2, and US-3, covering customer registration, account information updates, and commercial property management.
- **Fixes:** Revised the SRS based on instructor feedback by separating services and quotes, clarifying property management, and grouping user roles.
- **Testing:** Reviewed customer registration, contact information editing, property address updates, and commercial property management.
- **Application Demo:** Demonstrated editing Sarah Johnson's contact information and property address, enabling auto-pay, and viewing multiple properties under the Fargo Mall commercial account.
