# Contributing to LinguaCommunity

Thank you for your interest in contributing to LinguaCommunity.

This document describes the basic contribution workflow and links to the project development guidelines.

## 1. Getting Started

Before contributing:

1. Read the project README.
2. Check existing Issues and Pull Requests.
3. Discuss significant changes before starting implementation.
4. Make sure your local development environment is configured correctly.

## 2. Development Guidelines

All contributors are expected to follow these guidelines:

- [Commit Conventions](docs/development/commit-conventions.md)
- [Git Workflow](docs/development/git-workflow.md)
- [Code Review Guidelines](docs/development/code-review.md)

## 3. Contribution Workflow

1. Select an existing Issue or create one when useful.
2. Create a working branch from the latest `develop`.
3. Implement the changes.
4. Add or update tests.
5. Commit changes using Conventional Commits.
6. Push your branch.
7. Create a Pull Request targeting `develop`.
8. Address review comments.
9. Address relevant review feedback and pass the required CI checks.
10. Merge using Squash and merge.

For release and hotfix work, follow the dedicated process in the Git Workflow document.

## 4. Pull Requests

Every Pull Request must:

- Have a meaningful title following Conventional Commits.
- Describe the purpose and main changes.
- Include testing information.
- Identify breaking changes and migration requirements, if any.
- Link a related Issue when one exists (recommended, not mandatory).
- Pass required automated checks.
- Request review when appropriate; formal approval is not mandatory.

Use the repository's Pull Request template.

## 5. Questions and Discussions

If you are unsure about an architectural decision, implementation approach, or project convention, open an Issue or discuss it with the maintainers before making significant changes.

Thank you for contributing!
