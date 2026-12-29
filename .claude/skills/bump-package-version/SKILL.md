---
name: bump-package-version
description: Bump the NuGet package version for Light.Mediator ahead of a release, shared by both packages through src/Directory.Build.props. Use when the user asks to bump/release a new version, prepare a release, or update the package version number.
---

# Bump package version

Both packages share one `<Version>` element, in `src/Directory.Build.props`.

## Steps

1. Update `<Version>` in `src/Directory.Build.props`. Do not add a `<Version>` to either csproj: it would override the shared value and let the two packages drift apart.
2. If there's meaningful release content, fill in `<PackageReleaseNotes>` in `Mediator.csproj` (currently left empty) — otherwise leave it blank rather than inventing notes.
3. Build to confirm both projects still compile and pack cleanly (each has `GeneratePackageOnBuild=True`, so a plain `dotnet build` already regenerates the `.nupkg`):
   ```
   dotnet build
   ```
4. Do **not** run `dotnet nuget push` or trigger the publish workflow yourself. Actual publishing to NuGet.org is a manual `workflow_dispatch` run of `.github/workflows/publish-to-nuget.yml`, authenticated through NuGet.org Trusted Publishing (OIDC, with the `NUGET_USER` repo secret) — that's the user's call to trigger from GitHub Actions, not something to automate here.
5. Stop after updating the version and confirming the build; committing/tagging/pushing is a separate explicit step the user should confirm, not something to chain automatically after a version bump.
