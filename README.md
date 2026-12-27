# Hotel Manager

A desktop hotel management system built with C# and Windows Forms on a 3-tier architecture, using ADO.NET and SQL Server.

## Features

- Login with salted PBKDF2 password hashing and a first-run setup for the first user
- Clients: list, add, edit and delete
- Rooms: list, add, edit and delete, with deletion blocked while the room has reservations
- Reservations: create and delete, with overlap checking so the same room cannot be double-booked
- Invoices: issue an invoice for a reservation, locked once issued
- Dashboard with summary cards and the latest reservations

## Tech stack

- C# / .NET Framework 4.8
- Windows Forms
- ADO.NET (no ORM)
- SQL Server (local instance, Windows Authentication)

## Architecture

Three layers:

- Presentation: WinForms forms and user input handling
- Business layer: clsClient, clsRoom, clsReservation and the rules they enforce (validation, room availability, check-out after check-in)
- Data access: one static class per table (clsClientsData, clsRoomsData, clsReservationsData) holding all SQL for that table
- Database: Hotel_Management

## Database

- Client_tb: clients
- Rooms_tb: rooms, type and nightly price
- Reservation_tb: reservations: client, room, check-in and check-out
- Invoice_tb: issued invoices

## How to run

1. Run the SQL script to create the Hotel_Management database and its tables.
2. Open HotelManagement.sln in Visual Studio.
3. Update the HotelDb connection string in the Presentation project's App.config to point at your SQL Server instance.
4. Build and run. On first run the login screen asks you to create the first user.
