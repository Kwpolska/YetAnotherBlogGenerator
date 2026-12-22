// YetAnotherBlogGenerator
// Copyright © 2025-2026, Chris Warrick. All rights reserved.
// Licensed under the 3-clause BSD license.

using CsvHelper;

namespace YetAnotherBlogGenerator.Items;

[CsvRecord]
internal partial record CsvGalleryImage(string Name, string Description);
