# Student Records Demo

A C# Windows Forms portfolio project for managing a small list of fictional students.
It demonstrates validation, GPA ordering, and saving and restoring records.

## Important limitations

This is a **demo, not a secure learning management system**. The entry screen does
not authenticate users or restrict access. Records are stored as unencrypted XML.
Use fictional data only; never use real student records or sensitive information.
Protect any exported files yourself and do not commit them to the repository.

## Build and run

On Windows, install Visual Studio with the .NET desktop development workload and
the .NET Framework 4.8 targeting pack. Open `Assignemt 4.3.sln` and run the
project, or build from a Visual Studio Developer Command Prompt:

```text
msbuild "Assignemt 4.3.sln" /t:Build /p:Configuration=Debug
```

Run `bin\Debug\Assignemt 4.3.exe` and choose **Open demo**.

## Using the application

- Add a student with a positive integer ID, a nonblank name, and a GPA between
  0 and 4 inclusive. IDs must be unique. Enter decimal GPAs using your Windows
  regional decimal separator.
- Select a row and choose **Delete Student**; deletion requires confirmation.
- **Save** exports the current list as XML at a location you choose, ordered by
  descending GPA without reordering the screen. Existing files are replaced only
  after the new file has been written.
- **Load** opens a previously saved XML file. It validates the complete file
  before replacing the current list; loading over a nonempty list or unsaved
  changes requires confirmation. There is no automatic save. Save changes
  before loading or exiting.

The `exports/` directory is ignored by Git if you choose to save demo files there.

## Tests

With the .NET 8 SDK installed, run the dependency-free record tests on Windows,
macOS, or Linux:

```text
dotnet run --project tests/StudentRecords.Tests/StudentRecords.Tests.csproj
```

The checks cover decimal GPAs, validation, sorting, save/load, malformed XML,
and duplicate IDs. On Windows, also exercise the entry screen, row selection and
deletion, file dialogs, and error messages in the running application.

## Media and licensing

The original repository included images, a recording, and a ZIP archive whose
asset provenance and redistribution permissions could not be verified. They have
been removed from the current version, including the embedded login image; no
claim is made about their license. The ZIP also contained the original
hardcoded demonstration login. Existing Git history still contains the original
files and is not a secure place for secrets or real records.
