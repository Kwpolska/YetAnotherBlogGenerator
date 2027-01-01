// YetAnotherBlogGenerator
// Copyright © 2025-2027, Chris Warrick. All rights reserved.
// Licensed under the 3-clause BSD license.

namespace YetAnotherBlogGenerator.Output;

public record WriteBinaryTask(byte[] Content, string Destination) : IOutputTask;
