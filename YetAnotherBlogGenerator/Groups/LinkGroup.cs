// YetAnotherBlogGenerator
// Copyright © 2025-2027, Chris Warrick. All rights reserved.
// Licensed under the 3-clause BSD license.

namespace YetAnotherBlogGenerator.Groups;

public record LinkGroup(
    LinkGroupItem[] Links,
    string Url,
    string TemplateName,
    string Title,
    DateTimeOffset LastUpdated) : IHtmlGroup;
