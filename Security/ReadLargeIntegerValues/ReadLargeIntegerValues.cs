using Datalogics.PDFL;
using System;

/*
 *
 * This sample program demonstrates reading PDF integer values that exceed the
 * signed 32-bit range (2^31-1 = 2,147,483,647). The legacy 32-bit accessor
 * PDFInteger.Value truncates such values; the 64-bit accessor
 * PDFInteger.LongValue returns them intact.
 *
 * The motivating case is signature /ByteRange offsets in a document larger than
 * 2 GB. The "Compare incremental revisions" (DocMDP) feature in
 * PDFObjectExplorerEx reads those offsets to locate the signed-revision
 * boundary; an offset read through the 32-bit accessor wraps to a negative
 * number and the boundary is lost.
 *
 * Copyright (c) 2026, Datalogics, Inc. All rights reserved.
 *
 */
namespace ReadLargeIntegerValues
{
    class ReadLargeIntegerValues
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ReadLargeIntegerValues Sample:");

            using (Library lib = new Library())
            {
                // Match PDFObjectExplorerEx: allow XFA documents to be opened.
                lib.AllowOpeningXFA = true;
                Console.WriteLine("Initialized the library.");

                // Default to the crafted test document; override with args[0].
                String sInput = @"C:\Users\saharay\Desktop\gap2-bigint-test.pdf";
                if (args.Length > 0)
                    sInput = args[0];

                Console.WriteLine("Input file: " + sInput);

                using (Document doc = new Document(sInput))
                {
                    PDFDict root = doc.Root;

                    // A plain catalog integer above 2^31: /BigInt 5000000000.
                    if (root.Get("BigInt") is PDFInteger bigInt)
                    {
                        Console.WriteLine();
                        Console.WriteLine("/BigInt");
                        Console.WriteLine("  Value     (32-bit) = " + bigInt.Value + "   <- truncated");
                        Console.WriteLine("  LongValue (64-bit) = " + bigInt.LongValue + "   (expected 5000000000)");
                    }

                    // The DocMDP use case: signature /ByteRange offsets > 2^31,
                    // reached the same way the revision comparer does:
                    // Root -> AcroForm -> Fields[0] -> V -> ByteRange.
                    if (root.Get("AcroForm") is PDFDict acro
                        && acro.Get("Fields") is PDFArray fields && fields.Length > 0
                        && fields.Get(0) is PDFDict field
                        && field.Get("V") is PDFDict sig
                        && sig.Get("ByteRange") is PDFArray byteRange)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Signature /ByteRange");

                        Console.Write("  Value     (32-bit) = [");
                        for (int i = 0; i < byteRange.Length; i++)
                            Console.Write((i > 0 ? " " : "") + ((PDFInteger)byteRange.Get(i)).Value);
                        Console.WriteLine("]   <- the two > 2 GB offsets wrap negative");

                        Console.Write("  LongValue (64-bit) = [");
                        for (int i = 0; i < byteRange.Length; i++)
                            Console.Write((i > 0 ? " " : "") + ((PDFInteger)byteRange.Get(i)).LongValue);
                        Console.WriteLine("]   (expected [0 3221225472 3221237817 5000])");
                    }
                }

                Console.WriteLine();
                Console.WriteLine("Done.");
            }
        }
    }
}
