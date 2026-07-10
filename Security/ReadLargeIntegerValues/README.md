# ReadLargeIntegerValues (C#)

Demonstrates reading PDF integer values above the signed 32-bit range
(2^31-1). `PDFInteger.Value` (32-bit) truncates them; `PDFInteger.LongValue`
(64-bit) returns them intact. The motivating case is signature `/ByteRange`
offsets in documents larger than 2 GB, read by the DocMDP revision comparer.

## Library reference

`ReadLargeIntegerValues.csproj` references a **local DLE build** because the
`LongValue` accessor (APDFL-6717) is not yet in a released package:

```
C:\Users\saharay\dle\build\release-x86_64\generators\Datalogics.PDFL.dll
```

Once the fix ships, swap the `<Reference>` for the released package:
`<PackageReference Include="Adobe.PDF.Library.LM.NET" Version="18.*" />`.

## Build & run (Windows, cmd)

The managed DLL is referenced directly, but the dependent APDFL native DLLs and
the `Resources` folder live in the generators directory, so put it on `PATH`:

```bat
set "PATH=C:\Users\saharay\dle\build\release-x86_64\generators;%PATH%"
dotnet run
```

Pass a PDF path as the first argument to override the default input
(`gap2-bigint-test.pdf` on the Desktop).

## Expected output

```
/BigInt
  Value     (32-bit) = 705032704     <- truncated
  LongValue (64-bit) = 5000000000    (expected 5000000000)

Signature /ByteRange
  Value     (32-bit) = [0 -1073741824 -1073729479 5000]   <- the two > 2 GB offsets wrap negative
  LongValue (64-bit) = [0 3221225472 3221237817 5000]     (expected [0 3221225472 3221237817 5000])
```
