using Datalogics.PDFL;
using System;
using System.Collections.Generic;

/*
 *
 * This sample program demonstrates the use of Document.RolledBackDocuments to
 * enumerate the prior incremental revisions of a PDF and materialize each one to
 * its own file. This is the same technique the PDFObjectExplorerEx "Compare
 * incremental revisions" feature uses: enumerate the revisions, Save() each one
 * to a standalone file, then hand the resulting files to a compare engine.
 *
 * Copyright (c) 2026, Datalogics, Inc. All rights reserved.
 *
 */
namespace GetRolledBackDocuments
{
    class GetRolledBackDocuments
    {
        static void Main(string[] args)
        {
            Console.WriteLine("GetRolledBackDocuments Sample:");

            using (Library lib = new Library())
            {
                // Match PDFObjectExplorerEx: allow XFA documents to be opened.
                lib.AllowOpeningXFA = true;
                Console.WriteLine("Initialized the library.");

                // Default to an incrementally-saved test document; override with args[0].
                String sInput = @"C:\Users\saharay\Desktop\1TgHQ1_article9.pdf";
                if (args.Length > 0)
                    sInput = args[0];

                Console.WriteLine("Input file: " + sInput);

                using (Document doc = new Document(sInput))
                {
                    Console.WriteLine("Current document has " + doc.NumPages + " page(s).");

                    // Enumerate the prior incremental revisions of the document.
                    IList<RolledBackDocument> revisions = doc.RolledBackDocuments;

                    if (revisions == null || revisions.Count == 0)
                    {
                        Console.WriteLine("No prior incremental revisions found.");
                        return;
                    }

                    Console.WriteLine("Found " + revisions.Count + " prior incremental revision(s).");

                    // Materialize each revision to its own file and report on it.
                    // This mirrors ResolveCompareFiles() in the C# PDFObjectExplorerEx,
                    // which writes each chosen revision out before comparing.
                    for (int i = 0; i < revisions.Count; i++)
                    {
                        String revPath = "article9-revision-" + i + ".pdf";
                        revisions[i].Save(revPath);
                        Console.WriteLine();
                        Console.WriteLine("Revision " + i + " saved to: " + revPath);

                        // Re-open the saved revision as an ordinary Document to prove it
                        // is a usable, standalone PDF (what the compare engine consumes).
                        using (Document revDoc = new Document(revPath))
                        {
                            int revPages = revDoc.NumPages;
                            Console.WriteLine("  Revision " + i + " page count: " + revPages
                                + "  (delta vs current: " + (doc.NumPages - revPages) + ")");
                        }

                        // NOTE: do not call revisions[i].CloseDocument() here. The
                        // RolledBackDocument instances are owned by the parent Document
                        // and are released when it is disposed; closing them explicitly
                        // double-frees and raises an AccessViolationException on exit.
                    }

                    Console.WriteLine();
                    Console.WriteLine("Done. Each revision file can now be diffed against the current document.");
                }
            }
        }
    }
}
