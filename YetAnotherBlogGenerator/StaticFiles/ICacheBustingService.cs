// YetAnotherBlogGenerator
// Copyright © 2025-2027, Chris Warrick. All rights reserved.
// Licensed under the 3-clause BSD license.

namespace YetAnotherBlogGenerator.StaticFiles;

public interface ICacheBustingService {
  string Get(string url);

  Task PreCacheAssetUrls();
}
