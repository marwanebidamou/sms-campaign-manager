# SMS Campaign Manager

A Windows desktop app for managing contacts and sending SMS and email campaigns. I built it as a student between November 2016 and March 2017. The interface is in French.

## Features

- Contacts: add, edit, delete and search by city, country or segment
- Segments: group contacts and target them together
- Campaigns: group the messages that are sent
- Bulk SMS through a GSM modem, using AT commands over a serial port
- Bulk email through Gmail SMTP
- Login with administrator and standard accounts

## Built with

- C# and Windows Forms, .NET Framework 4.5.2
- SQL Server, accessed with ADO.NET and stored procedures
- Bunifu UI 1.52

## Running it

You need Windows, Visual Studio, SQL Server, Microsoft Excel and the Bunifu UI library. Bunifu is a commercial library, so it is not included.

The database script is not included, so the app does not run as it is. The tables, views and stored procedures (`PS_*`) would have to be recreated from the calls in the code. The connection string is in `SMS/class/DAL/DataAccessLayer.cs`.

## Known limitations

- The modem port is fixed to `COM6` in `ClsSMS.cs`.
- An SMS is recorded as sent even if sending fails.
- The Excel export is not finished.
