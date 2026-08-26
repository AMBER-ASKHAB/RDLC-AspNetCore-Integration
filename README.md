# RDLC Reporting in ASP.NET Core

Personal notes on getting RDLC (Report Definition Language, Client-side) reports
working in ASP.NET Core MVC, including the workarounds required and the errors
I actually hit.

## Why this is awkward

RDLC was built for .NET Framework. Microsoft never ported it to .NET Core, so:

- **The Visual Studio RDLC designer only works in .NET Framework projects.** You
  cannot visually design a `.rdlc` inside a .NET Core project — it opens as raw XML.
- **There is no `ReportViewer` control on Core.** The old Web Forms control with
  paging and a print button doesn't exist. You render to bytes and return a file.
- Rendering is handled by a community package, not Microsoft.

The workaround: design reports in a throwaway .NET Framework project, then copy the
`.rdlc` file into your Core project. This works because the `.rdlc` is just XML —
once designed, it carries a snapshot of the data structure and no longer needs the
original model class.

## Core concepts

| Piece | What it is | Provided by |
|---|---|---|
| `.rdlc` file | XML defining layout: tables, headers, groups, formatting | You, via designer |
| Dataset | The *shape* of data the report expects (field names/types) | Defined at design time |
| Data source | The *actual* rows supplied at runtime | Your C# code |
| Renderer | Combines layout + data into PDF/Excel/Word | ReportViewer Core package |

**Key idea:** the `.rdlc` has no knowledge of your database, EF context, or
repositories. It only knows "I expect a dataset named `DataSetEmployee` with fields
X, Y, Z." Your code hands it matching objects at runtime.

## Setup

### 1. Install the designer extension
`Extensions → Manage Extensions → Browse` → search **Microsoft RDLC Report Designer**
→ install → **restart Visual Studio** (won't activate until you do).

### 2. Create two projects in one solution
- **Main project:** ASP.NET Core MVC (.NET 8/9+)
- **Dummy project:** .NET Framework Console App — used *only* to design reports

### 3. Install the rendering package in the Core project
```
dotnet add package ReportViewerCore.NETCore
```

For charts or images, also add:
```
dotnet add package System.Text.Encoding.CodePages
```
and register it in `Program.cs`:
```csharp
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
```

## Designing the report

In the **dummy .NET Framework project**:

1. Create the model class:
```csharp
public class Employee
{
    public int EmployeeId { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public decimal Salary { get; set; }
}
```

2. **Build the project.** The designer reads compiled assemblies, not source files.
   A class you just typed won't appear until you compile.

3. `Add → New Item → Report` → name it e.g. `EmployeeReport.rdlc`

4. In the **Report Data** pane (`View → Report Data`, or `Ctrl+Alt+D` — only visible
   while an `.rdlc` is the active document):
   - **Datasets → New** → choose **Object** → select your `Employee` class
   - **Name the dataset carefully** (e.g. `DataSetEmployee`) — this string must match
     your code exactly
   - Drag a **Table** onto the design surface, bind columns to fields

5. To use parameters: **Parameters → Add Parameter**, set name and type. Parameters
   must exist in the `.rdlc` before code can pass them.

6. Copy the `.rdlc` into a `/Reports` folder in your Core project. In file properties,
   set **Copy to Output Directory: Copy if newer**.

## Rendering from a controller

```csharp
using Microsoft.Reporting.NETCore;

public IActionResult DownloadReport(string department = null)
{
    var path = Path.Combine(_env.ContentRootPath, "Reports", "EmployeeReport.rdlc");

    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
    var report = new LocalReport();
    report.LoadReportDefinition(stream);

    var employees = _repository.GetEmployees();
    if (!string.IsNullOrEmpty(department))
        employees = employees.Where(e => e.Department == department).ToList();

    // Dataset name MUST match the RDLC exactly
    report.DataSources.Add(new ReportDataSource("DataSetEmployee", employees));

    // Only pass parameters that are defined in the RDLC
    report.SetParameters(new ReportParameter("ReportTitle", "Employee Report"));

    byte[] pdfBytes = report.Render("PDF");

    return File(pdfBytes, "application/pdf", "EmployeeReport.pdf");
}
```

`_env` is `IWebHostEnvironment`, injected via the constructor.

### Export formats
Change the `Render()` argument: `"PDF"`, `"EXCELOPENXML"`, `"WORDOPENXML"`, `"IMAGE"`.

### Inline display instead of download
Return `File(pdfBytes, "application/pdf")` without a filename — the browser's PDF
viewer opens it in-tab rather than downloading.

## Troubleshooting

### `LocalProcessingException: An error occurred during local report processing`
This is a **wrapper** exception — it tells you nothing on its own. **Always expand
the Inner Exception**; the real cause is one layer down. Most common causes:

- **Passing a parameter not defined in the `.rdlc`.** The engine rejects unknown
  parameters. Add it in the designer first (Report Data → Parameters).
- **Dataset name mismatch.** The string in `ReportDataSource("...")` must match the
  dataset name in the report character for character.
- **Field name mismatch** between the report's expected fields and your model's
  property names.

**Fastest way to isolate:** comment out `SetParameters` and re-run. If it works,
the parameter was the problem; if not, look at the dataset name.

### Data Source wizard shows an empty object list
The class doesn't exist yet, or the project hasn't been rebuilt since you created it.
Cancel the wizard, build (`Ctrl+Shift+B`), reopen.

### A property doesn't appear as a report field
RDLC binds to **public properties with getters** only — not fields, not private members.

### Report file not found at runtime
Check the `.rdlc` file's properties: **Copy to Output Directory** must be set to
*Copy if newer* or *Copy always*.

## Key takeaways

- Design in .NET Framework, render in .NET Core — the `.rdlc` is portable XML.
- Dataset name matching is the single most common failure point.
- Parameters must be declared in the report before code can set them.
- No in-page viewer on Core; you export to a file format instead.
- Always read the Inner Exception, never the wrapper.
