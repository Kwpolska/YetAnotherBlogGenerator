// YetAnotherBlogGenerator
// Copyright © 2025-2027, Chris Warrick. All rights reserved.
// Licensed under the 3-clause BSD license.

namespace YetAnotherBlogGenerator.Config;

public class SourceRootProvider(string sourceRoot) : ISourceRootProvider {
  public string SourceRoot { get; } = sourceRoot;
}
