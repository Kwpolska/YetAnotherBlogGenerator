// YetAnotherBlogGenerator
// Copyright © 2025-2027, Chris Warrick. All rights reserved.
// Licensed under the 3-clause BSD license.

namespace YetAnotherBlogGenerator.ItemRendering.External;

internal record ExternalRenderRequest(Guid Guid, string? Path, string Source, string? Language = null);
