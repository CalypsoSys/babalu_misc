# babalu_misc

The main solution contains four independent C# examples for the .NET 10 SDK. The three console programs use embedded sample data and exit with an error if a check fails.

## Run a console example

From the repository root, choose a project.

~~~sh
dotnet run --project ConsoleAppExpr
dotnet run --project CsvParser
dotnet run --project NestedTimer
~~~

- **ConsoleAppExpr** translates `(red OR blue) AND round` to `red blue OR round AND DONE`. It recognizes uppercase operators. Use parentheses for grouping because AND and OR have equal precedence in this example.
- **CsvParser** reads quoted fields, doubled quotes, embedded newlines and a final row without a newline. Use LF or CRLF line endings and keep each record under 102,400 characters including the terminator. This is a small parsing exercise with a fixed buffer.
- **NestedTimer** measures the sum of the integers from 1 to 100,000. Pair each `StartSubTime()` with `StopSubTime()` before calling `Stop()` so overlapping intervals are counted only once.

## Compare pasted text on Windows

Build the whole solution on Windows with `dotnet build babalu_misc.slnx`. Run the Windows Forms example with the following command.

~~~powershell
dotnet run --project CodeWinDiffer
~~~

Paste text in both panes. Optionally select **Sort** to sort the lines in each copy. Click **Diff** and choose a trusted comparison program that accepts two file paths and stays open until you finish comparing.

The app writes both inputs to temporary text files and tries to delete them when the selected process exits. A launcher that hands off to another process can exit too early. Abrupt shutdowns can leave files behind. Use sample text and avoid sensitive data.

## Standalone projects

These projects keep their own solutions or package files and are separate from the .NET 10 build.

| Folder | What it demonstrates |
| --- | --- |
| [WMI/NetCoreWMITest](WMI/NetCoreWMITest/) | A .NET 6 console query for the local machine’s manufacturer, model and physical memory. |
| [WMI/TestWMI](WMI/TestWMI/) | A .NET Framework connection check and a native C++ WMI query for the operating system and available memory. |
| [WMI/WMITest](WMI/WMITest/) | A Windows Forms example that summarizes local WMI and IIS information. The legacy IIS queries use the optional IIS 6 WMI compatibility provider. |
| [RegTest](RegTest/) | A .NET 5 registration experiment. Set `REGTEST_URL` to a test endpoint you control. The program sends an empty HTTP POST and checks for a 204 response. |
| [uigen](uigen/) | A Next.js component generator with a live preview. See its [setup instructions](uigen/README.md) for local configuration. |

The WMI examples use the current Windows account on the local computer.
