# Community Event Management System

## Technology Stack

- Visual Studio 2022
- Blazor Web App, .NET 8, Interactive Server rendering
- Entity Framework Core 8
- MS SQL Server LocalDB
- MSTest automated tests

## Main Requirements Covered

- Administrators can create and manage events.
- Administrators can manage participants, venues, and activities.
- Users can view upcoming events.
- Users can filter events by date, venue, activity category, and search text.
- Customers can sign up, login, view a customer dashboard, register for events, cancel registrations, and rate events.
- Admins can login and use an admin dashboard to create venues, activities, and events.
- Registrations connect participants and events as a many-to-many relationship.
- Events connect to activities and venues using junction tables.
- The landing page uses an image, video element, and Three.js scene for a richer web experience.

## OO Design Evidence

- `BaseEntity` is an abstract parent class shared by `CommunityEvent`, `Participant`, `Venue`, and `ActivityItem`.
- `GetDisplayName()` is overridden by derived classes to demonstrate polymorphism.
- Constructors are used in `CommunityEvent` for clear object initialisation.
- Service interfaces such as `IEventService`, `IVenueService`, and `IRegistrationService` demonstrate abstraction.
- `BaseEntityService<T>` is inherited by specific service classes to show reuse and generic programming.
- Dependency Injection is used in `Program.cs` to register services.
- `UserService` and `DemoSessionService` separate authentication/session concerns from UI pages.

## Database Tables

- `Events`
- `Participants`
- `Venues`
- `Activities`
- `Registrations`
- `EventVenues`
- `EventActivities`
- `AppUsers`
- `EventRatings`

## UML Class Diagram Starter

```mermaid
classDiagram
    BaseEntity <|-- CommunityEvent
    BaseEntity <|-- Participant
    BaseEntity <|-- Venue
    BaseEntity <|-- ActivityItem
    CommunityEvent "1" --> "*" Registration
    Participant "1" --> "*" Registration
    CommunityEvent "1" --> "*" EventVenue
    Venue "1" --> "*" EventVenue
    CommunityEvent "1" --> "*" EventActivity
    ActivityItem "1" --> "*" EventActivity
    CommunityEvent "1" --> "*" EventRating
    Participant "1" --> "*" EventRating
    AppUser "0..1" --> "0..1" Participant
    IEventService <|.. EventService
    IRegistrationService <|.. RegistrationService
    IUserService <|.. UserService
    BaseEntityService~CommunityEvent~ <|-- EventService
```

## Demo Accounts

```text
Admin: admin@community.test / Password123!
Customer: asha.rai@example.com / Password123!
```

## Visual Studio Database Setup

Open the solution in Visual Studio 2022:

```text
CommunityEventManagement.sln
```

Then run this in Package Manager Console:

```powershell
Update-Database
```

Or from the command line in the solution folder:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update --project CommunityEventManagement\CommunityEventManagement.csproj --startup-project CommunityEventManagement\CommunityEventManagement.csproj
```

The connection string is in `CommunityEventManagement/appsettings.json` and targets:

```text
(localdb)\MSSQLLocalDB
```

## Automated Test Evidence

Test project:

```text
CommunityEventManagement.Tests
```

Command used:

```powershell
dotnet test CommunityEventManagement.sln
```

Latest result:

```text
Passed: 4
Failed: 0
Skipped: 0
```

Covered automated tests:

- Event has capacity when confirmed registrations are below capacity.
- Event is full when confirmed registrations meet capacity.
- Cancelled registrations are ignored in confirmed count.
- Polymorphic `GetDisplayName()` behavior works for a participant referenced as `BaseEntity`.

## Manual Test Plan Starter

| Test ID | Area | Test Data | Expected Result | Status |
| --- | --- | --- | --- | --- |
| TC-001 | Event list | Open `/events` | Upcoming seeded events are displayed | Not run |
| TC-002 | Event filter | Select venue filter | Only matching venue events are shown | Not run |
| TC-003 | Event filter | Select activity category | Only matching category events are shown | Not run |
| TC-004 | Registration | Valid name, email, phone | Registration is confirmed | Not run |
| TC-005 | Registration validation | Empty name/email | Validation message is shown | Not run |
| TC-006 | Admin event | Create future event | Event is saved and appears in list | Not run |
| TC-007 | Admin event validation | Event date in past | Error message is shown | Not run |
| TC-008 | Reference data | Add venue/activity/participant | New record appears in list | Not run |
| TC-009 | Customer dashboard | Login as customer | Dashboard shows registrations and available events | Not run |
| TC-010 | Cancellation | Cancel confirmed registration | Registration status changes to Cancelled | Not run |
| TC-011 | Rating | Submit score 1-5 | Rating is saved for selected event | Not run |
| TC-012 | Admin dashboard | Login as admin | Venue/activity/event creation forms are available | Not run |
