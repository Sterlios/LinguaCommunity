# Code Review Guidelines

This document defines the Code Review standards for LinguaCommunity.

The purpose of Code Review is to improve correctness, maintainability, reliability, and security.

## 1. General Principles

- Review the implementation, not the developer.
- Focus on correctness, security, and maintainability.
- Keep feedback constructive, specific, and actionable.
- Avoid unnecessary stylistic discussions.
- Prefer simple and understandable solutions.
- Do not block a PR because of personal preferences when the existing implementation is reasonable.
- Automated formatting and static analysis should be handled by tooling where possible, not by reviewers.

## 2. Review Areas

### 2.1. Functionality

- Does the implementation meet the stated requirements?
- Are edge cases handled?
- Is behavior consistent with existing functionality?
- Are errors and failure scenarios handled appropriately?
- Are concurrency and retry scenarios relevant, and if so, are they handled safely?

### 2.2. Architecture and Design

- Does the implementation follow the existing architecture?
- Are responsibilities separated appropriately?
- Is business logic placed in the correct layer?
- Are dependencies introduced only when necessary?
- Does the solution avoid unnecessary abstractions and complexity?
- Are public contracts and boundaries clear?

### 2.3. Database and Performance

- Are database queries efficient and correctly bounded?
- Are unnecessary database calls or N+1 query patterns introduced?
- Are indexes needed for new query patterns or constraints?
- Are transactions used where required?
- Are migrations safe and compatible with the deployment sequence?
- Could the change cause unexpectedly large memory usage or data loading?

### 2.4. Security

- Is user input validated?
- Are authentication and authorization rules applied correctly?
- Is access to user-owned resources checked?
- Is sensitive information protected?
- Are secrets excluded from source control and logs?
- Are external inputs and integrations handled safely?

### 2.5. Testing

- Are relevant unit and integration tests included or updated?
- Do tests cover important edge cases and failure paths?
- Are existing tests still valid?
- Are tests deterministic and independent?
- Do tests verify observable behavior rather than implementation details?

### 2.6. Maintainability

- Are names meaningful and consistent?
- Is the code easy to understand?
- Is duplication justified?
- Are abstractions useful and proportionate?
- Is obsolete code removed?
- Are logs useful without exposing sensitive data?

### 2.7. Documentation and API Compatibility

- Is API documentation updated when contracts change?
- Are configuration changes documented?
- Are database or deployment requirements documented?
- Are breaking changes explicitly identified?

## 3. Approval Criteria

A reviewer may approve a PR when:

- The implementation meets the requirements.
- No unresolved blocking issues remain.
- Required automated checks pass.
- Relevant tests are included or their absence is justified.
- No critical security, data integrity, or compatibility issue is identified.

Formal approval is not a merge requirement in LinguaCommunity. Authors should still request review when a change would benefit from another perspective, and reviewers are encouraged to provide feedback before merging.

Review is not a substitute for CI checks or the author's responsibility to test the change.

## 4. Reviewer Responsibilities

Reviewers should:

- Read the PR description and understand its scope.
- Review the complete diff, not only selected files.
- Check the implementation against the stated requirements.
- Examine relevant tests and failure scenarios.
- Provide actionable feedback with context.
- Re-review changes after requested modifications.
- Avoid approving code they have not meaningfully reviewed.

## 5. Author Responsibilities

Authors should:

- Provide sufficient context in the PR description.
- Keep the PR focused and reasonably sized.
- Respond to review comments.
- Resolve discussions after addressing them.
- Explain when they disagree with a suggestion.
- Request another review when substantial changes are pushed after approval.
- Avoid merging while blocking issues remain.
