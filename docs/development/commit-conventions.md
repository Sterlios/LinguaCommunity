# Commit Conventions

This document defines the commit message conventions used in LinguaCommunity.

We use [Conventional Commits](https://www.conventionalcommits.org/) to keep Git history consistent, readable, and suitable for automated changelog generation and release management.

## 1. Commit Message Format

Every commit message should follow this structure:

```text
<type>(<scope>): <description>

[optional body]

[optional footer(s)]
```

The scope is optional:

```text
feat: add language management
feat(translations): add automatic article translation
```

## 2. Commit Types

Use the type that best describes the purpose of the change.

| Type | Description |
|---|---|
| `feat` | Introduces a new feature |
| `fix` | Fixes a bug |
| `refactor` | Changes code structure without changing externally observable behavior |
| `perf` | Improves performance |
| `test` | Adds or modifies tests |
| `docs` | Changes documentation |
| `build` | Changes build configuration or dependencies |

## 3. Scope

Scope identifies the application area affected by the change. It is optional.

Common examples:

- `auth`
- `users`
- `articles`
- `translations`
- `languages`
- `api`
- `database`
- `infrastructure`

Examples:

```text
feat(auth): add refresh token support
fix(articles): prevent duplicate article creation
refactor(translations): extract translation service
test(users): add registration integration tests
docs(api): document language endpoints
```

Use a short, lowercase scope. Omit it when no single area is a useful description or when the change spans several areas.

## 4. Description Rules

Commit descriptions must:

- Be written in English.
- Start with a lowercase letter.
- Use the imperative mood (for example, `add`, `fix`, `update`).
- Not end with a period.
- Be concise and describe the actual change.

Good:

```text
feat(auth): add refresh token support
fix(users): prevent duplicate email registration
refactor(articles): extract article validation
```

Avoid:

```text
feat(auth): Added refresh tokens.
fix: fixed bug
update
changes
```

## 5. Breaking Changes

Mark a breaking change with `!` immediately after the type or scope. Explain it in a `BREAKING CHANGE:` footer.

```text
feat(api)!: change article creation contract

BREAKING CHANGE: article creation now requires languageId
```

A breaking change is a change that requires existing consumers, integrations, or deployments to change how they interact with the application.

## 6. Commit Guidelines

- Each commit should represent one logical change.
- Avoid mixing unrelated changes in a single commit.
- Do not use meaningless messages such as `fix`, `changes`, or `update`.
- Keep commits understandable and reviewable.
- Include relevant tests in the same logical change when practical.
- Do not commit secrets, local configuration, temporary debugging changes, or generated files unless they are explicitly required by the project.
- Do not rewrite shared branch history after other contributors have based work on it, unless the team has explicitly coordinated the operation.

## 7. Examples

```text
feat(languages): add language management endpoints
feat(translations): implement translation provider
fix(translations): retry failed translation jobs
perf(articles): optimize article listing query
refactor(auth): extract token generation logic
test(translations): cover translation retry scenarios
docs(api): document language endpoints
build: update dotnet sdk version
```

## 8. Squash Merge

LinguaCommunity uses **Squash and merge** as its standard merge strategy.

When a PR is merged, its title becomes the commit message for the resulting squash commit. Therefore, PR titles must follow the same Conventional Commits format.

Individual commits in a feature branch should still use clear messages, even though they are squashed before reaching the target branch.

## 9. References

- [Conventional Commits](https://www.conventionalcommits.org/)
- [Semantic Versioning](https://semver.org/)
