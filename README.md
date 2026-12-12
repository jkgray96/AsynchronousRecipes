# Asynchronous Recipes

A C# console application built as part of my learning journey with C#. This project explores asynchronous programming through a simulated recipe API.

## Features

- Fetch recipe details using asynchronous methods.
- Load ingredients and instructions concurrently using `Task.WhenAll`.
- Support cancellation using `CancellationToken` and `CancellationTokenSource`.
- Handle missing recipe IDs using exception handling.
- Display recipe information, ingredients and instructions.

## Technologies

- C#
- .NET
- `async` / `await`
- `Task` and `Task.WhenAll`
- `CancellationToken`
- Dictionaries and collections

## How to Run

1. Clone or download the repository.
2. Open `AsynchronousRecipes.csproj` in JetBrains Rider or another compatible C# IDE.
3. Run the application.

## What I Learned

This project helped me practise asynchronous programming in C#, including running tasks concurrently, handling cancellation, working with simulated API requests and managing exceptions.

The API responses are simulated using in-memory dictionaries and `Task.Delay`; no external API is used.