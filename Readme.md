# SetBro

SetBro is an offline workout tracker for Android and Windows, built with .NET MAUI as a university semester project.

## Features

- Create, view, edit, and delete workouts and exercises. Search workouts by name.
- Log sets, reps, and weight in kilograms. Pick a previous exercise to prefill these values from your last entry.
- Add notes and attach a photo to each exercise using the camera or gallery.
- Share a workout as a text summary with the date, exercises, and notes.

## Implementation

SetBro uses C# and XAML on .NET 9. Its four screens follow the MVVM pattern with `CommunityToolkit.Mvvm` and use MAUI Shell for navigation. Workout data is stored locally in SQLite.
