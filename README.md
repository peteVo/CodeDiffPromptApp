# Code Diff Prompt Generator

A minimal WPF application that helps generate structured prompts for large language models (LLMs) based on code changes.

## What It Does

- Lets you enter original and modified code snippets.
- Generates a prompt describing the change for LLM analysis.
- Copies the prompt to clipboard with subtle visual feedback.

## How It Works

1. Paste or type code into the "Original Code" and "Modified Code" boxes.
2. Click "Generate Prompt" to create a detailed prompt.
3. Click "Copy to Clipboard" to copy the prompt (button briefly changes to "Copied!").

## Requirements

- .NET 6 or later
- Windows (WPF support)
- Visual Studio Code or any C# IDE

## Run

```bash
dotnet run
```

## Technologies
- C#
- WPF
- XAML