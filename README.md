# Quiz Masters - ASP.NET Core MVC Application

## Project Overview

Quiz Masters is a web-based quiz application built with ASP.NET Core 3.1 MVC that allows users to create, manage, and take interactive quizzes. The application provides a comprehensive platform for quiz creation and participation with user authentication, score tracking, and detailed quiz management features.

## Features Implemented

### 🔐 User Authentication & Management
- **User Registration & Login**: Secure user authentication system
- **Session Management**: 30-minute session timeout for security
- **User Profile**: View and manage personal information (name, email, password)

### 📝 Quiz Management
- **Browse Quizzes**: View all available quizzes created by other users
- **Create Quiz**: 
  - Enter quiz name and description
  - Add multiple questions with 4 options (A, B, C, D)
  - Select correct answer for each question
- **My Quizzes**: View and manage only your created quizzes
- **Quiz Details**: View quiz information including name, description, and creator

### 🎯 Quiz Taking Experience
- **Take Quiz**: Attempt any available quiz
- **Interactive Questions**: Multiple-choice questions with radio button selection
- **Score Calculation**: Automatic scoring upon quiz completion
- **Result Display**: View score immediately after completing quiz

### 📊 History & Analytics
- **User History**: Track all quizzes attempted by the logged-in user
- **Score Tracking**: View marks obtained in each quiz attempt
- **Timestamp Records**: See when each quiz was taken
- **Performance Overview**: Complete history of quiz participation

### ⚙️ Quiz Administration (Creator Only)
- **CRUD Operations**: Full Create, Read, Update, Delete access for quiz creators
- **Question Management**: Add, edit, or remove questions from your quizzes
- **Quiz Editing**: Update quiz name and description
- **Quiz Deletion**: Remove quizzes you've created
- **Access Control**: Only quiz creators can modify their quizzes

### 🎮 User Interface Features
- **Home Page**: Dashboard showing all available quizzes
- **Navigation**: Easy access to different sections (Home, My Quizzes, Profile, History)
- **Action Buttons**:
  - **Take**: Start attempting a quiz
  - **Details**: View quiz information and creator details
  - **Edit**: Modify quiz (only for creators)

## Setup Instructions (How to Run)

### Prerequisites
- **.NET Core 3.1 SDK** or later
- **SQL Server LocalDB** (comes with Visual Studio)
- **Visual Studio 2019/2022** or **Visual Studio Code** (optional but recommended)

### Step-by-Step Setup

1. **Clone the Repository**
   ```bash
   git clone https://github.com/TarangPatel19273/Quiz-Master
   cd quiz-masters/QuizApplicationMVC
   ```

2. **Restore NuGet Packages**
   ```bash
   dotnet restoreq 
   ```

3. **Database Setup**
   ```bash
   # Apply database migrations
   dotnet ef database update
   ```
   
   *Note: The application uses SQL Server LocalDB with connection string: `Server=(localdb)\\mssqllocaldb;Database=QuizApp;Trusted_Connection=True`*

4. **Build the Application**
   ```bash
   dotnet build
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```

6. **Access the Application**
   - Open your web browser
   - Navigate to: `http://localhost:5000`
   - Create a new user account or login with existing credentials

### Alternative Running Methods

**Using Visual Studio:**
1. Open `QuizApplicationMVC.sln`
2. Set `QuizApplicationMVC` as startup project
3. Press `F5` or click "Start Debugging"

**Using IIS Express:**
- Application will run on `http://localhost:55644`

### Troubleshooting

- **Database Issues**: Ensure SQL Server LocalDB is installed and running
- **Migration Errors**: Delete the database and run `dotnet ef database update` again
- **Port Conflicts**: Modify the port in `Properties/launchSettings.json` if needed

## Technology Stack

- **Backend**: ASP.NET Core 3.1 MVC
- **Database**: SQL Server with Entity Framework Core 3.1.32
- **Frontend**: Razor Pages with HTML/CSS/JavaScript
- **Session Management**: ASP.NET Core Session with distributed memory cache
- **Architecture**: Repository Pattern with Dependency Injection
- **Authentication**: Session-based authentication

## Database Schema

### Core Entities
- **Users**: User information and authentication
- **Quiz**: Quiz metadata (title, description, creator)
- **Questions**: Multiple-choice questions belonging to quizzes
- **QuizUserHistory**: Historical records of completed quizzes with scores
- **QuizQuestion**: Temporary storage during quiz-taking sessions

## Team Members and Individual Contributions

This project was developed by a team of 2 members as part of the .NET course curriculum.

### 👨‍💻 Tarang Patel
- **Role**: Backend Developer & Database Designer
- **Contributions**:
  - **Models**: Designed and implemented Quiz, Question, and QuizQuestion models
  - **Controllers**: Developed QuizController and QuestionsController with full CRUD operations
  - **Repository Pattern**: Implemented QuizRepository, QuestionsRepository, and QuizQuestionRepository
  - **ViewModels**: Created QuizViewModel and QuestionViewModel for data transfer
  - **Views**: Developed Quiz and Question related Razor views and UI components
  - **Database Relations**: Established entity relationships and foreign key constraints

### 👨‍💻 Maitrey Patel
- **Role**: Full-Stack Developer & System Architect
- **Contributions**:
  - **Models**: Implemented Users and QuizUserHistory models
  - **Controllers**: Developed UsersController and HomeController
  - **Authentication System**: Implemented session-based user authentication and authorization
  - **Repository Pattern**: Created UsersRepository and QuizUserHistoryRepository
  - **ViewModels**: Designed UserViewModel, LoginViewModel, and ErrorViewModel
  - **Views**: Developed user authentication, profile, and history related views
  - **Database Context**: Configured ApplicationDBContext and Entity Framework setup
  - **Project Configuration**: Set up Startup.cs, dependency injection, and application pipeline
  - **User Interface**: Implemented navigation, layout, and overall user experience

## Project Structure

```
QuizApplicationMVC/
├── Controllers/           # MVC Controllers
│   ├── HomeController.cs
│   ├── QuizController.cs
│   ├── UsersController.cs
│   └── QuestionsController.cs
├── Models/               # Data Models
│   ├── Quiz.cs
│   ├── Questions.cs
│   ├── Users.cs
│   └── QuizUserHistory.cs
├── Repository/           # Repository Pattern Implementation
│   ├── Interfaces/       # Repository Interfaces
│   └── Implementations/  # Repository Implementations
├── ViewModels/          # View Models for data transfer
├── Views/               # Razor Views
├── Data/                # Entity Framework Context
├── Migrations/          # Database Migrations
└── wwwroot/            # Static files (CSS, JS, images)
```


## Contributing

This project was developed as part of an academic assignment. If you'd like to contribute or suggest improvements, feel free to fork the repository and submit a pull request.

## License

This project is developed for educational purposes as part of the .NET course curriculum.

---

**Happy Quizzing! 🎯📚**

*Developed by Tarang Patel and Maitrey Patel*
