# TodoApp

A small WPF to-do app built with C# and .NET.

Nothing overly complicated here. It lets you add tasks, edit them, mark them as completed, and delete them when you’re done. The goal of this project was to keep things simple and usable without turning it into a huge system.

## What it does

- Add a task with a title, description, priority, category, and optional due date
- Select an existing task to edit it
- Mark tasks as completed
- Delete tasks you no longer need
- Save everything locally so your task list is still there next time you open the app

## Tech stack

- C#
- .NET 10
- WPF
- MVVM-style structure
- JSON file storage for saving tasks

## Project structure

Here’s the rough layout:

- `Models/` holds the task data model
- `ViewModels/` contains the app logic and UI state
- `Services/` handles saving and loading tasks
- `Commands/` contains the relay command classes used by the buttons
- `MainWindow.xaml` is the main UI

## How to run it

If you’re using Visual Studio:

1. Open `TodoApp.slnx`
2. Build the project
3. Run it

If you want to use the terminal:

```powershell
dotnet build
dotnet run
```

## Where the data is stored

The app saves tasks to a local `tasks.json` file.

So if you add a few tasks, close the app, and open it again later, they should still be there.

## A couple of notes

- The app is intentionally pretty lightweight
- It does not use a database
- The UI is designed to stay usable even when the window is smaller
- Changes to tasks are saved automatically

## Why this project exists

Mostly as a clean little desktop CRUD app.

It’s a nice project for practicing:

- WPF layouts
- bindings
- commands
- property change notifications
- basic local persistence

## Future ideas

If you ever want to keep building on it, a few easy next steps would be:

- search or filter tasks
- sort by due date or priority
- overdue task highlighting
- task validation messages
- dark mode

## Final note

This project is simple on purpose, and honestly that’s part of the charm. It’s small enough to understand without digging through a ton of code, but still does something useful.
