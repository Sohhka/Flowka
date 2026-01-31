# Flowka

A cross-platform productivity application built with **.NET MAUI 9**. Flowka combines task management, notes, calendar, and Kanban boards in a modern interface with full dark and light theme support.

![Dashboard](img/dashboard.png)

## Features

### Kanban Board
Organize your tasks visually with a fully customizable Kanban board. Create custom columns, drag tasks between statuses, assign priorities, and get a quick summary of each task with image previews.

![Kanban Board](img/kanban.png)

### Notes
Create and organize rich notes with tags, colors, and image attachments. Notes display image previews directly on cards with a +N badge for multiple attachments.

![Notes](img/note.png)
![Create Note](img/create_note.png)

### Calendar
Plan your schedule with an integrated calendar supporting day, week, and month views. Create events with start/end times and get a clear visual overview of your upcoming schedule.

![Calendar](img/calendar.png)

### Task Management
Create detailed tasks with priorities (Low, Medium, High, Critical), due dates, tags, descriptions, and image attachments. Track your progress across all your projects.

![Create Task](img/create_task.png)

### User Profile
Manage your account, view your activity statistics, and customize your experience.

![Profile](img/profile.png)

### Settings
Configure the application to your needs: theme selection (Dark/Light/System), language (French, English, Spanish, German, Italian), notifications, calendar defaults, data export/import, and more.

![Settings](img/parameters.png)

### Dark & Light Themes
Flowka fully supports both dark and light themes. Every screen, popup, and component adapts seamlessly to your preferred theme.

| Dark Theme | Light Theme |
|:---:|:---:|
| ![Dark Theme](img/dark_theme.png) | ![Light Theme](img/ligh_theme.png) |

### Process performance
![Process performance](img/monitor.png)

## Tech Stack

- **.NET 9** / **C# 13**
- **.NET MAUI 9** (Multi-platform App UI)
- **CommunityToolkit.Mvvm** (MVVM architecture with source generators)
- **CommunityToolkit.Maui** (Custom popups, converters, behaviors)
- **SQLite** (Local data persistence via sqlite-net-pcl)
- **Font Awesome** (Icons)
- **Inter / Montserrat** (Typography)

## Project Structure

```
Flowka/
├── src/
│   ├── Flowka.Core/          # Models, interfaces, constants, enums
│   ├── Flowka.Data/          # Data access layer, repositories
│   └── Flowka.App/           # MAUI application (ViewModels, Views, Services)
├── tests/
│   └── Flowka.Tests/         # Unit tests (xUnit + Moq)
├── img/                      # Screenshots for documentation
├── Flowka.sln                # Solution file
├── global.json               # .NET SDK version constraint
└── build-and-watch.ps1       # Build & auto-reload script (PowerShell)
```

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (9.0.310 or later)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (17.8+) with the **.NET MAUI** workload installed
  - Or **VS Code** with the [.NET MAUI extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.dotnet-maui)
- **Windows 10** (build 19041) or later for running the Windows target

### Install the MAUI workload

```bash
dotnet workload install maui
```

## Build & Run

### Using the command line

```bash
# Clone the repository
git clone https://github.com/YOUR_USERNAME/Flowka.git
cd Flowka

# Restore dependencies
dotnet restore

# Build for Windows (Debug)
dotnet build src/Flowka.App/Flowka.App.csproj -f net9.0-windows10.0.19041.0 -c Debug

# Run the application
dotnet build src/Flowka.App/Flowka.App.csproj -f net9.0-windows10.0.19041.0 -c Debug -t:Run
```

### Using the build script (Windows PowerShell)

The included `build-and-watch.ps1` script builds the project and watches for file changes to auto-rebuild:

```powershell
.\build-and-watch.ps1
```

### Using Visual Studio

1. Open `Flowka.sln`
2. Set `Flowka.App` as the startup project
3. Select the **Windows Machine** target
4. Press **F5** to build and run

### Running the executable directly

After building, the executable is located at:
```
src\Flowka.App\bin\Debug\net9.0-windows10.0.19041.0\win10-x64\Flowka.App.exe
```

## Test Account

A test account is automatically seeded on first launch:

| Field    | Value              |
|----------|--------------------|
| Email    | `test@flowka.app`  |
| Password | `test123456`       |

You can also create your own account from the registration page.

## Running Tests

```bash
dotnet test tests/Flowka.Tests/Flowka.Tests.csproj
```

## Supported Languages

- French (default)
- English
- Spanish
- German
- Italian

Language can be changed in **Settings**. The application reloads automatically when you switch languages.

## Supported Platforms

| Platform | Status |
|----------|--------|
| Windows 10/11 | Fully supported |
| Android | Build target available |
| iOS | Build target available |
| macOS (Catalyst) | Build target available |

> **Note:** The primary development and testing target is Windows. Other platforms have build support but may require additional testing.

## License

This project is open source. See the [LICENSE](LICENSE) file for details.

## Contributing

Contributions are welcome! Feel free to open issues or submit pull requests.

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/my-feature`)
3. Commit your changes (`git commit -m "Add my feature"`)
4. Push to the branch (`git push origin feature/my-feature`)
5. Open a Pull Request
